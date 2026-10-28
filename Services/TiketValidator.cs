using ProyekAkhir.Models.Enums;

namespace ProyekAkhir.Services;

// Isian Timbangan yang divalidasi (kolom wajib dasar sudah dicek DataAnnotations)
public record InputTimbangan(JenisKeluar JenisKeluar, long? CustomerId, decimal Gross, decimal Tara);

// Aturan tiket Timbangan (BR-11 s.d. BR-13). Kelas murni tanpa database, diuji WB-04, WB-05.
public static class TiketValidator
{
    public const string PesanTiketGanda = "Nomor tiket sudah digunakan.";

    // Tugas 12.5: nomor tiket dibuat sistem dari sequence PostgreSQL, 4 digit (0001, 0002, …; lewat 9999 menjadi 5 digit)
    public const string NamaUrutan = "nomor_tiket_seq";

    public static string NomorOtomatis(long urut) => urut.ToString("D4", System.Globalization.CultureInfo.InvariantCulture);

    // BR-13: trim dan huruf besar sebelum disimpan maupun dibandingkan
    public static string Normalisasi(string? nomorTiket) => (nomorTiket ?? string.Empty).Trim().ToUpperInvariant();

    // BR-13: nomor tiket boleh dipakai jika belum ada di daftar tiket tersimpan (setelah dinormalisasi)
    public static bool BolehDipakai(string nomorTiket, IEnumerable<string> tiketTerpakai)
    {
        var nomor = Normalisasi(nomorTiket);
        return !tiketTerpakai.Any(t => Normalisasi(t) == nomor);
    }

    public static List<ErrorIsian> Validasi(InputTimbangan input)
    {
        var error = new List<ErrorIsian>();

        // BR-11
        if (input.JenisKeluar == JenisKeluar.Jual && input.CustomerId is null)
        {
            error.Add(new("CustomerId", "Customer wajib dipilih untuk tiket jual."));
        }

        // BR-12
        if (input.Gross < 0)
        {
            error.Add(new("Gross", "Gross tidak boleh negatif."));
        }

        if (input.Tara < 0)
        {
            error.Add(new("Tara", "Tara tidak boleh negatif."));
        }
        else if (input.Tara > input.Gross)
        {
            // T023
            error.Add(new("Tara", "Tara tidak boleh lebih besar dari gross."));
        }

        return error;
    }

    // BR-12: netto = gross − tara (2 desimal); 0 diterima (T024)
    public static decimal HitungNetto(decimal gross, decimal tara) =>
        PembulatanTonase.Bulatkan(PembulatanTonase.Bulatkan(gross) - PembulatanTonase.Bulatkan(tara));
}
