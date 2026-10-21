using System.ComponentModel.DataAnnotations;

namespace ProyekAkhir.ViewModels;

// Isian form Customer, Supplier, dan Transporter (kolomnya sama).
// Transporter tidak punya alamat, jadi Alamat diabaikan di TransporterController.
public class MitraFormViewModel
{
    // Null = tambah, terisi = ubah
    public long? Id { get; set; }

    [Required(ErrorMessage = "Nama wajib diisi.")]
    [MaxLength(150, ErrorMessage = "Nama maksimal 150 karakter.")]
    [Display(Name = "Nama")]
    public string Nama { get; set; } = string.Empty;

    [MaxLength(20, ErrorMessage = "Telepon maksimal 20 karakter.")]
    [RegularExpression(@"^[0-9+\-\s()]*$", ErrorMessage = "Telepon hanya boleh berisi angka, spasi, +, -, dan tanda kurung.")]
    [Display(Name = "Telepon")]
    public string? Telepon { get; set; }

    [Display(Name = "Alamat")]
    public string? Alamat { get; set; }

    public bool IsUbah => Id.HasValue;

    // Kolom opsional: isian kosong atau spasi saja disimpan sebagai null
    public static string? Rapikan(string? teks) => string.IsNullOrWhiteSpace(teks) ? null : teks.Trim();
}
