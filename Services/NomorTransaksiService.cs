using System.Globalization;
using Microsoft.EntityFrameworkCore;
using ProyekAkhir.Data;
using ProyekAkhir.Helpers;

namespace ProyekAkhir.Services;

// Format nomor PREFIX-yyyyMMdd-NNNN, urut per hari (BR-18, BR-23). Kelas murni tanpa database.
public static class NomorTransaksi
{
    public const string JualMaterial = "JM";
    public const string AjuKas = "AK";

    // Awalan satu hari, mis. "JM-20261025-"
    public static string Awalan(string prefix, DateOnly tanggal) =>
        $"{prefix}-{tanggal.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}-";

    // Nomor berikutnya setelah nomor-nomor yang sudah ada pada hari yang sama.
    // Nomor dengan awalan lain atau akhiran bukan angka diabaikan.
    public static string Berikutnya(string prefix, DateOnly tanggal, IEnumerable<string> nomorTersimpan)
    {
        var awalan = Awalan(prefix, tanggal);
        var terakhir = nomorTersimpan
            .Where(n => n.StartsWith(awalan, StringComparison.Ordinal))
            .Select(n => int.TryParse(n[awalan.Length..], NumberStyles.None, CultureInfo.InvariantCulture, out var urut) ? urut : 0)
            .DefaultIfEmpty(0)
            .Max();

        return awalan + (terakhir + 1).ToString("D4", CultureInfo.InvariantCulture);
    }
}

// Mengambil nomor berikutnya dari database, berdasarkan tanggal hari ini (Asia/Jakarta).
// Dua pengguna yang menyimpan bersamaan bisa mendapat nomor sama; unique index menolak yang kedua,
// sehingga service pemanggil mengulang pengambilan nomor saat terjadi pelanggaran unik.
public class NomorTransaksiService
{
    private readonly ApplicationDbContext _db;

    public NomorTransaksiService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<string> BerikutnyaJualMaterialAsync()
    {
        var awalan = NomorTransaksi.Awalan(NomorTransaksi.JualMaterial, Format.HariIniJakarta());
        var tersimpan = await _db.JualMaterial
            .Where(j => j.NomorTransaksi.StartsWith(awalan))
            .Select(j => j.NomorTransaksi)
            .ToListAsync();
        return NomorTransaksi.Berikutnya(NomorTransaksi.JualMaterial, Format.HariIniJakarta(), tersimpan);
    }

    public async Task<string> BerikutnyaAjuKasAsync()
    {
        var awalan = NomorTransaksi.Awalan(NomorTransaksi.AjuKas, Format.HariIniJakarta());
        var tersimpan = await _db.AjuKas
            .Where(a => a.NomorPengajuan.StartsWith(awalan))
            .Select(a => a.NomorPengajuan)
            .ToListAsync();
        return NomorTransaksi.Berikutnya(NomorTransaksi.AjuKas, Format.HariIniJakarta(), tersimpan);
    }
}
