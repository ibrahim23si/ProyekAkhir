using ProyekAkhir.Models.Enums;

namespace ProyekAkhir.Services;

// Validasi Pembentukan Base (BR-08 s.d. BR-10). Kelas murni tanpa database,
// dipakai MutasiBuilder.UntukPembentukanBase (WB-08, WB-09).
public static class PembentukanBaseValidator
{
    public const string PesanJumlahTidakSama = "Jumlah produk akhir harus sama dengan jumlah seluruh bahan.";
    public const string PesanTonaseHasil = "Jumlah produk akhir harus lebih dari 0.";

    // Mengembalikan daftar error; kosong berarti valid
    public static List<string> Validasi(KategoriMaterial kategoriProduk, decimal tonaseHasil, IReadOnlyList<BarisDetail> bahan)
    {
        var error = new List<string>();

        // BR-08
        if (kategoriProduk != KategoriMaterial.Base)
        {
            error.Add("Produk akhir harus Base A atau Base B.");
        }

        if (tonaseHasil <= 0)
        {
            error.Add(PesanTonaseHasil);
        }

        // BR-09
        if (bahan.Any(b => b.Kategori is not (KategoriMaterial.Tanah or KategoriMaterial.Olahan)))
        {
            error.Add("Bahan hanya boleh material Tanah atau material olahan.");
        }

        if (!bahan.Any(b => b.Kategori == KategoriMaterial.Tanah) || !bahan.Any(b => b.Kategori == KategoriMaterial.Olahan))
        {
            error.Add("Bahan minimal terdiri atas satu material Tanah dan satu material olahan.");
        }

        if (bahan.Select(b => b.MaterialId).Distinct().Count() != bahan.Count)
        {
            error.Add("Material bahan tidak boleh ganda.");
        }

        if (bahan.Any(b => b.Tonase <= 0))
        {
            error.Add("Tonase setiap bahan harus lebih dari 0.");
        }

        // BR-10
        if (!PembulatanTonase.Sama(bahan.Sum(b => b.Tonase), tonaseHasil))
        {
            error.Add(PesanJumlahTidakSama);
        }

        return error;
    }
}
