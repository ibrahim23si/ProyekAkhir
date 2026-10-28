using ClosedXML.Excel;
using ProyekAkhir.Helpers;

namespace ProyekAkhir.Services;

// Ekspor laporan ke Excel .xlsx (bagian 6, Tugas 12.4, keputusan Baim 2026-10-27; menggantikan CSV).
// Isi sama dengan tabel di layar (satu TabelLaporan). Kelas murni tanpa database.
// Angka dan tanggal ditulis sebagai sel angka/tanggal asli, jadi Excel menampilkannya sesuai bahasa komputer
// (Indonesia: 1.250.000,00) dan tetap bisa dijumlah. Teks selalu ditulis sebagai teks, tidak pernah dijalankan sebagai rumus.
public static class ExcelLaporan
{
    public const string ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
    public const string Perusahaan = "PT. Inti Teknosarana Bangun";

    public const int BarisHeader = 5;
    private const string FormatAngka = "#,##0.00";
    private const string FormatTanggal = "dd/mm/yyyy";

    public static byte[] Buat(TabelLaporan tabel, DateOnly dari, DateOnly sampai, string? cari = null)
    {
        using var buku = new XLWorkbook();
        var lembar = buku.Worksheets.Add("Laporan");
        var jumlahKolom = tabel.Kolom.Count;

        // Kepala laporan: judul, perusahaan, periode (+ kata kunci pencarian bila ada)
        lembar.Cell(1, 1).SetValue(tabel.Judul).Style.Font.SetBold().Font.SetFontSize(14);
        lembar.Cell(2, 1).SetValue(Perusahaan);
        var periode = $"Periode {Format.Tanggal(dari)} – {Format.Tanggal(sampai)}";
        if (Cari.Kata(cari).Length > 0)
        {
            periode += $" · pencarian \"{cari!.Trim()}\"";
        }

        lembar.Cell(3, 1).SetValue(periode);

        for (var i = 0; i < jumlahKolom; i++)
        {
            lembar.Cell(BarisHeader, i + 1).SetValue(tabel.Kolom[i].Nama);
        }

        var header = lembar.Range(BarisHeader, 1, BarisHeader, jumlahKolom);
        header.Style.Font.SetBold().Fill.SetBackgroundColor(XLColor.FromHtml("#D9E1F2"))
            .Alignment.SetWrapText(true).Alignment.SetVertical(XLAlignmentVerticalValues.Center);

        var baris = BarisHeader + 1;
        foreach (var isi in tabel.Baris)
        {
            TulisBaris(lembar, baris++, tabel.Kolom, isi);
        }

        if (tabel.Baris.Count == 0)
        {
            lembar.Cell(baris++, 1).SetValue("Tidak ada data.");
        }
        else if (tabel.Total is not null)
        {
            TulisBaris(lembar, baris, tabel.Kolom, tabel.Total);
            lembar.Range(baris, 1, baris, jumlahKolom).Style.Font.SetBold()
                .Border.SetTopBorder(XLBorderStyleValues.Thin);
            baris++;
        }

        // Garis tipis untuk seluruh tabel, header tetap terlihat saat digulir, filter di header
        var tabelExcel = lembar.Range(BarisHeader, 1, baris - 1, jumlahKolom);
        tabelExcel.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin);
        if (tabel.Baris.Count > 0)
        {
            lembar.Range(BarisHeader, 1, BarisHeader + tabel.Baris.Count, jumlahKolom).SetAutoFilter();
        }

        lembar.SheetView.FreezeRows(BarisHeader);

        // Lebar kolom mengikuti isi (judul di baris 1–3 tidak ikut dihitung), dibatasi agar keterangan panjang tidak melebar
        for (var i = 1; i <= jumlahKolom; i++)
        {
            var kolom = lembar.Column(i);
            kolom.AdjustToContents(BarisHeader, baris - 1);
            kolom.Width = Math.Clamp(kolom.Width + 2, 10, 50);
        }

        lembar.PageSetup.PageOrientation = XLPageOrientation.Landscape;
        lembar.PageSetup.FitToPages(1, 0);
        lembar.PageSetup.SetRowsToRepeatAtTop(BarisHeader, BarisHeader);

        using var aliran = new MemoryStream();
        buku.SaveAs(aliran);
        return aliran.ToArray();
    }

    private static void TulisBaris(IXLWorksheet lembar, int baris, IReadOnlyList<KolomLaporan> kolom, object?[] isi)
    {
        for (var i = 0; i < kolom.Count; i++)
        {
            var sel = lembar.Cell(baris, i + 1);
            switch (isi[i])
            {
                case null:
                    break;
                case DateOnly d:
                    sel.SetValue(d.ToDateTime(TimeOnly.MinValue));
                    sel.Style.NumberFormat.Format = FormatTanggal;
                    sel.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                    break;
                case TimeOnly t:
                    sel.SetValue(t.ToTimeSpan());
                    sel.Style.NumberFormat.Format = "hh:mm";
                    sel.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                    break;
                case decimal m:
                    sel.SetValue(m);
                    sel.Style.NumberFormat.Format = FormatAngka;
                    break;
                case int n:
                    sel.SetValue(n);
                    sel.Style.NumberFormat.Format = "#,##0";
                    break;
                default:
                    // SetValue(string) selalu menyimpan teks; "=..." tidak menjadi rumus
                    sel.SetValue(isi[i]!.ToString());
                    break;
            }

            if (kolom[i].Angka)
            {
                sel.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
            }
        }
    }
}
