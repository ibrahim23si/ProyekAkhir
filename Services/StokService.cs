using Microsoft.EntityFrameworkCore;
using ProyekAkhir.Data;
using ProyekAkhir.Models.Entities;
using ProyekAkhir.Models.Enums;

namespace ProyekAkhir.Services;

// Saldo stok per material, dihitung dari mutasi_stok
public record SaldoMaterial(Material Material, decimal Masuk, decimal Keluar)
{
    public decimal Saldo => Masuk - Keluar;

    // BR-32: saldo negatif tetap ditampilkan dengan peringatan, tidak memblokir
    public bool Negatif => Saldo < 0;
}

// Satu baris riwayat mutasi beserta saldo setelah mutasi itu
public record BarisRiwayat(MutasiStok Mutasi, decimal SaldoBerjalan);

public record RiwayatMutasi(decimal SaldoAwal, IReadOnlyList<BarisRiwayat> Baris)
{
    public decimal SaldoAkhir => Baris.Count == 0 ? SaldoAwal : Baris[^1].SaldoBerjalan;
}

// Inti stok. BR-30: tabel mutasi_stok adalah satu-satunya sumber saldo.
// TulisMutasi dan HapusMutasiAsync hanya menyiapkan perubahan; service transaksi
// yang memanggil SaveChangesAsync di dalam satu database transaction (BR-31).
public class StokService
{
    private readonly ApplicationDbContext _db;

    public StokService(ApplicationDbContext db)
    {
        _db = db;
    }

    // Menambahkan mutasi hasil MutasiBuilder dengan id transaksi asalnya
    public void TulisMutasi(IEnumerable<MutasiStok> mutasi, long? sumberId)
    {
        foreach (var m in mutasi)
        {
            m.SumberId = sumberId;
            _db.MutasiStok.Add(m);
        }
    }

    // BR-31: dipanggil saat transaksi diubah (lalu TulisMutasi ulang) atau dihapus
    public async Task HapusMutasiAsync(SumberTipe sumberTipe, long sumberId)
    {
        var lama = await _db.MutasiStok
            .Where(m => m.SumberTipe == sumberTipe && m.SumberId == sumberId)
            .ToListAsync();

        _db.MutasiStok.RemoveRange(lama);
    }

    // BR-32: saldo = jumlah masuk - jumlah keluar, untuk semua material Main/Sub (atau satu material).
    // Material tanpa mutasi tetap muncul dengan saldo 0. Batu Kotor (non_stok) tidak punya saldo (BR-34).
    public async Task<List<SaldoMaterial>> HitungSaldoAsync(long? materialId = null)
    {
        var materials = await _db.Materials
            .Where(m => m.Kelompok != KelompokMaterial.NonStok)
            .Where(m => materialId == null || m.Id == materialId)
            .ToListAsync();

        var total = await _db.MutasiStok
            .Where(m => materialId == null || m.MaterialId == materialId)
            .GroupBy(m => m.MaterialId)
            .Select(g => new
            {
                MaterialId = g.Key,
                Masuk = g.Sum(m => m.Arah == ArahMutasi.Masuk ? m.Tonase : 0m),
                Keluar = g.Sum(m => m.Arah == ArahMutasi.Keluar ? m.Tonase : 0m),
            })
            .ToDictionaryAsync(t => t.MaterialId);

        return materials
            .Select(m => total.TryGetValue(m.Id, out var t)
                ? new SaldoMaterial(m, t.Masuk, t.Keluar)
                : new SaldoMaterial(m, 0m, 0m))
            .OrderBy(s => s.Material.Kelompok)
            .ThenBy(s => s.Material.Kategori)
            .ThenBy(s => s.Material.Kode)
            .ToList();
    }

    // Riwayat satu material pada periode [dari, sampai], dengan saldo berjalan.
    // Saldo awal = saldo dari semua mutasi sebelum tanggal "dari".
    public async Task<RiwayatMutasi> RiwayatMutasiAsync(long materialId, DateOnly dari, DateOnly sampai)
    {
        var saldoAwal = await _db.MutasiStok
            .Where(m => m.MaterialId == materialId && m.Tanggal < dari)
            .SumAsync(m => m.Arah == ArahMutasi.Masuk ? m.Tonase : -m.Tonase);

        var mutasi = await _db.MutasiStok
            .Where(m => m.MaterialId == materialId && m.Tanggal >= dari && m.Tanggal <= sampai)
            .OrderBy(m => m.Tanggal)
            .ThenBy(m => m.Id)
            .ToListAsync();

        var saldo = saldoAwal;
        var baris = new List<BarisRiwayat>();
        foreach (var m in mutasi)
        {
            saldo += m.Arah == ArahMutasi.Masuk ? m.Tonase : -m.Tonase;
            baris.Add(new BarisRiwayat(m, saldo));
        }

        return new RiwayatMutasi(saldoAwal, baris);
    }

    // ---------- Saldo awal (sumber_tipe = saldo_awal, sumber_id null) ----------
    // Keputusan Baim 2026-10-21: paling banyak satu saldo awal per material.

    public Task<List<MutasiStok>> DaftarSaldoAwalAsync() =>
        _db.MutasiStok
            .Include(m => m.Material)
            .Where(m => m.SumberTipe == SumberTipe.SaldoAwal)
            .ToListAsync();

    public Task<MutasiStok?> SaldoAwalMaterialAsync(long materialId) =>
        _db.MutasiStok
            .Include(m => m.Material)
            .FirstOrDefaultAsync(m => m.SumberTipe == SumberTipe.SaldoAwal && m.MaterialId == materialId);

    // Menambah saldo awal baru, atau mengubah yang sudah ada untuk material tersebut
    public async Task SimpanSaldoAwalAsync(long materialId, DateOnly tanggal, decimal tonase)
    {
        var saldoAwal = await SaldoAwalMaterialAsync(materialId);
        if (saldoAwal is null)
        {
            TulisMutasi(new[] { MutasiBuilder.Satu(tanggal, materialId, ArahMutasi.Masuk, tonase, SumberTipe.SaldoAwal) }, sumberId: null);
        }
        else
        {
            saldoAwal.Tanggal = tanggal;
            saldoAwal.Tonase = PembulatanTonase.Bulatkan(tonase);
        }

        await _db.SaveChangesAsync();
    }

    public async Task HapusSaldoAwalAsync(long materialId)
    {
        var saldoAwal = await SaldoAwalMaterialAsync(materialId);
        if (saldoAwal is not null)
        {
            _db.MutasiStok.Remove(saldoAwal);
            await _db.SaveChangesAsync();
        }
    }
}
