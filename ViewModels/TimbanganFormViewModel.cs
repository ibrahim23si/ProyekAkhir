using System.ComponentModel.DataAnnotations;
using ProyekAkhir.Models.Enums;

namespace ProyekAkhir.ViewModels;

// Isian form Timbangan. Aturan BR-11 s.d. BR-14 ada di TiketValidator dan TimbanganService.
public class TimbanganFormViewModel
{
    // Null = tambah, terisi = ubah
    public long? Id { get; set; }

    [Required(ErrorMessage = "Nomor tiket wajib diisi.")]
    [StringLength(50, ErrorMessage = "Nomor tiket maksimal 50 karakter.")]
    [Display(Name = "Nomor tiket")]
    public string? NomorTiket { get; set; }

    [Required(ErrorMessage = "Tanggal wajib diisi.")]
    [Display(Name = "Tanggal")]
    public DateOnly? Tanggal { get; set; }

    [Required(ErrorMessage = "Nopol wajib diisi.")]
    [StringLength(20, ErrorMessage = "Nopol maksimal 20 karakter.")]
    [Display(Name = "Nopol")]
    public string? Nopol { get; set; }

    [Display(Name = "Transporter")]
    public long? TransporterId { get; set; }

    // Wajib jika jenis = jual (BR-11), dicek di TiketValidator
    [Display(Name = "Customer")]
    public long? CustomerId { get; set; }

    [Required(ErrorMessage = "Material wajib dipilih.")]
    [Display(Name = "Material")]
    public long? MaterialId { get; set; }

    // Negatif ditolak di TiketValidator agar pesannya jelas (BR-12)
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

    [Required(ErrorMessage = "Jenis keluar wajib dipilih.")]
    [Display(Name = "Jenis keluar")]
    public JenisKeluar? JenisKeluar { get; set; }

    [Display(Name = "Keterangan")]
    public string? Keterangan { get; set; }

    // Diisi controller: tiket sudah diproses Kasir, material/gross/tara/jenis dikunci (BR-14)
    public bool Terkunci { get; set; }

    public bool IsUbah => Id.HasValue;
}
