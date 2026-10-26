using Microsoft.EntityFrameworkCore;
using ProyekAkhir.Data;
using ProyekAkhir.Helpers;
using ProyekAkhir.Models.Enums;

namespace ProyekAkhir.Services;

// Menyusun isi laporan read-only (bagian 6, Laporan). Hanya membaca data.
public class LaporanService
{
    private readonly ApplicationDbContext _db;

    public LaporanService(ApplicationDbContext db)
    {
        _db = db;
    }

    public static string Judul(LaporanOperasional jenis) => jenis switch
    {
        LaporanOperasional.ProduksiRaw => "Produksi Raw",
        LaporanOperasional.ProduksiTanah => "Produksi Tanah",
        LaporanOperasional.TerimaRaw => "Terima Raw dan Hasil Olahan",
        LaporanOperasional.PembentukanBase => "Pembentukan Base",
        LaporanOperasional.Timbangan => "Timbangan / Material Keluar",
        LaporanOperasional.MutasiStok => "Mutasi Stok",
        _ => "-",
    };

    // jenisKeluar hanya dipakai laporan Timbangan, materialId hanya laporan Mutasi Stok
    public Task<TabelLaporan> OperasionalAsync(LaporanOperasional jenis, DateOnly dari, DateOnly sampai,
        JenisKeluar? jenisKeluar = null, long? materialId = null) => jenis switch
    {
        LaporanOperasional.ProduksiRaw => ProduksiRawAsync(dari, sampai),
        LaporanOperasional.ProduksiTanah => ProduksiTanahAsync(dari, sampai),
        LaporanOperasional.TerimaRaw => TerimaRawAsync(dari, sampai),
        LaporanOperasional.PembentukanBase => PembentukanBaseAsync(dari, sampai),
        LaporanOperasional.Timbangan => TimbanganAsync(dari, sampai, jenisKeluar),
        LaporanOperasional.MutasiStok => MutasiStokAsync(dari, sampai, materialId),
        _ => throw new ArgumentOutOfRangeException(nameof(jenis)),
    };

    private async Task<TabelLaporan> ProduksiRawAsync(DateOnly dari, DateOnly sampai)
    {
        var data = await _db.ProduksiRaw
            .Include(p => p.Supplier)
            .Where(p => p.Tanggal >= dari && p.Tanggal <= sampai)
            .OrderBy(p => p.Tanggal).ThenBy(p => p.Id)
            .ToListAsync();

        return new TabelLaporan(
            Judul(LaporanOperasional.ProduksiRaw),
            new KolomLaporan[]
            {
                new("Tanggal"), new("Sumber"), new("Supplier"), new("Nopol"), new("Tonase (ton)", true),
                new("Jam mulai"), new("Jam selesai"), new("Total jam", true), new("Produktivitas (ton/jam)", true), new("Keterangan"),
            },
            data.Select(p => new object?[]
            {
                p.Tanggal, Label.SumberRaw(p.Sumber), p.Supplier?.Nama, p.Nopol, p.Tonase,
                p.JamMulai, p.JamSelesai, p.TotalJam, p.ProduktivitasPerJam, p.Keterangan,
            }).ToList(),
            new object?[] { "Total", null, null, null, data.Sum(p => p.Tonase), null, null, data.Sum(p => p.TotalJam ?? 0), null, null });
    }

    private async Task<TabelLaporan> ProduksiTanahAsync(DateOnly dari, DateOnly sampai)
    {
        var data = await _db.ProduksiTanah
            .Where(p => p.Tanggal >= dari && p.Tanggal <= sampai)
            .OrderBy(p => p.Tanggal).ThenBy(p => p.Id)
            .ToListAsync();

        return new TabelLaporan(
            Judul(LaporanOperasional.ProduksiTanah),
            new KolomLaporan[] { new("Tanggal"), new("Tonase (ton)", true), new("Keterangan") },
            data.Select(p => new object?[] { p.Tanggal, p.Tonase, p.Keterangan }).ToList(),
            new object?[] { "Total", data.Sum(p => p.Tonase), null });
    }

    // Satu baris per hasil olahan (laporan dengan detail)
    private async Task<TabelLaporan> TerimaRawAsync(DateOnly dari, DateOnly sampai)
    {
        var data = await _db.TerimaRaw
            .Include(t => t.Detail).ThenInclude(d => d.Material)
            .Where(t => t.Tanggal >= dari && t.Tanggal <= sampai)
            .OrderBy(t => t.Tanggal).ThenBy(t => t.Id)
            .ToListAsync();

        return new TabelLaporan(
            Judul(LaporanOperasional.TerimaRaw),
            new KolomLaporan[]
            {
                new("Tanggal"), new("Raw diolah (ton)", true), new("Hasil olahan"), new("Tonase hasil (ton)", true), new("Keterangan"),
            },
            data.SelectMany(t => t.Detail.OrderBy(d => d.Material!.Kode).Select(d => new object?[]
            {
                t.Tanggal, t.TonaseRaw, $"{d.Material!.Kode} – {d.Material.Nama}", d.Tonase, t.Keterangan,
            })).ToList(),
            new object?[] { "Total", data.Sum(t => t.TonaseRaw), null, data.Sum(t => t.Detail.Sum(d => d.Tonase)), null });
    }

    // Satu baris per bahan (laporan dengan detail)
    private async Task<TabelLaporan> PembentukanBaseAsync(DateOnly dari, DateOnly sampai)
    {
        var data = await _db.PembentukanBase
            .Include(p => p.MaterialBase)
            .Include(p => p.Detail).ThenInclude(d => d.Material)
            .Where(p => p.Tanggal >= dari && p.Tanggal <= sampai)
            .OrderBy(p => p.Tanggal).ThenBy(p => p.Id)
            .ToListAsync();

        return new TabelLaporan(
            Judul(LaporanOperasional.PembentukanBase),
            new KolomLaporan[]
            {
                new("Tanggal"), new("Produk akhir"), new("Tonase hasil (ton)", true), new("Bahan"), new("Tonase bahan (ton)", true), new("Keterangan"),
            },
            data.SelectMany(p => p.Detail.OrderBy(d => d.Material!.Kategori).ThenBy(d => d.Material!.Kode).Select(d => new object?[]
            {
                p.Tanggal, p.MaterialBase!.Kode, p.TonaseHasil, $"{d.Material!.Kode} – {d.Material.Nama}", d.Tonase, p.Keterangan,
            })).ToList(),
            new object?[] { "Total", null, data.Sum(p => p.TonaseHasil), null, data.Sum(p => p.Detail.Sum(d => d.Tonase)), null });
    }

    private async Task<TabelLaporan> TimbanganAsync(DateOnly dari, DateOnly sampai, JenisKeluar? jenis)
    {
        var data = await _db.Timbangan
            .Include(t => t.Material)
            .Include(t => t.Customer)
            .Include(t => t.Transporter)
            .Where(t => t.Tanggal >= dari && t.Tanggal <= sampai)
            .Where(t => jenis == null || t.JenisKeluar == jenis)
            .OrderBy(t => t.Tanggal).ThenBy(t => t.Id)
            .ToListAsync();

        var judul = Judul(LaporanOperasional.Timbangan) + (jenis is null ? "" : $" ({Label.JenisKeluar(jenis.Value)})");
        return new TabelLaporan(
            judul,
            new KolomLaporan[]
            {
                new("Tanggal"), new("No. tiket"), new("Jenis keluar"), new("Nopol"), new("Transporter"), new("Customer"),
                new("Material"), new("Gross (ton)", true), new("Tara (ton)", true), new("Netto (ton)", true), new("Keterangan"),
            },
            data.Select(t => new object?[]
            {
                t.Tanggal, t.NomorTiket, Label.JenisKeluar(t.JenisKeluar), t.Nopol, t.Transporter?.Nama, t.Customer?.Nama,
                t.Material!.Kode, t.Gross, t.Tara, t.Netto, t.Keterangan,
            }).ToList(),
            new object?[] { "Total", null, null, null, null, null, null, data.Sum(t => t.Gross), data.Sum(t => t.Tara), data.Sum(t => t.Netto), null });
    }

    private async Task<TabelLaporan> MutasiStokAsync(DateOnly dari, DateOnly sampai, long? materialId)
    {
        var data = await _db.MutasiStok
            .Include(m => m.Material)
            .Where(m => m.Tanggal >= dari && m.Tanggal <= sampai)
            .Where(m => materialId == null || m.MaterialId == materialId)
            .OrderBy(m => m.Tanggal).ThenBy(m => m.Id)
            .ToListAsync();

        var masuk = data.Where(m => m.Arah == ArahMutasi.Masuk).Sum(m => m.Tonase);
        var keluar = data.Where(m => m.Arah == ArahMutasi.Keluar).Sum(m => m.Tonase);
        var judul = Judul(LaporanOperasional.MutasiStok) + (materialId is null || data.Count == 0 ? "" : $" ({data[0].Material!.Kode})");
        return new TabelLaporan(
            judul,
            new KolomLaporan[] { new("Tanggal"), new("Material"), new("Sumber"), new("Masuk (ton)", true), new("Keluar (ton)", true) },
            data.Select(m => new object?[]
            {
                m.Tanggal, $"{m.Material!.Kode} – {m.Material.Nama}", Label.Sumber(m.SumberTipe),
                m.Arah == ArahMutasi.Masuk ? m.Tonase : null, m.Arah == ArahMutasi.Keluar ? m.Tonase : null,
            }).ToList(),
            new object?[] { "Total", null, null, masuk, keluar });
    }
}
