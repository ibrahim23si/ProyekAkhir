using System.ComponentModel.DataAnnotations;

namespace ProyekAkhir.ViewModels;

// Satu baris pada form dengan baris dinamis (hasil olahan Terima Raw, bahan Pembentukan Base).
// Baris yang kedua isiannya kosong diabaikan.
public class BarisDetailViewModel
{
    public long? MaterialId { get; set; }

    public decimal? Tonase { get; set; }

    public bool Kosong => MaterialId is null && Tonase is null;
}

// Isian form Terima Raw. Aturan BR-06/BR-07 diperiksa TerimaRawValidator di server.
public class TerimaRawFormViewModel
{
    // Null = tambah, terisi = ubah
    public long? Id { get; set; }

    [Required(ErrorMessage = "Tanggal wajib diisi.")]
    [Display(Name = "Tanggal")]
    public DateOnly? Tanggal { get; set; }

    [Required(ErrorMessage = "Jumlah Raw yang diproses wajib diisi.")]
    [Range(typeof(decimal), "-9999999999.99", "9999999999.99",
        ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true,
        ErrorMessage = "Jumlah Raw maksimal 9.999.999.999,99.")]
    [Display(Name = "Jumlah Raw yang diproses (ton)")]
    public decimal? TonaseRaw { get; set; }

    [Display(Name = "Keterangan")]
    public string? Keterangan { get; set; }

    public List<BarisDetailViewModel> Detail { get; set; } = new();

    public bool IsUbah => Id.HasValue;
}
