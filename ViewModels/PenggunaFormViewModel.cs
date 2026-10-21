using System.ComponentModel.DataAnnotations;
using ProyekAkhir.Models.Enums;

namespace ProyekAkhir.ViewModels;

// Isian form tambah dan ubah pengguna
public class PenggunaFormViewModel
{
    // Null = tambah, terisi = ubah
    public long? Id { get; set; }

    [Required(ErrorMessage = "Nama wajib diisi.")]
    [MaxLength(100, ErrorMessage = "Nama maksimal 100 karakter.")]
    [Display(Name = "Nama")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email wajib diisi.")]
    [EmailAddress(ErrorMessage = "Format email tidak valid.")]
    [MaxLength(150, ErrorMessage = "Email maksimal 150 karakter.")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    // Wajib saat tambah (diperiksa di controller). Saat ubah, kosong = password tidak diganti.
    [MinLength(8, ErrorMessage = "Password minimal 8 karakter.")]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string? Password { get; set; }

    [Required(ErrorMessage = "Role wajib dipilih.")]
    [Display(Name = "Role")]
    public Role? Role { get; set; }

    public bool IsUbah => Id.HasValue;
}
