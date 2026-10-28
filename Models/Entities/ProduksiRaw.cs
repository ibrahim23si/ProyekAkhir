using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using ProyekAkhir.Models.Enums;

namespace ProyekAkhir.Models.Entities;

// Raw dari tambang perusahaan atau supplier, menambah Main Stok Raw (Lampiran B: produksi_raw).
[Table("produksi_raw")]
public class ProduksiRaw
{
    public long Id { get; set; }

    public DateOnly Tanggal { get; set; }

    public SumberRaw Sumber { get; set; }

    // Wajib jika Sumber = Supplier (BR-02)
    public long? SupplierId { get; set; }

    public Supplier? Supplier { get; set; }

    // Nopol truk pengangkut, wajib untuk tambang maupun supplier (keputusan Baim 2026-10-25)
    [MaxLength(20)]
    public string Nopol { get; set; } = string.Empty;

    // Berat truk bermuatan dan kosong (Tugas 12.6, keputusan Baim 2026-10-27)
    [Precision(12, 2)]
    public decimal Gross { get; set; }

    [Precision(12, 2)]
    public decimal Tara { get; set; }

    // Netto = gross − tara, dihitung server; inilah yang masuk Main Stok Raw
    [Precision(12, 2)]
    public decimal Tonase { get; set; }

    // Wajib jika Sumber = Tambang (BR-03)
    public TimeOnly? JamMulai { get; set; }

    public TimeOnly? JamSelesai { get; set; }

    // Dihitung server, null untuk Raw dari supplier
    [Precision(5, 2)]
    public decimal? TotalJam { get; set; }

    [Precision(10, 2)]
    public decimal? ProduktivitasPerJam { get; set; }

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
