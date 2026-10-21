using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyekAkhir.Models.Entities;

// Target produksi per periode, ditetapkan Super Admin (Lampiran B: targets).
[Table("targets")]
public class Target
{
    public long Id { get; set; }

    [Precision(12, 2)]
    public decimal TonaseTarget { get; set; }

    public DateOnly TanggalMulai { get; set; }

    public DateOnly TanggalSelesai { get; set; }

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
