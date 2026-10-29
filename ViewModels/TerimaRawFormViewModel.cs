using System.ComponentModel.DataAnnotations;

namespace ProyekAkhir.ViewModels;

// Satu baris pada form dengan baris dinamis (hasil olahan Terima Raw, bahan Pembentukan Base).
// Baris yang seluruh isiannya kosong diabaikan. Netto (gross − tara) dihitung di server (Tugas 12.7).
public class BarisDetailViewModel
{
    public long? MaterialId { get; set; }

    public decimal? Gross { get; set; }

    public decimal? Tara { get; set; }

    public bool Kosong => MaterialId is null && Gross is null && Tara is null;
}

// Isian form Terima Raw. Aturan BR-06/BR-07 diperiksa TerimaRawValidator di server.
public class TerimaRawFormViewModel
{
    // Null = tambah, terisi = ubah
    public long? Id { get; set; }

    [Required(ErrorMessage = "Tanggal wajib diisi.")]
    [Display(Name = "Tanggal")]
    public DateOnly? Tanggal { get; set; }

    // Tidak diisi dari form: dihitung server dari total netto hasil olahan (Tugas 12.7)
    [Display(Name = "Jumlah Raw yang diproses (ton)")]
    public decimal? TonaseRaw { get; set; }

    [Display(Name = "Keterangan")]
    public string? Keterangan { get; set; }

    public List<BarisDetailViewModel> Detail { get; set; } = new();

    public bool IsUbah => Id.HasValue;
}
