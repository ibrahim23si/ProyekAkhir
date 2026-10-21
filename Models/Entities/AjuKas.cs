using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using ProyekAkhir.Models.Enums;

namespace ProyekAkhir.Models.Entities;

// Pengajuan kas, approval, dan pengembalian sisa dana (Lampiran B: aju_kas).
[Table("aju_kas")]
public class AjuKas
{
    public long Id { get; set; }

    // Format AK-yyyyMMdd-NNNN (BR-23)
    [MaxLength(30)]
    public string NomorPengajuan { get; set; } = string.Empty;

    public DateOnly Tanggal { get; set; }

    public string Keterangan { get; set; } = string.Empty;

    [Precision(15, 2)]
    public decimal Nominal { get; set; }

    public StatusApproval Status { get; set; } = StatusApproval.Pending;

    public string? CatatanReject { get; set; }

    // Refund hanya untuk status approved, 0 < NominalRefund <= Nominal (BR-25)
    public DateOnly? TanggalRefund { get; set; }

    [Precision(15, 2)]
    public decimal? NominalRefund { get; set; }

    // Dibuat saat approval, jenis kredit (BR-24)
    public LapKas? LapKas { get; set; }

    public long CreatedBy { get; set; }

    [ForeignKey(nameof(CreatedBy))]
    public User? Pembuat { get; set; }

    public long? ApprovedBy { get; set; }

    [ForeignKey(nameof(ApprovedBy))]
    public User? Penyetuju { get; set; }

    // Waktu disetujui atau ditolak
    public DateTime? ApprovedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
