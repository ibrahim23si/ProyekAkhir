using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using ProyekAkhir.Models.Enums;

namespace ProyekAkhir.Models.Entities;

// Tiket Timbangan, dasar seluruh material keluar (Lampiran B: timbangan).
[Table("timbangan")]
public class Timbangan
{
    public long Id { get; set; }

    // Disimpan sudah di-trim dan huruf besar, unik (BR-13)
    [MaxLength(50)]
    public string NomorTiket { get; set; } = string.Empty;

    public DateOnly Tanggal { get; set; }

    [MaxLength(20)]
    public string Nopol { get; set; } = string.Empty;

    public long? TransporterId { get; set; }

    public Transporter? Transporter { get; set; }

    // Wajib jika JenisKeluar = Jual (BR-11)
    public long? CustomerId { get; set; }

    public Customer? Customer { get; set; }

    public long MaterialId { get; set; }

    public Material? Material { get; set; }

    [Precision(12, 2)]
    public decimal Gross { get; set; }

    [Precision(12, 2)]
    public decimal Tara { get; set; }

    // Gross - Tara, dihitung server (BR-12)
    [Precision(12, 2)]
    public decimal Netto { get; set; }

    public JenisKeluar JenisKeluar { get; set; }

    public string? Keterangan { get; set; }

    // Terisi jika tiket jual sudah diproses Kasir (BR-14, BR-16)
    public JualMaterial? JualMaterial { get; set; }

    public long CreatedBy { get; set; }

    [ForeignKey(nameof(CreatedBy))]
    public User? Pembuat { get; set; }

    public long? UpdatedBy { get; set; }

    [ForeignKey(nameof(UpdatedBy))]
    public User? Pengubah { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
