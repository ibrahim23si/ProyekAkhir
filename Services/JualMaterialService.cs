using Microsoft.EntityFrameworkCore;
using Npgsql;
using ProyekAkhir.Data;
using ProyekAkhir.Models.Entities;
using ProyekAkhir.Models.Enums;

namespace ProyekAkhir.Services;

// Hasil menyimpan Jual Material baru
public enum HasilSimpanJual
{
    Berhasil,
    // Tiket sudah diproses kasir lain atau tidak lagi berjenis jual (BR-16)
    TiketTidakTersedia,
}

// Proses tiket Timbangan berjenis jual menjadi transaksi Jual Material (BR-16 s.d. BR-18).
public class JualMaterialService
{
    public const string PesanTerkunci = "Transaksi yang sudah disetujui tidak dapat diubah atau dihapus.";

    private const int PercobaanNomor = 3;

    private readonly ApplicationDbContext _db;
    private readonly NomorTransaksiService _nomor;

    public JualMaterialService(ApplicationDbContext db, NomorTransaksiService nomor)
    {
        _db = db;
        _nomor = nomor;
    }

    // BR-16: tiket jual yang belum punya jual_material
    public IQueryable<Timbangan> TiketTersedia() =>
        _db.Timbangan
            .Include(t => t.Material)
            .Include(t => t.Customer)
            .Include(t => t.Transporter)
            .Where(t => t.JenisKeluar == JenisKeluar.Jual && t.JualMaterial == null);

    public Task<Timbangan?> AmbilTiketTersediaAsync(long timbanganId) =>
        TiketTersedia().FirstOrDefaultAsync(t => t.Id == timbanganId);

    // BR-19: ubah transaksi pending/rejected. Transaksi rejected diajukan ulang: status kembali pending,
    // catatan dan data penolak dikosongkan. Nomor transaksi dan tiket tidak berubah.
    // Panggil hanya setelah JualMaterialValidator.Validasi tanpa error.
    public async Task UbahAsync(JualMaterial data)
    {
        if (!JualMaterialValidator.BolehDiubah(data.Status))
        {
            throw new InvalidOperationException(PesanTerkunci);
        }

        var netto = await _db.Timbangan.Where(t => t.Id == data.TimbanganId).Select(t => t.Netto).SingleAsync();
        data.HargaSatuan = PembulatanTonase.Bulatkan(data.HargaSatuan);
        data.TotalHarga = JualMaterialValidator.HitungTotal(netto, data.HargaSatuan);
        data.TanggalJatuhTempo = JualMaterialValidator.JatuhTempoDisimpan(data.MetodeBayar, data.TanggalJatuhTempo);
        data.Status = StatusApproval.Pending;
        data.CatatanReject = null;
        data.ApprovedBy = null;
        data.ApprovedAt = null;

        await _db.SaveChangesAsync();
    }

    // BR-19: hapus transaksi pending/rejected; tiketnya kembali muncul di Tiket Tersedia
    public async Task HapusAsync(JualMaterial data)
    {
        if (!JualMaterialValidator.BolehDiubah(data.Status))
        {
            throw new InvalidOperationException(PesanTerkunci);
        }

        _db.JualMaterial.Remove(data);
        await _db.SaveChangesAsync();
    }

    // Data baru: nomor JM, status pending, total dihitung dari netto tiket (BR-17, BR-18).
    // Panggil hanya setelah JualMaterialValidator.Validasi tanpa error.
    public async Task<HasilSimpanJual> SimpanBaruAsync(JualMaterial data, Timbangan tiket)
    {
        data.TimbanganId = tiket.Id;
        data.HargaSatuan = PembulatanTonase.Bulatkan(data.HargaSatuan);
        data.TotalHarga = JualMaterialValidator.HitungTotal(tiket.Netto, data.HargaSatuan);
        data.TanggalJatuhTempo = JualMaterialValidator.JatuhTempoDisimpan(data.MetodeBayar, data.TanggalJatuhTempo);
        data.Status = StatusApproval.Pending;
        data.CatatanReject = null;

        for (var percobaan = 1; ; percobaan++)
        {
            data.NomorTransaksi = await _nomor.BerikutnyaJualMaterialAsync();
            _db.JualMaterial.Add(data);
            try
            {
                await _db.SaveChangesAsync();
                return HasilSimpanJual.Berhasil;
            }
            catch (DbUpdateException e) when (e.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } pg)
            {
                _db.Entry(data).State = EntityState.Detached;

                // Kasir lain lebih dulu memproses tiket ini
                if (pg.ConstraintName == "IX_jual_material_timbangan_id")
                {
                    return HasilSimpanJual.TiketTidakTersedia;
                }

                // Nomor transaksi bentrok dengan kasir lain: ambil nomor berikutnya
                if (pg.ConstraintName != "IX_jual_material_nomor_transaksi" || percobaan >= PercobaanNomor)
                {
                    throw;
                }
            }
        }
    }
}
