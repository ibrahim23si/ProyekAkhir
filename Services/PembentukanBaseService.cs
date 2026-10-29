using Microsoft.EntityFrameworkCore;
using ProyekAkhir.Data;
using ProyekAkhir.Models.Entities;
using ProyekAkhir.Models.Enums;

namespace ProyekAkhir.Services;

// Simpan, ubah, hapus Pembentukan Base beserta detail dan mutasi stoknya (BR-08 s.d. BR-10, BR-30, BR-31).
// Setiap perubahan dibungkus satu database transaction (NF-03).
public class PembentukanBaseService
{
    private readonly ApplicationDbContext _db;
    private readonly StokService _stok;

    public PembentukanBaseService(ApplicationDbContext db, StokService stok)
    {
        _db = db;
        _stok = stok;
    }

    // Melengkapi kategori produk dan setiap bahan dari database lalu memanggil PembentukanBaseValidator.
    // materialLamaIds: material yang sudah tersimpan di transaksi ini (boleh tetap dipakai walau kini nonaktif).
    public async Task<(List<string> Error, KategoriMaterial KategoriProduk, List<BarisDetail> Baris)> ValidasiAsync(
        long materialBaseId, decimal tonaseHasil, IReadOnlyList<(long MaterialId, decimal Gross, decimal Tara)> isian,
        IReadOnlyCollection<long> materialLamaIds)
    {
        var ids = isian.Select(i => i.MaterialId).Append(materialBaseId).Distinct().ToList();
        var materials = await _db.Materials.Where(m => ids.Contains(m.Id)).ToDictionaryAsync(m => m.Id);

        bool Tersedia(long id) =>
            materials.TryGetValue(id, out var m) && (m.IsActive || materialLamaIds.Contains(id));

        var error = new List<string>();

        // Produk tidak ditemukan sudah diberi pesan sendiri; kategori Base dipakai agar
        // validator tidak menambah pesan BR-08 yang sama artinya
        var kategoriProduk = KategoriMaterial.Base;
        if (Tersedia(materialBaseId))
        {
            kategoriProduk = materials[materialBaseId].Kategori;
        }
        else
        {
            error.Add("Produk akhir tidak ditemukan atau sudah nonaktif.");
        }

        if (isian.Any(i => !Tersedia(i.MaterialId)))
        {
            error.Add("Material bahan tidak ditemukan atau sudah nonaktif.");
        }

        var baris = isian
            .Where(i => materials.ContainsKey(i.MaterialId))
            .Select(i => new BarisDetail(i.MaterialId, materials[i.MaterialId].Kategori, GrossTara.Netto(i.Gross, i.Tara), i.Gross, i.Tara))
            .ToList();

        error.AddRange(PembentukanBaseValidator.Validasi(kategoriProduk, tonaseHasil, baris));
        return (error, kategoriProduk, baris);
    }

    // header.Id == 0 berarti data baru. Panggil hanya setelah ValidasiAsync tanpa error.
    public async Task SimpanAsync(PembentukanBase header, KategoriMaterial kategoriProduk, IReadOnlyList<BarisDetail> baris)
    {
        header.TonaseHasil = PembulatanTonase.Bulatkan(header.TonaseHasil);
        var hasil = MutasiBuilder.UntukPembentukanBase(header.Tanggal, header.MaterialBaseId, kategoriProduk, header.TonaseHasil, baris);
        if (!hasil.Valid)
        {
            throw new InvalidOperationException("Pembentukan Base tidak valid: " + string.Join(" ", hasil.Error));
        }

        await using var trx = await _db.Database.BeginTransactionAsync();

        if (header.Id == 0)
        {
            _db.PembentukanBase.Add(header);
        }
        else
        {
            // Detail lama diganti seluruhnya; mutasi lama dihapus lalu dibuat ulang (BR-31)
            _db.PembentukanBaseDetail.RemoveRange(header.Detail);
            header.Detail.Clear();
            await _stok.HapusMutasiAsync(SumberTipe.PembentukanBase, header.Id);

            // Disimpan dulu agar unique index (pembentukan_base_id, material_id) tidak bentrok
            // dengan detail baru yang memakai material yang sama
            await _db.SaveChangesAsync();
        }

        header.Detail.AddRange(baris.Select(b => new PembentukanBaseDetail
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

    // Detail ikut terhapus (cascade); mutasi dihapus agar saldo bahan dan Base kembali
    public async Task HapusAsync(PembentukanBase header)
    {
        await using var trx = await _db.Database.BeginTransactionAsync();

        await _stok.HapusMutasiAsync(SumberTipe.PembentukanBase, header.Id);
        _db.PembentukanBase.Remove(header);
        await _db.SaveChangesAsync();
        await trx.CommitAsync();
    }
}
