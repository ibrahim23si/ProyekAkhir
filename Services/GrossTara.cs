namespace ProyekAkhir.Services;

// Aturan berat timbang gross/tara/netto (BR-12), dipakai Timbangan serta Produksi Raw dan Produksi Tanah (Tugas 12.6).
// Kelas murni tanpa database.
public static class GrossTara
{
    public static List<ErrorIsian> Validasi(decimal gross, decimal tara)
    {
        var error = new List<ErrorIsian>();
        if (gross < 0)
        {
            error.Add(new("Gross", "Gross tidak boleh negatif."));
        }

        if (tara < 0)
        {
            error.Add(new("Tara", "Tara tidak boleh negatif."));
        }
        else if (tara > gross)
        {
            // T023
            error.Add(new("Tara", "Tara tidak boleh lebih besar dari gross."));
        }

        return error;
    }

    // Netto = gross − tara (2 desimal); 0 diterima (T024)
    public static decimal Netto(decimal gross, decimal tara) =>
        PembulatanTonase.Bulatkan(PembulatanTonase.Bulatkan(gross) - PembulatanTonase.Bulatkan(tara));
}
