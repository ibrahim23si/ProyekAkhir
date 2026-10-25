using System.ComponentModel.DataAnnotations;
using ProyekAkhir.Models.Enums;

namespace ProyekAkhir.ViewModels;

// Isian transaksi kas manual (BR-26). Nominal 0 / negatif ditolak di KasService.Validasi.
public class KasFormViewModel
{
    // Null = tambah, terisi = ubah
    public long? Id { get; set; }

    [Required(ErrorMessage = "Tanggal wajib diisi.")]
    [Display(Name = "Tanggal")]
    public DateOnly? Tanggal { get; set; }

    [Required(ErrorMessage = "Jenis wajib dipilih.")]
    [Display(Name = "Jenis")]
    public JenisKas? Jenis { get; set; }

    [Required(ErrorMessage = "Nominal wajib diisi.")]
    [Range(typeof(decimal), "-9999999999999.99", "9999999999999.99",
        ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true,
        ErrorMessage = "Nominal maksimal 9.999.999.999.999,99.")]
    [Display(Name = "Nominal (Rp)")]
    public decimal? Nominal { get; set; }

    [Required(ErrorMessage = "Keterangan wajib diisi.")]
    [Display(Name = "Keterangan")]
    public string? Keterangan { get; set; }

    public bool IsUbah => Id.HasValue;
}
