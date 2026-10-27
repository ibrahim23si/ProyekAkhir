using Microsoft.EntityFrameworkCore;
using ProyekAkhir.Data;
using ProyekAkhir.Helpers;
using ProyekAkhir.Models.Entities;
using ProyekAkhir.Models.Enums;

namespace ProyekAkhir.Services;

// Target yang mencakup hari ini dan realisasinya (BR-28)
public record CapaianTarget(Target Target, decimal Realisasi, decimal Persen);

// Satu titik grafik harian (F-16): produksi Raw, penjualan disetujui, dan Batu Kotor keluar per jenis (11.8)
public record HarianDashboard(DateOnly Tanggal, decimal RawTambang, decimal RawSupplier, decimal PenjualanRupiah,
    decimal BatuKotorJual = 0, decimal BatuKotorKeluar = 0, decimal BatuKotorUtm = 0);

// Penjualan disetujui dalam satu periode (ton dan rupiah)
public record PenjualanDashboard(decimal Ton, decimal Rupiah);

// Isi kartu dan grafik dashboard untuk satu periode (F-16, bagian 6).
// Penjualan dipisah: material stok (Main/Sub) dan Batu Kotor (non_stok, draf 23).
public record RingkasanDashboard(
    DateOnly Dari,
    DateOnly Sampai,
    CapaianTarget? Target,
    decimal RawTambang,
    decimal RawSupplier,
    decimal Tanah,
    decimal? Produktivitas,
    IReadOnlyDictionary<JenisKeluar, decimal> KeluarPerJenis,
    PenjualanDashboard PenjualanStok,
    PenjualanDashboard PenjualanBatuKotor,
    decimal PenerimaanKas,
    int PiutangJumlah,
    decimal PiutangNominal,
    int MenungguJual,
    int MenungguAjuKas,
    IReadOnlyList<SaldoMaterial> Saldo,
    IReadOnlyList<HarianDashboard> Harian);

// Ringkasan dashboard. Saldo stok diambil dari StokService agar sama dengan halaman Stok (BR-33, T084).
public class DashboardService
{
    private readonly ApplicationDbContext _db;
    private readonly StokService _stok;

    public DashboardService(ApplicationDbContext db, StokService stok)
    {
        _db = db;
        _stok = stok;
    }

    // ---------- Kelas murni ----------

    // BR-28: realisasi ÷ target × 100, satu desimal
    public static decimal PersenCapaian(decimal realisasi, decimal target) =>
        target <= 0 ? 0 : Math.Round(realisasi / target * 100, 1, MidpointRounding.AwayFromZero);

    // BR-29: Σ tonase Raw tambang ÷ Σ total jam; null jika belum ada jam kerja
    public static decimal? Produktivitas(decimal tonase, decimal totalJam) =>
        totalJam <= 0 ? null : Math.Round(tonase / totalJam, 2, MidpointRounding.AwayFromZero);

    // Saldo yang tampil di kartu dan grafik dashboard (11.7): kelompok Main lalu Sub, tiap kelompok urut kategori
    // lalu nama; material nonaktif hanya tampil bila saldonya bukan 0. Masukan dari StokService.HitungSaldoAsync
    // (sudah tanpa non_stok), jadi material baru otomatis ikut tanpa mengubah kode.
    public static List<SaldoMaterial> SaldoTampil(IEnumerable<SaldoMaterial> saldo) =>
        saldo.Where(s => s.Material.IsActive || s.Saldo != 0)
            .OrderBy(s => s.Material.Kelompok)
            .ThenBy(s => s.Material.Kategori)
            .ThenBy(s => s.Material.Nama)
            .ToList();

    // Satu titik per hari dari "dari" sampai "sampai"; hari tanpa data bernilai 0
    // batuKotor: netto tiket non_stok per (tanggal, jenis keluar)
    public static List<HarianDashboard> IsiHarian(DateOnly dari, DateOnly sampai,
        IReadOnlyDictionary<DateOnly, decimal> rawTambang, IReadOnlyDictionary<DateOnly, decimal> rawSupplier,
        IReadOnlyDictionary<DateOnly, decimal> penjualan, IReadOnlyDictionary<(DateOnly, JenisKeluar), decimal>? batuKotor = null)
    {
        batuKotor ??= new Dictionary<(DateOnly, JenisKeluar), decimal>();
        var hasil = new List<HarianDashboard>();
        for (var t = dari; t <= sampai; t = t.AddDays(1))
        {
            hasil.Add(new HarianDashboard(t, rawTambang.GetValueOrDefault(t), rawSupplier.GetValueOrDefault(t), penjualan.GetValueOrDefault(t),
                batuKotor.GetValueOrDefault((t, JenisKeluar.Jual)),
                batuKotor.GetValueOrDefault((t, JenisKeluar.Keluar)),
                batuKotor.GetValueOrDefault((t, JenisKeluar.Utm))));
        }

        return hasil;
    }

    // ---------- Database ----------

    public async Task<RingkasanDashboard> HitungAsync(DateOnly dari, DateOnly sampai)
    {
        var raw = await _db.ProduksiRaw
            .Where(p => p.Tanggal >= dari && p.Tanggal <= sampai)
            .GroupBy(p => p.Sumber)
            .Select(g => new { Sumber = g.Key, Tonase = g.Sum(p => p.Tonase), Jam = g.Sum(p => p.TotalJam ?? 0) })
            .ToListAsync();
        var tambang = raw.FirstOrDefault(r => r.Sumber == SumberRaw.Tambang);

        var tanah = await _db.ProduksiTanah
            .Where(p => p.Tanggal >= dari && p.Tanggal <= sampai)
            .SumAsync(p => p.Tonase);

        var keluar = await _db.Timbangan
            .Where(t => t.Tanggal >= dari && t.Tanggal <= sampai)
            .GroupBy(t => t.JenisKeluar)
            .Select(g => new { Jenis = g.Key, Netto = g.Sum(t => t.Netto) })
            .ToDictionaryAsync(g => g.Jenis, g => g.Netto);

        // Penjualan disetujui, masuk periode menurut tanggal tiket Timbangan (hari material keluar),
        // dikelompokkan material stok vs Batu Kotor (non_stok)
        var penjualan = await _db.JualMaterial
            .Where(j => j.Status == StatusApproval.Approved && j.Timbangan!.Tanggal >= dari && j.Timbangan.Tanggal <= sampai)
            .GroupBy(j => j.Timbangan!.Material!.Kelompok == KelompokMaterial.NonStok)
            .Select(g => new { BatuKotor = g.Key, Ton = g.Sum(j => j.Timbangan!.Netto), Rupiah = g.Sum(j => j.TotalHarga) })
            .ToListAsync();
        PenjualanDashboard Penjualan(bool batuKotor) =>
            penjualan.FirstOrDefault(p => p.BatuKotor == batuKotor) is { } p ? new(p.Ton, p.Rupiah) : new(0, 0);

        var kasMasuk = await _db.LapKas
            .Where(k => k.Jenis == JenisKas.Debit && k.Tanggal >= dari && k.Tanggal <= sampai)
            .SumAsync(k => k.Nominal);

        // Status saat ini, tidak bergantung periode
        var piutang = await _db.Piutang
            .Where(p => p.Status == StatusPiutang.BelumLunas)
            .GroupBy(_ => 1)
            .Select(g => new { Jumlah = g.Count(), Nominal = g.Sum(p => p.Nominal) })
            .FirstOrDefaultAsync();
        var menungguJual = await _db.JualMaterial.CountAsync(j => j.Status == StatusApproval.Pending);
        var menungguAjuKas = await _db.AjuKas.CountAsync(a => a.Status == StatusApproval.Pending);

        // Grafik harian
        var rawHarian = await _db.ProduksiRaw
            .Where(p => p.Tanggal >= dari && p.Tanggal <= sampai)
            .GroupBy(p => new { p.Tanggal, p.Sumber })
            .Select(g => new { g.Key.Tanggal, g.Key.Sumber, Tonase = g.Sum(p => p.Tonase) })
            .ToListAsync();
        var penjualanHarian = await _db.JualMaterial
            .Where(j => j.Status == StatusApproval.Approved && j.Timbangan!.Tanggal >= dari && j.Timbangan.Tanggal <= sampai)
            .GroupBy(j => j.Timbangan!.Tanggal)
            .Select(g => new { Tanggal = g.Key, Rupiah = g.Sum(j => j.TotalHarga) })
            .ToDictionaryAsync(g => g.Tanggal, g => g.Rupiah);
        // 11.8: Batu Kotor tidak punya saldo, yang dipantau tonase keluarnya per hari dan jenis
        var batuKotorHarian = await _db.Timbangan
            .Where(t => t.Material!.Kelompok == KelompokMaterial.NonStok && t.Tanggal >= dari && t.Tanggal <= sampai)
            .GroupBy(t => new { t.Tanggal, t.JenisKeluar })
            .Select(g => new { g.Key.Tanggal, g.Key.JenisKeluar, Netto = g.Sum(t => t.Netto) })
            .ToDictionaryAsync(g => (g.Tanggal, g.JenisKeluar), g => g.Netto);
        var harian = IsiHarian(dari, sampai,
            rawHarian.Where(r => r.Sumber == SumberRaw.Tambang).ToDictionary(r => r.Tanggal, r => r.Tonase),
            rawHarian.Where(r => r.Sumber == SumberRaw.Supplier).ToDictionary(r => r.Tanggal, r => r.Tonase),
            penjualanHarian, batuKotorHarian);

        return new RingkasanDashboard(
            dari,
            sampai,
            await CapaianTargetAktifAsync(),
            tambang?.Tonase ?? 0,
            raw.FirstOrDefault(r => r.Sumber == SumberRaw.Supplier)?.Tonase ?? 0,
            tanah,
            Produktivitas(tambang?.Tonase ?? 0, tambang?.Jam ?? 0),
            Enum.GetValues<JenisKeluar>().ToDictionary(j => j, j => keluar.GetValueOrDefault(j)),
            Penjualan(batuKotor: false),
            Penjualan(batuKotor: true),
            kasMasuk,
            piutang?.Jumlah ?? 0,
            piutang?.Nominal ?? 0,
            menungguJual,
            menungguAjuKas,
            await _stok.HitungSaldoAsync(),
            harian);
    }

    // BR-28: target yang rentangnya mencakup hari ini (BR-27 menjamin paling banyak satu);
    // realisasi = Produksi Raw tambang di dalam rentang target tersebut
    private async Task<CapaianTarget?> CapaianTargetAktifAsync()
    {
        var hariIni = Format.HariIniJakarta();
        var target = await _db.Targets.FirstOrDefaultAsync(t => t.TanggalMulai <= hariIni && t.TanggalSelesai >= hariIni);
        if (target is null)
        {
            return null;
        }

        var realisasi = await _db.ProduksiRaw
            .Where(p => p.Sumber == SumberRaw.Tambang && p.Tanggal >= target.TanggalMulai && p.Tanggal <= target.TanggalSelesai)
            .SumAsync(p => p.Tonase);
        return new CapaianTarget(target, realisasi, PersenCapaian(realisasi, target.TonaseTarget));
    }
}
