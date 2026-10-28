using Microsoft.EntityFrameworkCore;
using Npgsql;
using ProyekAkhir.Data;
using ProyekAkhir.Helpers;
using ProyekAkhir.Models.Entities;
using ProyekAkhir.Models.Enums;

namespace ProyekAkhir.Services;

// Simpan, ubah, hapus tiket Timbangan beserta mutasi keluarnya (BR-11 s.d. BR-15, BR-30, BR-31).
// Tiket Batu Kotor (non_stok) dicatat dengan aturan yang sama tetapi tanpa mutasi (BR-34).
// Setiap perubahan dibungkus satu database transaction (NF-03).
public class TimbanganService
{
    public const string PesanSudahDiproses =
        "Tiket ini sudah diproses Kasir. Material, gross, tara, dan jenis keluar tidak dapat diubah.";
    public const string PesanTidakBisaDihapus = "Tiket ini sudah diproses Kasir sehingga tidak dapat dihapus.";

    private readonly ApplicationDbContext _db;
    private readonly StokService _stok;

    public TimbanganService(ApplicationDbContext db, StokService stok)
    {
        _db = db;
        _stok = stok;
    }

    // BR-14: tiket yang sudah punya jual_material (status apa pun) dikunci
    public Task<bool> SudahDiprosesAsync(long timbanganId) =>
        _db.JualMaterial.AnyAsync(j => j.TimbanganId == timbanganId);

    // Validasi lengkap: aturan murni + master di database + kunci BR-14.
    // Nomor tiket tidak divalidasi di sini karena dibuat sistem (NomorBerikutnyaAsync, Tugas 12.5).
    // lama: data tersimpan saat ubah (null saat tambah). Master lama boleh tetap dipakai walau kini nonaktif.
    public async Task<List<ErrorIsian>> ValidasiAsync(long materialId, long? transporterId, InputTimbangan input, Timbangan? lama)
    {
        var error = TiketValidator.Validasi(input);

        var material = await _db.Materials.FindAsync(materialId);
        if (material is null || (!material.IsActive && materialId != lama?.MaterialId))
        {
            error.Add(new("MaterialId", "Material tidak ditemukan atau sudah nonaktif."));
        }

        if (input.CustomerId is long customerId)
        {
            var customer = await _db.Customers.FindAsync(customerId);
            if (customer is null || (!customer.IsActive && customerId != lama?.CustomerId))
            {
                error.Add(new("CustomerId", "Customer tidak ditemukan atau sudah nonaktif."));
            }
        }

        if (transporterId is long tId)
        {
            var transporter = await _db.Transporters.FindAsync(tId);
            if (transporter is null || (!transporter.IsActive && tId != lama?.TransporterId))
            {
                error.Add(new("TransporterId", "Transporter tidak ditemukan atau sudah nonaktif."));
            }
        }

        // BR-14: data fisik dan jenis tiket yang sudah diproses Kasir tidak boleh berubah
        if (lama is not null && await SudahDiprosesAsync(lama.Id))
        {
            var berubah = materialId != lama.MaterialId
                || PembulatanTonase.Bulatkan(input.Gross) != lama.Gross
                || PembulatanTonase.Bulatkan(input.Tara) != lama.Tara
                || input.JenisKeluar != lama.JenisKeluar;
            if (berubah)
            {
                error.Add(new(string.Empty, PesanSudahDiproses));
            }
        }

        return error;
    }

    // Tugas 12.5: angka berikutnya dari sequence; nomor yang sudah dipakai tiket lama (mis. diketik manual
    // sebelum penomoran otomatis) dilewati agar BR-13 tetap terpenuhi. Angka yang sudah diambil tidak pernah dipakai ulang,
    // termasuk setelah tiketnya dihapus.
    public async Task<string> NomorBerikutnyaAsync()
    {
        while (true)
        {
            var urut = await _db.Database
                .SqlQueryRaw<long>($"SELECT nextval('{TiketValidator.NamaUrutan}') AS \"Value\"")
                .SingleAsync();
            var nomor = TiketValidator.NomorOtomatis(urut);
            var terpakai = await _db.Timbangan.Where(t => t.NomorTiket == nomor).Select(t => t.NomorTiket).ToListAsync();
            if (TiketValidator.BolehDipakai(nomor, terpakai))
            {
                return nomor;
            }
        }
    }

    // Merapikan isian, menghitung netto, lalu menyimpan tiket + mutasi keluar dalam satu transaction.
    // data.Id == 0 berarti data baru; nomor tiket kosong dibuat sistem. Form tidak pernah mengisi nomor
    // (TimbanganController.Salin), hanya data demo yang memberi nomor sendiri (DEMO-…). Saat ubah nomor tidak berubah.
    // Panggil hanya setelah ValidasiAsync tanpa error.
    // Mengembalikan false jika nomor tiket ternyata sudah dipakai (unique index, BR-13).
    public async Task<bool> SimpanAsync(Timbangan data)
    {
        if (data.Id == 0 && string.IsNullOrWhiteSpace(data.NomorTiket))
        {
            data.NomorTiket = await NomorBerikutnyaAsync();
        }

        data.NomorTiket = TiketValidator.Normalisasi(data.NomorTiket);

        data.Nopol = Nopol.Rapikan(data.Nopol);
        data.Gross = PembulatanTonase.Bulatkan(data.Gross);
        data.Tara = PembulatanTonase.Bulatkan(data.Tara);
        data.Netto = TiketValidator.HitungNetto(data.Gross, data.Tara);
        var kelompok = await _db.Materials.Where(m => m.Id == data.MaterialId).Select(m => m.Kelompok).SingleAsync();

        await using var trx = await _db.Database.BeginTransactionAsync();
        try
        {
            if (data.Id == 0)
            {
                _db.Timbangan.Add(data);
                await _db.SaveChangesAsync(); // agar Id terisi untuk sumber_id
            }
            else
            {
                // BR-31: mutasi lama dihapus lalu dibuat ulang; ini juga menangani ganti material stok ↔ non_stok
                await _stok.HapusMutasiAsync(SumberTipe.Timbangan, data.Id);
            }

            // BR-15 / BR-34: keluar sebesar netto, kecuali Batu Kotor (non_stok) tanpa mutasi
            _stok.TulisMutasi(MutasiBuilder.UntukTimbangan(data.Tanggal, data.MaterialId, kelompok, data.Netto), data.Id);
            await _db.SaveChangesAsync();
            await trx.CommitAsync();
            return true;
        }
        catch (DbUpdateException e) when (e.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            // Dua pengguna menyimpan nomor tiket yang sama hampir bersamaan
            await trx.RollbackAsync();
            return false;
        }
    }

    // BR-14: cek SudahDiprosesAsync dulu; tiket yang sudah diproses Kasir tidak boleh dihapus
    public async Task HapusAsync(Timbangan data)
    {
        if (await SudahDiprosesAsync(data.Id))
        {
            throw new InvalidOperationException(PesanTidakBisaDihapus);
        }

        await using var trx = await _db.Database.BeginTransactionAsync();

        await _stok.HapusMutasiAsync(SumberTipe.Timbangan, data.Id);
        _db.Timbangan.Remove(data);
        await _db.SaveChangesAsync();
        await trx.CommitAsync();
    }
}
