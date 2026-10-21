using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyekAkhir.Models.Entities;

// Pencampuran material olahan dengan Tanah menjadi Base A atau Base B (Lampiran B: pembentukan_base).
[Table("pembentukan_base")]
public class PembentukanBase
{
    public long Id { get; set; }

    public DateOnly Tanggal { get; set; }

    // Harus material berkategori base (BR-08)
    public long MaterialBaseId { get; set; }

    [ForeignKey(nameof(MaterialBaseId))]
    public Material? MaterialBase { get; set; }

    // Harus sama dengan jumlah tonase Detail (BR-10)
    [Precision(12, 2)]
    public decimal TonaseHasil { get; set; }

    public string? Keterangan { get; set; }

    public List<PembentukanBaseDetail> Detail { get; set; } = new();

    public long CreatedBy { get; set; }

    [ForeignKey(nameof(CreatedBy))]
    public User? Pembuat { get; set; }

    public long? UpdatedBy { get; set; }

    [ForeignKey(nameof(UpdatedBy))]
    public User? Pengubah { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
