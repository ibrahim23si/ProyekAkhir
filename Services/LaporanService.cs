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

    public static string Judul(LaporanKeuangan jenis) => jenis switch
    {
        LaporanKeuangan.JualMaterial => "Jual Material",
        LaporanKeuangan.Kas => "Kas",
        LaporanKeuangan.Piutang => "Piutang",
        LaporanKeuangan.AjuKas => "Aju Kas",
        _ => "-",
    };

    public static string Judul(KelompokPenjualan kelompok) => kelompok switch
    {
        KelompokPenjualan.MaterialStok => "Material stok",
        KelompokPenjualan.BatuKotor => "Batu Kotor",
        _ => "-",
    };

    // status untuk Jual Material dan Aju Kas, statusPiutang untuk Piutang, kelompok hanya Jual Material
    public Task<TabelLaporan> KeuanganAsync(LaporanKeuangan jenis, DateOnly dari, DateOnly sampai,
        StatusApproval? status = null, StatusPiutang? statusPiutang = null, KelompokPenjualan? kelompok = null) => jenis switch
    {
        LaporanKeuangan.JualMaterial => JualMaterialAsync(dari, sampai, status, kelompok),
        LaporanKeuangan.Kas => KasAsync(dari, sampai),
        LaporanKeuangan.Piutang => PiutangAsync(dari, sampai, statusPiutang),
        LaporanKeuangan.AjuKas => AjuKasAsync(dari, sampai, status),
        _ => throw new ArgumentOutOfRangeException(nameof(jenis)),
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
                new("Tanggal"), new("Sumber"), new("Supplier"), new("Nopol"), new("Gross (ton)", true), new("Tara (ton)", true), new("Netto (ton)", true),
                new("Jam mulai"), new("Jam selesai"), new("Total jam", true), new("Produktivitas (ton/jam)", true), new("Keterangan"),
            },
            data.Select(p => new object?[]
            {
                p.Tanggal, Label.SumberRaw(p.Sumber), p.Supplier?.Nama, p.Nopol, p.Gross, p.Tara, p.Tonase,
                p.JamMulai, p.JamSelesai, p.TotalJam, p.ProduktivitasPerJam, p.Keterangan,
            }).ToList(),
            new object?[] { "Total", null, null, null, data.Sum(p => p.Gross), data.Sum(p => p.Tara), data.Sum(p => p.Tonase), null, null, data.Sum(p => p.TotalJam ?? 0), null, null });
    }

    private async Task<TabelLaporan> ProduksiTanahAsync(DateOnly dari, DateOnly sampai)
    {
        var data = await _db.ProduksiTanah
            .Where(p => p.Tanggal >= dari && p.Tanggal <= sampai)
            .OrderBy(p => p.Tanggal).ThenBy(p => p.Id)
            .ToListAsync();

        return new TabelLaporan(
            Judul(LaporanOperasional.ProduksiTanah),
            new KolomLaporan[] { new("Tanggal"), new("Gross (ton)", true), new("Tara (ton)", true), new("Netto (ton)", true), new("Keterangan") },
            data.Select(p => new object?[] { p.Tanggal, p.Gross, p.Tara, p.Tonase, p.Keterangan }).ToList(),
            new object?[] { "Total", data.Sum(p => p.Gross), data.Sum(p => p.Tara), data.Sum(p => p.Tonase), null });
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
                new("Tanggal"), new("Raw diolah (ton)", true, Dijumlah: false), new("Hasil olahan"),
                new("Gross (ton)", true), new("Tara (ton)", true), new("Netto (ton)", true), new("Keterangan"),
            },
            data.SelectMany(t => t.Detail.OrderBy(d => d.Material!.Kode).Select(d => new object?[]
            {
                t.Tanggal, t.TonaseRaw, $"{d.Material!.Kode} – {d.Material.Nama}", d.Gross, d.Tara, d.Tonase, t.Keterangan,
            })).ToList(),
            new object?[]
            {
                "Total", data.Sum(t => t.TonaseRaw), null,
                data.Sum(t => t.Detail.Sum(d => d.Gross)), data.Sum(t => t.Detail.Sum(d => d.Tara)), data.Sum(t => t.Detail.Sum(d => d.Tonase)), null,
            });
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
                new("Tanggal"), new("Produk akhir"), new("Tonase hasil (ton)", true, Dijumlah: false), new("Bahan"),
                new("Gross bahan (ton)", true), new("Tara bahan (ton)", true), new("Netto bahan (ton)", true), new("Keterangan"),
            },
            data.SelectMany(p => p.Detail.OrderBy(d => d.Material!.Kategori).ThenBy(d => d.Material!.Kode).Select(d => new object?[]
            {
                p.Tanggal, p.MaterialBase!.Kode, p.TonaseHasil, $"{d.Material!.Kode} – {d.Material.Nama}", d.Gross, d.Tara, d.Tonase, p.Keterangan,
            })).ToList(),
            new object?[]
            {
                "Total", null, data.Sum(p => p.TonaseHasil), null,
                data.Sum(p => p.Detail.Sum(d => d.Gross)), data.Sum(p => p.Detail.Sum(d => d.Tara)), data.Sum(p => p.Detail.Sum(d => d.Tonase)), null,
            });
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

    // ---------- Penjualan dan keuangan ----------

    // Periode menurut tanggal tiket Timbangan, sama dengan dashboard.
    // kelompok: material stok (Main/Sub) atau Batu Kotor (non_stok, draf 23); null = semua
    private async Task<TabelLaporan> JualMaterialAsync(DateOnly dari, DateOnly sampai, StatusApproval? status, KelompokPenjualan? kelompok)
    {
        var batuKotor = kelompok == KelompokPenjualan.BatuKotor;
        var data = await _db.JualMaterial
            .Include(j => j.Timbangan).ThenInclude(t => t!.Customer)
            .Include(j => j.Timbangan).ThenInclude(t => t!.Material)
            .Include(j => j.Penyetuju)
            .Where(j => j.Timbangan!.Tanggal >= dari && j.Timbangan.Tanggal <= sampai)
            .Where(j => status == null || j.Status == status)
            .Where(j => kelompok == null || (j.Timbangan!.Material!.Kelompok == KelompokMaterial.NonStok) == batuKotor)
            .OrderBy(j => j.Timbangan!.Tanggal).ThenBy(j => j.NomorTransaksi)
            .ToListAsync();

        var keterangan = new[] { kelompok is null ? null : Judul(kelompok.Value), status is null ? null : Label.Status(status.Value) }
            .Where(k => k is not null);
        return new TabelLaporan(
            Judul(LaporanKeuangan.JualMaterial) + (keterangan.Any() ? $" ({string.Join(", ", keterangan)})" : ""),
            new KolomLaporan[]
            {
                new("No. transaksi"), new("Tanggal tiket"), new("No. tiket"), new("Customer"), new("Material"), new("Kelompok"),
                new("Netto (ton)", true), new("Harga satuan (Rp)", true), new("Total (Rp)", true), new("Metode bayar"),
                new("Jatuh tempo"), new("Status"), new("Diputuskan oleh"), new("Catatan penolakan"),
            },
            data.Select(j => new object?[]
            {
                j.NomorTransaksi, j.Timbangan!.Tanggal, j.Timbangan.NomorTiket, j.Timbangan.Customer?.Nama, j.Timbangan.Material!.Kode,
                Judul(j.Timbangan.Material.Kelompok == KelompokMaterial.NonStok ? KelompokPenjualan.BatuKotor : KelompokPenjualan.MaterialStok),
                j.Timbangan.Netto, j.HargaSatuan, j.TotalHarga, Label.MetodeBayar(j.MetodeBayar),
                j.TanggalJatuhTempo, Label.Status(j.Status), j.Penyetuju?.Name, j.CatatanReject,
            }).ToList(),
            new object?[]
            {
                "Total", null, null, null, null, null, data.Sum(j => j.Timbangan!.Netto), null, data.Sum(j => j.TotalHarga),
                null, null, null, null, null,
            });
    }

    // Saldo awal sebelum periode, lalu saldo berjalan per baris (BR-26), sama dengan halaman Laporan Kas
    private async Task<TabelLaporan> KasAsync(DateOnly dari, DateOnly sampai)
    {
        var saldoAwal = await _db.LapKas
            .Where(k => k.Tanggal < dari)
            .SumAsync(k => k.Jenis == JenisKas.Debit ? k.Nominal : -k.Nominal);
        var data = await _db.LapKas
            .Include(k => k.JualMaterial)
            .Include(k => k.AjuKas)
            .Where(k => k.Tanggal >= dari && k.Tanggal <= sampai)
            .OrderBy(k => k.Tanggal).ThenBy(k => k.Id)
            .ToListAsync();
        var berjalan = KasService.SaldoBerjalan(saldoAwal, data);

        var baris = new List<object?[]> { new object?[] { null, $"Saldo sebelum {Format.Tanggal(dari)}", null, null, null, saldoAwal } };
        baris.AddRange(berjalan.Select(b => new object?[]
        {
            b.Data.Tanggal, b.Data.Keterangan,
            b.Data.JualMaterial?.NomorTransaksi ?? b.Data.AjuKas?.NomorPengajuan ?? "Manual",
            b.Data.Jenis == JenisKas.Debit ? b.Data.Nominal : null,
            b.Data.Jenis == JenisKas.Kredit ? b.Data.Nominal : null,
            b.Saldo,
        }));

        var debit = data.Where(k => k.Jenis == JenisKas.Debit).Sum(k => k.Nominal);
        var kredit = data.Where(k => k.Jenis == JenisKas.Kredit).Sum(k => k.Nominal);
        return new TabelLaporan(
            Judul(LaporanKeuangan.Kas),
            new KolomLaporan[]
            {
                new("Tanggal"), new("Keterangan"), new("Sumber"), new("Debit (Rp)", true), new("Kredit (Rp)", true), new("Saldo (Rp)", true, Dijumlah: false),
            },
            baris,
            new object?[] { "Total", null, null, debit, kredit, saldoAwal + debit - kredit });
    }

    // Periode menurut tanggal jatuh tempo
    private async Task<TabelLaporan> PiutangAsync(DateOnly dari, DateOnly sampai, StatusPiutang? status)
    {
        var data = await _db.Piutang
            .Include(p => p.JualMaterial).ThenInclude(j => j!.Timbangan).ThenInclude(t => t!.Customer)
            .Where(p => p.TanggalJatuhTempo >= dari && p.TanggalJatuhTempo <= sampai)
            .Where(p => status == null || p.Status == status)
            .OrderBy(p => p.TanggalJatuhTempo).ThenBy(p => p.Id)
            .ToListAsync();

        return new TabelLaporan(
            Judul(LaporanKeuangan.Piutang) + (status is null ? "" : $" ({Label.StatusPiutang(status.Value)})"),
            new KolomLaporan[]
            {
                new("No. transaksi"), new("Customer"), new("Nominal (Rp)", true), new("Jatuh tempo"), new("Status"), new("Tanggal lunas"),
            },
            data.Select(p => new object?[]
            {
                p.JualMaterial!.NomorTransaksi, p.JualMaterial.Timbangan?.Customer?.Nama, p.Nominal, p.TanggalJatuhTempo,
                Label.StatusPiutang(p.Status), p.TanggalLunas,
            }).ToList(),
            new object?[] { "Total", null, data.Sum(p => p.Nominal), null, null, null });
    }

    private async Task<TabelLaporan> AjuKasAsync(DateOnly dari, DateOnly sampai, StatusApproval? status)
    {
        var data = await _db.AjuKas
            .Include(a => a.Penyetuju)
            .Where(a => a.Tanggal >= dari && a.Tanggal <= sampai)
            .Where(a => status == null || a.Status == status)
            .OrderBy(a => a.Tanggal).ThenBy(a => a.NomorPengajuan)
            .ToListAsync();

        return new TabelLaporan(
            Judul(LaporanKeuangan.AjuKas) + (status is null ? "" : $" ({Label.Status(status.Value)})"),
            new KolomLaporan[]
            {
                new("No. pengajuan"), new("Tanggal"), new("Keperluan"), new("Nominal (Rp)", true), new("Status"),
                new("Diputuskan oleh"), new("Catatan penolakan"), new("Pengembalian (Rp)", true), new("Tanggal pengembalian"),
            },
            data.Select(a => new object?[]
            {
                a.NomorPengajuan, a.Tanggal, a.Keterangan, a.Nominal, Label.Status(a.Status),
                a.Penyetuju?.Name, a.CatatanReject, a.NominalRefund, a.TanggalRefund,
            }).ToList(),
            new object?[] { "Total", null, null, data.Sum(a => a.Nominal), null, null, null, data.Sum(a => a.NominalRefund ?? 0), null });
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
