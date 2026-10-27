namespace ProyekAkhir.Helpers;

// Pencarian teks sederhana (Tugas 12.3) untuk Laporan, Stok, dan Approval.
// Setiap kata kunci harus muncul di salah satu teks; huruf besar/kecil tidak dibedakan.
public static class Cari
{
    public static string[] Kata(string? kataKunci) =>
        (kataKunci ?? string.Empty).Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    public static bool Cocok(string? kataKunci, params string?[] teks)
    {
        var kata = Kata(kataKunci);
        return kata.All(k => teks.Any(t => t is not null && t.Contains(k, StringComparison.OrdinalIgnoreCase)));
    }
}
