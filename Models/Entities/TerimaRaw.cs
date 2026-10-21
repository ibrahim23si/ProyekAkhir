using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyekAkhir.Models.Entities;

// Raw dari Main Stok yang diolah Stone Crusher (Lampiran B: terima_raw).
// Bukan penerimaan dari supplier.
[Table("terima_raw")]
public class TerimaRaw
{
    public long Id { get; set; }

    public DateOnly Tanggal { get; set; }

    // Harus sama dengan jumlah tonase Detail (BR-07)
    [Precision(12, 2)]
    public decimal TonaseRaw { get; set; }

    public string? Keterangan { get; set; }

    public List<TerimaRawDetail> Detail { get; set; } = new();

    public long CreatedBy { get; set; }

    [ForeignKey(nameof(CreatedBy))]
    public User? Pembuat { get; set; }

    public long? UpdatedBy { get; set; }

    [ForeignKey(nameof(UpdatedBy))]
    public User? Pengubah { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
