using Microsoft.EntityFrameworkCore;
using ProyekAkhir.Data;
using ProyekAkhir.Models.Entities;
using ProyekAkhir.Models.Enums;

namespace ProyekAkhir.Services;

// Simpan, ubah, hapus Terima Raw beserta detail dan mutasi stoknya (BR-06, BR-07, BR-30, BR-31).
// Setiap perubahan dibungkus satu database transaction (NF-03).
public class TerimaRawService
{
    private readonly ApplicationDbContext _db;
    private readonly StokService _stok;

    public TerimaRawService(ApplicationDbContext db, StokService stok)
    {
        _db = db;
        _stok = stok;
    }

    // Melengkapi kategori setiap material dari database lalu memanggil TerimaRawValidator.
    // materialLamaIds: material yang sudah tersimpan di transaksi ini (boleh tetap dipakai walau kini nonaktif).
    public async Task<(List<string> Error, List<BarisDetail> Baris)> ValidasiAsync(
        decimal tonaseRaw, IReadOnlyList<(long MaterialId, decimal Gross, decimal Tara)> isian, IReadOnlyCollection<long> materialLamaIds)
    {
        var ids = isian.Select(i => i.MaterialId).Distinct().ToList();
        var materials = await _db.Materials.Where(m => ids.Contains(m.Id)).ToDictionaryAsync(m => m.Id);

        var error = new List<string>();
        foreach (var id in ids)
        {
            if (!materials.TryGetValue(id, out var m) || (!m.IsActive && !materialLamaIds.Contains(id)))
            {
                error.Add("Material hasil olahan tidak ditemukan atau sudah nonaktif.");
                break;
            }
        }

        var baris = isian
            .Where(i => materials.ContainsKey(i.MaterialId))
            .Select(i => new BarisDetail(i.MaterialId, materials[i.MaterialId].Kategori, GrossTara.Netto(i.Gross, i.Tara), i.Gross, i.Tara))
            .ToList();

        error.AddRange(TerimaRawValidator.Validasi(tonaseRaw, baris));
        return (error, baris);
    }

    // header.Id == 0 berarti data baru. Panggil hanya setelah ValidasiAsync tanpa error.
    public async Task SimpanAsync(TerimaRaw header, IReadOnlyList<BarisDetail> baris)
    {
        var materialRawId = await _db.Materials
            .Where(m => m.Kategori == KategoriMaterial.Raw)
            .Select(m => m.Id)
            .SingleAsync();

        header.TonaseRaw = PembulatanTonase.Bulatkan(header.TonaseRaw);
        var hasil = MutasiBuilder.UntukTerimaRaw(header.Tanggal, materialRawId, header.TonaseRaw, baris);
        if (!hasil.Valid)
        {
            throw new InvalidOperationException("Terima Raw tidak valid: " + string.Join(" ", hasil.Error));
        }

        await using var trx = await _db.Database.BeginTransactionAsync();

        if (header.Id == 0)
        {
            _db.TerimaRaw.Add(header);
        }
        else
        {
            // Detail lama diganti seluruhnya; mutasi lama dihapus lalu dibuat ulang (BR-31)
            _db.TerimaRawDetail.RemoveRange(header.Detail);
            header.Detail.Clear();
            await _stok.HapusMutasiAsync(SumberTipe.TerimaRaw, header.Id);

            // Disimpan dulu agar unique index (terima_raw_id, material_id) tidak bentrok
            // dengan detail baru yang memakai material yang sama
            await _db.SaveChangesAsync();
        }

        header.Detail.AddRange(baris.Select(b => new TerimaRawDetail
        {
            MaterialId = b.MaterialId,
            Gross = PembulatanTonase.Bulatkan(b.Gross ?? b.Tonase),
            Tara = PembulatanTonase.Bulatkan(b.Tara ?? 0),
            Tonase = PembulatanTonase.Bulatkan(b.Tonase),
        }));
        await _db.SaveChangesAsync(); // agar Id header terisi untuk sumber_id

        _stok.TulisMutasi(hasil.Mutasi, header.Id);
        await _db.SaveChangesAsync();
        await trx.CommitAsync();
    }

    // Detail ikut terhapus (cascade); mutasi dihapus agar saldo kembali (Lampiran A skenario 4)
    public async Task HapusAsync(TerimaRaw header)
    {
        await using var trx = await _db.Database.BeginTransactionAsync();

        await _stok.HapusMutasiAsync(SumberTipe.TerimaRaw, header.Id);
        _db.TerimaRaw.Remove(header);
        await _db.SaveChangesAsync();
        await trx.CommitAsync();
    }
}
