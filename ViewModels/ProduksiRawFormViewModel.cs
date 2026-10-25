using System.ComponentModel.DataAnnotations;
using ProyekAkhir.Models.Enums;

namespace ProyekAkhir.ViewModels;

// Isian form Produksi Raw. Aturan bersyarat (supplier/jam) ada di ProduksiRawValidator.
public class ProduksiRawFormViewModel
{
    // Null = tambah, terisi = ubah
    public long? Id { get; set; }

    [Required(ErrorMessage = "Tanggal wajib diisi.")]
    [Display(Name = "Tanggal")]
    public DateOnly? Tanggal { get; set; }

    [Required(ErrorMessage = "Sumber wajib dipilih.")]
    [Display(Name = "Sumber Raw")]
    public SumberRaw? Sumber { get; set; }

    [Display(Name = "Supplier")]
    public long? SupplierId { get; set; }

    // Wajib untuk tambang maupun supplier; dirapikan dengan Nopol.Rapikan sebelum disimpan
    [Required(ErrorMessage = "Nopol wajib diisi.")]
    [StringLength(20, ErrorMessage = "Nopol maksimal 20 karakter.")]
    [Display(Name = "Nopol truk")]
    public string? Nopol { get; set; }

    // 0 diterima (T017); negatif ditolak di validator agar pesannya jelas (T018)
    [Required(ErrorMessage = "Tonase wajib diisi.")]
    [Range(typeof(decimal), "-9999999999.99", "9999999999.99",
        ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true,
        ErrorMessage = "Tonase maksimal 9.999.999.999,99.")]
    [Display(Name = "Tonase (ton)")]
    public decimal? Tonase { get; set; }

    [Display(Name = "Jam mulai")]
    public TimeOnly? JamMulai { get; set; }

    [Display(Name = "Jam selesai")]
    public TimeOnly? JamSelesai { get; set; }

    [Display(Name = "Keterangan")]
    public string? Keterangan { get; set; }

    public bool IsUbah => Id.HasValue;
}
