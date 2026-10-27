using System.Globalization;
using System.Text;

namespace ProyekAkhir.Services;

// Laporan operasional (F-17), akses super_admin + admin_operasional
public enum LaporanOperasional
{
    ProduksiRaw,
    ProduksiTanah,
    TerimaRaw,
    PembentukanBase,
    Timbangan,
    MutasiStok,
}

// Laporan penjualan dan keuangan (F-17), akses super_admin + kasir
public enum LaporanKeuangan
{
    JualMaterial,
    Kas,
    Piutang,
    AjuKas,
}

// Filter kelompok laporan Jual Material (draf 23): material stok (Main/Sub) atau Batu Kotor (non_stok)
public enum KelompokPenjualan
{
    MaterialStok,
    BatuKotor,
}

// Angka = rata kanan di tabel dan ditulis sebagai angka di CSV
public record KolomLaporan(string Nama, bool Angka = false);

// Isi satu laporan: dipakai tampilan tabel dan ekspor CSV agar isinya selalu sama.
// Sel bertipe DateOnly, TimeOnly, decimal, int, string, atau null.
public record TabelLaporan(
    string Judul,
    IReadOnlyList<KolomLaporan> Kolom,
    IReadOnlyList<object?[]> Baris,
    object?[]? Total = null);

// Ekspor CSV untuk Excel (bagian 6): UTF-8 dengan BOM, pemisah koma, angka tanpa pemisah ribuan
// dengan titik desimal, tanggal yyyy-MM-dd. Kelas murni tanpa database.
public static class CsvLaporan
{
    public const char Pemisah = ',';

    public static byte[] Buat(TabelLaporan tabel)
    {
        var sb = new StringBuilder();
        TulisBaris(sb, tabel.Kolom.Select(k => (object?)k.Nama));
        foreach (var baris in tabel.Baris)
        {
            TulisBaris(sb, baris);
        }

        if (tabel.Total is not null)
        {
            TulisBaris(sb, tabel.Total);
        }

        // GetPreamble = BOM UTF-8 (EF BB BF) agar Excel membaca huruf seperti "–" dengan benar
        var utf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);
        return utf8.GetPreamble().Concat(utf8.GetBytes(sb.ToString())).ToArray();
    }

    public static string Sel(object? nilai) => nilai switch
    {
        null => string.Empty,
        DateOnly d => d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        TimeOnly t => t.ToString("HH:mm", CultureInfo.InvariantCulture),
        decimal m => m.ToString("0.00", CultureInfo.InvariantCulture),
        IFormattable f => f.ToString(null, CultureInfo.InvariantCulture),
        _ => Kutip(nilai.ToString() ?? string.Empty),
    };

    // RFC 4180: teks berisi pemisah, kutip, atau baris baru diapit kutip ganda; kutip digandakan.
    // Teks yang diawali = + - @ diberi petik tunggal agar tidak dijalankan sebagai rumus Excel.
    public static string Kutip(string teks)
    {
        if (teks.Length > 0 && "=+-@".Contains(teks[0]))
        {
            teks = "'" + teks;
        }

        return teks.IndexOfAny(new[] { Pemisah, '"', '\n', '\r' }) >= 0
            ? "\"" + teks.Replace("\"", "\"\"") + "\""
            : teks;
    }

    private static void TulisBaris(StringBuilder sb, IEnumerable<object?> sel)
    {
        sb.Append(string.Join(Pemisah, sel.Select(Sel)));
        sb.Append("\r\n");
    }
}
