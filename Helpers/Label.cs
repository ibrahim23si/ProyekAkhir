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

    // Activity log (Iterasi 5, Tugas 13.8)
    public static string Aksi(AksiLog aksi) => aksi switch
    {
        AksiLog.Tambah => "Tambah",
        AksiLog.Ubah => "Ubah",
        AksiLog.Hapus => "Hapus",
        AksiLog.Approve => "Approve",
        AksiLog.Tolak => "Tolak",
        _ => "-",
    };

    public static string AksiBadge(AksiLog aksi) => aksi switch
    {
        AksiLog.Tambah => "text-bg-success",
        AksiLog.Ubah => "text-bg-primary",
        AksiLog.Hapus => "text-bg-danger",
        AksiLog.Approve => "text-bg-success",
        AksiLog.Tolak => "text-bg-warning",
        _ => "text-bg-secondary",
    };

    // Nama tabel di activity_logs.modul -> nama modul di menu; tabel lain ditampilkan apa adanya
    public static string Modul(string modul) => modul switch
    {
        "users" => "Pengguna",
        "materials" => "Material",
        "customers" => "Customer",
        "suppliers" => "Supplier",
        "transporters" => "Transporter",
        "targets" => "Target",
        "produksi_raw" => "Produksi Raw",
        "produksi_tanah" => "Produksi Tanah",
        "terima_raw" => "Terima Raw",
        "terima_raw_detail" => "Terima Raw (detail)",
        "pembentukan_base" => "Pembentukan Base",
        "pembentukan_base_detail" => "Pembentukan Base (detail)",
        "timbangan" => "Timbangan",
        "jual_material" => "Jual Material",
        "piutang" => "Piutang",
        "aju_kas" => "Aju Kas",
        "lap_kas" => "Laporan Kas",
        // Hanya baris saldo awal yang dicatat dari mutasi_stok (BR-38)
        "mutasi_stok" => "Saldo Awal Stok",
        _ => modul,
    };
}
