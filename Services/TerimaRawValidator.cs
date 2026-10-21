using ProyekAkhir.Models.Enums;

namespace ProyekAkhir.Services;

// Validasi Terima Raw (BR-06, BR-07). Kelas murni tanpa database, diuji WB-01 s.d. WB-03.
public static class TerimaRawValidator
{
    public const string PesanTotalTidakSama = "Total hasil olahan harus sama dengan jumlah Raw yang diproses.";
    public const string PesanTonaseRaw = "Jumlah Raw yang diproses harus lebih dari 0.";

    // Mengembalikan daftar error; kosong berarti valid
    public static List<string> Validasi(decimal tonaseRaw, IReadOnlyList<BarisDetail> details)
    {
        var error = new List<string>();

        // BR-06
        if (tonaseRaw <= 0)
        {
            error.Add(PesanTonaseRaw);
        }

        if (details.Count == 0)
        {
            error.Add("Minimal satu hasil olahan harus diisi.");
            return error;
        }

        if (details.Any(d => d.Kategori != KategoriMaterial.Olahan))
        {
            error.Add("Hasil olahan harus material berkategori olahan.");
        }

        if (details.Select(d => d.MaterialId).Distinct().Count() != details.Count)
        {
            error.Add("Material hasil olahan tidak boleh ganda.");
        }

        if (details.Any(d => d.Tonase <= 0))
        {
            error.Add("Tonase setiap hasil olahan harus lebih dari 0.");
        }

        // BR-07
        if (!PembulatanTonase.Sama(details.Sum(d => d.Tonase), tonaseRaw))
        {
            error.Add(PesanTotalTidakSama);
        }

        return error;
    }
}
