using System.Text.Json;

namespace ProyekAkhir.Services;

// Satu baris tabel detail activity log: nilai kolom sebelum dan sesudah aktivitas
public sealed record BarisNilai(string Kolom, string Sebelum, string Sesudah, bool Berubah);

// Menyiapkan isi halaman Activity Log (Iterasi 5, BR-39). Kelas murni agar bisa diuji tanpa database.
public static class ActivityLogTampilan
{
    public const int PerHalaman = 50;

    // Ditampilkan bila kolom tidak ada di salah satu sisi (mis. sebelum pada aksi tambah) atau bernilai null
    public const string Kosong = "-";

    // Menggabungkan kolom dari JSON sebelum dan sesudah, urut menurut nama kolom
    public static List<BarisNilai> Baris(string? sebelum, string? sesudah)
    {
        var lama = Baca(sebelum);
        var baru = Baca(sesudah);

        return lama.Keys.Union(baru.Keys)
            .Order(StringComparer.Ordinal)
            .Select(kolom =>
            {
                var s = lama.GetValueOrDefault(kolom, Kosong);
                var t = baru.GetValueOrDefault(kolom, Kosong);
                return new BarisNilai(kolom, s, t, s != t);
            })
            .ToList();
    }

    // Jumlah halaman paling sedikit 1; halaman di luar batas dikembalikan ke batas terdekat
    public static int JumlahHalaman(int jumlahData) => Math.Max(1, (jumlahData + PerHalaman - 1) / PerHalaman);

    public static int HalamanValid(int halaman, int jumlahData) => Math.Clamp(halaman, 1, JumlahHalaman(jumlahData));

    private static Dictionary<string, string> Baca(string? json)
    {
        var hasil = new Dictionary<string, string>();
        if (string.IsNullOrEmpty(json))
        {
            return hasil;
        }

        using var dokumen = JsonDocument.Parse(json);
        foreach (var kolom in dokumen.RootElement.EnumerateObject())
        {
            hasil[kolom.Name] = kolom.Value.ValueKind switch
            {
                JsonValueKind.Null => Kosong,
                JsonValueKind.String => kolom.Value.GetString()!,
                _ => kolom.Value.GetRawText(),
            };
        }

        return hasil;
    }
}
