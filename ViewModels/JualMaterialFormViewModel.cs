using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using ProyekAkhir.Models.Entities;
using ProyekAkhir.Models.Enums;

namespace ProyekAkhir.ViewModels;

// Isian form Jual Material. Data fisik (tanggal, nopol, customer, material, netto) diambil dari tiket,
// tidak ikut diisi (BR-16, T045). Aturan BR-17 ada di JualMaterialValidator.
public class JualMaterialFormViewModel
{
    // Null = tambah, terisi = ubah
    public long? Id { get; set; }

    public long TimbanganId { get; set; }

    // Harga 0 / negatif ditolak di validator agar pesannya jelas
    [Required(ErrorMessage = "Harga satuan wajib diisi.")]
    [Range(typeof(decimal), "-9999999999999.99", "9999999999999.99",
        ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true,
        ErrorMessage = "Harga satuan maksimal 9.999.999.999.999,99.")]
    [Display(Name = "Harga satuan (Rp/ton)")]
    public decimal? HargaSatuan { get; set; }

    [Required(ErrorMessage = "Metode bayar wajib dipilih.")]
    [Display(Name = "Metode bayar")]
    public MetodeBayar? MetodeBayar { get; set; }

    [Display(Name = "Tanggal jatuh tempo")]
    public DateOnly? TanggalJatuhTempo { get; set; }

    // Diisi controller untuk tampilan, tidak dibaca dari form
    [BindNever]
    public Timbangan? Tiket { get; set; }

    public bool IsUbah => Id.HasValue;
}
