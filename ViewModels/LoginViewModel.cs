using System.ComponentModel.DataAnnotations;

namespace ProyekAkhir.ViewModels;

// Isian form login (T003: wajib diisi, T004: format email)
public class LoginViewModel
{
    [Required(ErrorMessage = "Email wajib diisi.")]
    [EmailAddress(ErrorMessage = "Format email tidak valid.")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password wajib diisi.")]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string Password { get; set; } = string.Empty;

    // Halaman yang tadinya ingin dibuka sebelum diarahkan ke login
    public string? ReturnUrl { get; set; }
}
