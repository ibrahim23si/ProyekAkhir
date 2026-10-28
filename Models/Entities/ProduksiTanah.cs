using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyekAkhir.Models.Entities;

// Tanah dari pembukaan area tambang, menambah Main Stok Tanah (Lampiran B: produksi_tanah).
[Table("produksi_tanah")]
public class ProduksiTanah
{
    public long Id { get; set; }

    public DateOnly Tanggal { get; set; }

    // Berat truk bermuatan dan kosong (Tugas 12.6, keputusan Baim 2026-10-27)
    [Precision(12, 2)]
    public decimal Gross { get; set; }

    [Precision(12, 2)]
    public decimal Tara { get; set; }

    // Netto = gross − tara, dihitung server; inilah yang masuk Main Stok Tanah
    [Precision(12, 2)]
    public decimal Tonase { get; set; }

    public string? Keterangan { get; set; }

    public long CreatedBy { get; set; }

    [ForeignKey(nameof(CreatedBy))]
    public User? Pembuat { get; set; }

    public long? UpdatedBy { get; set; }

    [ForeignKey(nameof(UpdatedBy))]
    public User? Pengubah { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
