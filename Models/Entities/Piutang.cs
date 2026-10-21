using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using ProyekAkhir.Models.Enums;

namespace ProyekAkhir.Models.Entities;

// Piutang dari Jual Material bermetode tempo (Lampiran B: piutang).
// Hanya dibuat otomatis saat approval (BR-20, BR-22).
[Table("piutang")]
public class Piutang
{
    public long Id { get; set; }

    public long JualMaterialId { get; set; }

    public JualMaterial? JualMaterial { get; set; }

    [Precision(15, 2)]
    public decimal Nominal { get; set; }

    public DateOnly TanggalJatuhTempo { get; set; }

    public StatusPiutang Status { get; set; } = StatusPiutang.BelumLunas;

    public DateOnly? TanggalLunas { get; set; }

    public long? UpdatedBy { get; set; }

    [ForeignKey(nameof(UpdatedBy))]
    public User? Pengubah { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
