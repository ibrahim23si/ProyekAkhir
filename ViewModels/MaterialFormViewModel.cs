using System.ComponentModel.DataAnnotations;
using ProyekAkhir.Models.Enums;

namespace ProyekAkhir.ViewModels;

// Isian form tambah dan ubah material.
// Saat ubah, hanya Nama yang disimpan; Kode dan Kategori hanya ditampilkan.
public class MaterialFormViewModel
{
    // Null = tambah, terisi = ubah
    public long? Id { get; set; }

    [Required(ErrorMessage = "Kode wajib diisi.")]
    [MaxLength(20, ErrorMessage = "Kode maksimal 20 karakter.")]
    [Display(Name = "Kode")]
    public string Kode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Nama wajib diisi.")]
    [MaxLength(100, ErrorMessage = "Nama maksimal 100 karakter.")]
    [Display(Name = "Nama")]
    public string Nama { get; set; } = string.Empty;

    // Material baru hanya olahan atau base (Raw dan Tanah dikunci)
    [Required(ErrorMessage = "Kategori wajib dipilih.")]
    [Display(Name = "Kategori")]
    public KategoriMaterial? Kategori { get; set; }

    public bool IsUbah => Id.HasValue;
}
