using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using ProyekAkhir.Models.Enums;

namespace ProyekAkhir.Models.Entities;

// Data keuangan atas tiket Timbangan berjenis jual (Lampiran B: jual_material).
[Table("jual_material")]
public class JualMaterial
{
    public long Id { get; set; }

    // Format JM-yyyyMMdd-NNNN (BR-18)
    [MaxLength(30)]
    public string NomorTransaksi { get; set; } = string.Empty;

    // Satu tiket hanya bisa diproses sekali (UQ)
    public long TimbanganId { get; set; }

    public Timbangan? Timbangan { get; set; }

    [Precision(15, 2)]
    public decimal HargaSatuan { get; set; }

    // Netto x HargaSatuan, dihitung server (BR-17)
    [Precision(15, 2)]
    public decimal TotalHarga { get; set; }

    public MetodeBayar MetodeBayar { get; set; }

    // Wajib jika MetodeBayar = Tempo (BR-17)
    public DateOnly? TanggalJatuhTempo { get; set; }

    public StatusApproval Status { get; set; } = StatusApproval.Pending;

    public string? CatatanReject { get; set; }

    // Dibuat saat approval: Piutang untuk tempo, LapKas untuk lainnya (BR-20)
    public Piutang? Piutang { get; set; }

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
