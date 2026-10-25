using System.ComponentModel.DataAnnotations;

namespace ProyekAkhir.ViewModels;

// Isian form Aju Kas. Nominal 0 / negatif ditolak di AjuKasValidator agar pesannya jelas (T060).
public class AjuKasFormViewModel
{
    // Null = tambah, terisi = ubah
    public long? Id { get; set; }

    // Hanya untuk tampilan saat ubah
    public string? NomorPengajuan { get; set; }

    [Required(ErrorMessage = "Tanggal wajib diisi.")]
    [Display(Name = "Tanggal")]
    public DateOnly? Tanggal { get; set; }

    [Required(ErrorMessage = "Keterangan wajib diisi.")]
    [Display(Name = "Keperluan")]
    public string? Keterangan { get; set; }

    [Required(ErrorMessage = "Nominal wajib diisi.")]
    [Range(typeof(decimal), "-9999999999999.99", "9999999999999.99",
        ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true,
        ErrorMessage = "Nominal maksimal 9.999.999.999.999,99.")]
    [Display(Name = "Nominal (Rp)")]
    public decimal? Nominal { get; set; }

    public bool IsUbah => Id.HasValue;
}
