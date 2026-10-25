using System.ComponentModel.DataAnnotations;

namespace ProyekAkhir.ViewModels;

// Isian form Pembentukan Base. Aturan BR-08 s.d. BR-10 diperiksa PembentukanBaseValidator di server.
// Baris bahan memakai BarisDetailViewModel (lihat TerimaRawFormViewModel.cs).
public class PembentukanBaseFormViewModel
{
    // Null = tambah, terisi = ubah
    public long? Id { get; set; }

    [Required(ErrorMessage = "Tanggal wajib diisi.")]
    [Display(Name = "Tanggal")]
    public DateOnly? Tanggal { get; set; }

    [Required(ErrorMessage = "Produk akhir wajib dipilih.")]
    [Display(Name = "Produk akhir")]
    public long? MaterialBaseId { get; set; }

    [Required(ErrorMessage = "Jumlah produk akhir wajib diisi.")]
    [Range(typeof(decimal), "-9999999999.99", "9999999999.99",
        ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true,
        ErrorMessage = "Jumlah produk akhir maksimal 9.999.999.999,99.")]
    [Display(Name = "Jumlah produk akhir (ton)")]
    public decimal? TonaseHasil { get; set; }

    [Display(Name = "Keterangan")]
    public string? Keterangan { get; set; }

    public List<BarisDetailViewModel> Detail { get; set; } = new();

    public bool IsUbah => Id.HasValue;
}
