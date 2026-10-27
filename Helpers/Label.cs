using ProyekAkhir.Models.Enums;

namespace ProyekAkhir.Helpers;

// Teks tampilan untuk nilai enum
public static class Label
{
    public static string Kelompok(KelompokMaterial kelompok) => kelompok switch
    {
        KelompokMaterial.Main => "Main Stok",
        KelompokMaterial.Sub => "Sub Stok",
        KelompokMaterial.NonStok => "Non-stok",
        _ => "-",
    };

    public static string Kategori(KategoriMaterial kategori) => kategori switch
    {
        KategoriMaterial.Raw => "Raw",
        KategoriMaterial.Tanah => "Tanah",
        KategoriMaterial.Olahan => "Olahan",
        KategoriMaterial.Base => "Base",
        KategoriMaterial.BatuKotor => "Batu Kotor",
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

    public static string MetodeBayar(MetodeBayar metode) => metode switch
    {
        Models.Enums.MetodeBayar.Cash => "Cash",
        Models.Enums.MetodeBayar.Transfer => "Transfer",
        Models.Enums.MetodeBayar.Deposito => "Deposito",
        Models.Enums.MetodeBayar.Tempo => "Tempo",
        _ => "-",
    };

    public static string Status(StatusApproval status) => status switch
    {
        StatusApproval.Pending => "Menunggu approval",
        StatusApproval.Approved => "Disetujui",
        StatusApproval.Rejected => "Ditolak",
        _ => "-",
    };

    // Kelas badge Bootstrap untuk status approval
    public static string StatusBadge(StatusApproval status) => status switch
    {
        StatusApproval.Pending => "text-bg-warning",
        StatusApproval.Approved => "text-bg-success",
        StatusApproval.Rejected => "text-bg-danger",
        _ => "text-bg-secondary",
    };

    public static string JenisKas(JenisKas jenis) => jenis switch
    {
        Models.Enums.JenisKas.Debit => "Debit (masuk)",
        Models.Enums.JenisKas.Kredit => "Kredit (keluar)",
        _ => "-",
    };

    public static string StatusPiutang(StatusPiutang status) => status switch
    {
        Models.Enums.StatusPiutang.BelumLunas => "Belum lunas",
        Models.Enums.StatusPiutang.Lunas => "Lunas",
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
