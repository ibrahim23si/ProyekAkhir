using System.ComponentModel.DataAnnotations;

namespace ProyekAkhir.ViewModels;

// Isian form Produksi Tanah. Gross/tara dicek GrossTara, netto negatif ditolak ProduksiTanahService.Validasi (T066).
public class ProduksiTanahFormViewModel
{
    // Null = tambah, terisi = ubah
    public long? Id { get; set; }

    [Required(ErrorMessage = "Tanggal wajib diisi.")]
    [Display(Name = "Tanggal")]
    public DateOnly? Tanggal { get; set; }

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

    [Display(Name = "Keterangan")]
    public string? Keterangan { get; set; }

    public bool IsUbah => Id.HasValue;
}
