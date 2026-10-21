using ProyekAkhir.Models.Enums;

namespace ProyekAkhir.Helpers;

// Teks tampilan untuk nilai enum
public static class Label
{
    public static string Kelompok(KelompokMaterial kelompok) => kelompok switch
    {
        KelompokMaterial.Main => "Main Stok",
        KelompokMaterial.Sub => "Sub Stok",
        _ => "-",
    };

    public static string Kategori(KategoriMaterial kategori) => kategori switch
    {
        KategoriMaterial.Raw => "Raw",
        KategoriMaterial.Tanah => "Tanah",
        KategoriMaterial.Olahan => "Olahan",
        KategoriMaterial.Base => "Base",
        _ => "-",
    };
}
