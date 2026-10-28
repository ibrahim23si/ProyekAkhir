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

// Angka = rata kanan di tabel dan ditulis sebagai sel angka di Excel.
// Dijumlah = total kolom adalah jumlah nilai barisnya, sehingga bisa dihitung ulang setelah pencarian.
public record KolomLaporan(string Nama, bool Angka = false, bool Dijumlah = true);

// Isi satu laporan: dipakai tampilan tabel dan ekspor Excel agar isinya selalu sama.
// Sel bertipe DateOnly, TimeOnly, decimal, int, string, atau null.
public record TabelLaporan(
    string Judul,
    IReadOnlyList<KolomLaporan> Kolom,
    IReadOnlyList<object?[]> Baris,
    object?[]? Total = null);

// Pencarian laporan (Tugas 12.3): baris disimpan bila setiap kata kunci muncul di salah satu sel teks/tanggal.
// Total kolom yang Dijumlah dihitung ulang dari baris tersisa; total kolom lain dikosongkan.
public static class SaringLaporan
{
    public static TabelLaporan Cari(TabelLaporan tabel, string? kataKunci)
    {
        if (Helpers.Cari.Kata(kataKunci).Length == 0)
        {
            return tabel;
        }

        var baris = tabel.Baris
            .Where(b => Helpers.Cari.Cocok(kataKunci, b.Select(Teks).ToArray()))
            .ToList();

        object?[]? total = null;
        if (tabel.Total is not null)
        {
            total = new object?[tabel.Total.Length];
            for (var i = 0; i < total.Length; i++)
            {
                total[i] = tabel.Total[i] is not decimal
                    ? tabel.Total[i]
                    : tabel.Kolom[i].Dijumlah ? baris.Sum(b => b[i] as decimal? ?? 0) : null;
            }
        }

        return tabel with { Baris = baris, Total = total };
    }

    // Angka tidak ikut dicari; tanggal dicocokkan dengan format tampilan (dd/MM/yyyy)
    private static string? Teks(object? sel) => sel switch
    {
        string t => t,
        DateOnly d => Helpers.Format.Tanggal(d),
        _ => null,
    };
}
