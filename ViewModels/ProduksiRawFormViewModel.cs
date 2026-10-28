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

    // Tugas 12.6: tonase (netto) = gross − tara dihitung server. Negatif dan tara > gross ditolak
    // di GrossTara agar pesannya jelas; netto 0 diterima (T017).
    [Required(ErrorMessage = "Gross wajib diisi.")]
    [Range(typeof(decimal), "-9999999999.99", "9999999999.99",
        ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true,
        ErrorMessage = "Gross maksimal 9.999.999.999,99.")]
    [Display(Name = "Gross (ton)")]
    public decimal? Gross { get; set; }

    [Required(ErrorMessage = "Tara wajib diisi.")]
    [Range(typeof(decimal), "-9999999999.99", "9999999999.99",
        ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true,
        ErrorMessage = "Tara maksimal 9.999.999.999,99.")]
    [Display(Name = "Tara (ton)")]
    public decimal? Tara { get; set; }

    [Display(Name = "Jam mulai")]
    public TimeOnly? JamMulai { get; set; }

    [Display(Name = "Jam selesai")]
    public TimeOnly? JamSelesai { get; set; }

    [Display(Name = "Keterangan")]
    public string? Keterangan { get; set; }

    public bool IsUbah => Id.HasValue;
}
