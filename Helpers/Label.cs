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

    public static string SumberRaw(SumberRaw sumber) => sumber switch
    {
        Models.Enums.SumberRaw.Tambang => "Tambang",
        Models.Enums.SumberRaw.Supplier => "Supplier",
        _ => "-",
    };

    public static string JenisKeluar(JenisKeluar jenis) => jenis switch
    {
        Models.Enums.JenisKeluar.Jual => "Jual Material",
        Models.Enums.JenisKeluar.Keluar => "Keluar Material",
        Models.Enums.JenisKeluar.Utm => "Keluar UTM",
        _ => "-",
    };

    public static string Sumber(SumberTipe sumber) => sumber switch
    {
        SumberTipe.SaldoAwal => "Saldo awal",
        SumberTipe.ProduksiRaw => "Produksi Raw",
        SumberTipe.ProduksiTanah => "Produksi Tanah",
        SumberTipe.TerimaRaw => "Terima Raw",
        SumberTipe.PembentukanBase => "Pembentukan Base",
        SumberTipe.Timbangan => "Timbangan",
        _ => "-",
    };
}
