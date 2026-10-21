using System.ComponentModel.DataAnnotations;

namespace ProyekAkhir.ViewModels;

// Isian form Produksi Tanah. Tonase negatif ditolak di ProduksiTanahService.Validasi (T066).
public class ProduksiTanahFormViewModel
{
    // Null = tambah, terisi = ubah
    public long? Id { get; set; }

    [Required(ErrorMessage = "Tanggal wajib diisi.")]
    [Display(Name = "Tanggal")]
    public DateOnly? Tanggal { get; set; }

    [Required(ErrorMessage = "Tonase wajib diisi.")]
    [Range(typeof(decimal), "-9999999999.99", "9999999999.99",
        ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true,
        ErrorMessage = "Tonase maksimal 9.999.999.999,99.")]
    [Display(Name = "Tonase (ton)")]
    public decimal? Tonase { get; set; }

    [Display(Name = "Keterangan")]
    public string? Keterangan { get; set; }

    public bool IsUbah => Id.HasValue;
}
