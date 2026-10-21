using System.ComponentModel.DataAnnotations;

namespace ProyekAkhir.ViewModels;

// Isian form saldo awal satu material
public class SaldoAwalFormViewModel
{
    [Required(ErrorMessage = "Material wajib dipilih.")]
    [Display(Name = "Material")]
    public long? MaterialId { get; set; }

    [Required(ErrorMessage = "Tanggal wajib diisi.")]
    [Display(Name = "Tanggal")]
    public DateOnly? Tanggal { get; set; }

    // NUMERIC(12,2): maksimal 9.999.999.999,99
    [Required(ErrorMessage = "Tonase wajib diisi.")]
    [Range(typeof(decimal), "0.01", "9999999999.99",
        ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true,
        ErrorMessage = "Tonase harus lebih dari 0 dan maksimal 9.999.999.999,99.")]
    [Display(Name = "Tonase (ton)")]
    public decimal? Tonase { get; set; }

    // True jika material ini sudah punya saldo awal (mode ubah)
    public bool IsUbah { get; set; }
}
