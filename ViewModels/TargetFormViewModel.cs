using System.ComponentModel.DataAnnotations;

namespace ProyekAkhir.ViewModels;

// Isian form tambah dan ubah target produksi
public class TargetFormViewModel
{
    // Null = tambah, terisi = ubah
    public long? Id { get; set; }

    // NUMERIC(12,2): maksimal 9.999.999.999,99
    [Required(ErrorMessage = "Tonase target wajib diisi.")]
    [Range(typeof(decimal), "0.01", "9999999999.99",
        ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true,
        ErrorMessage = "Tonase target harus lebih dari 0 dan maksimal 9.999.999.999,99.")]
    [Display(Name = "Tonase target (ton)")]
    public decimal? TonaseTarget { get; set; }

    [Required(ErrorMessage = "Tanggal mulai wajib diisi.")]
    [Display(Name = "Tanggal mulai")]
    public DateOnly? TanggalMulai { get; set; }

    [Required(ErrorMessage = "Tanggal selesai wajib diisi.")]
    [Display(Name = "Tanggal selesai")]
    public DateOnly? TanggalSelesai { get; set; }

    [Display(Name = "Keterangan")]
    public string? Keterangan { get; set; }

    public bool IsUbah => Id.HasValue;
}
