using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using ProyekAkhir.Models.Enums;

namespace ProyekAkhir.Models.Entities;

// Transaksi kas; saldo = jumlah debit - jumlah kredit (Lampiran B: lap_kas).
[Table("lap_kas")]
public class LapKas
{
    public long Id { get; set; }

    public DateOnly Tanggal { get; set; }

    public JenisKas Jenis { get; set; }

    [Precision(15, 2)]
    public decimal Nominal { get; set; }

    public string Keterangan { get; set; } = string.Empty;

    // Kedua FK kosong = transaksi manual yang boleh diubah Kasir (BR-26)
    public long? JualMaterialId { get; set; }

    public JualMaterial? JualMaterial { get; set; }

    public long? AjuKasId { get; set; }

    public AjuKas? AjuKas { get; set; }

    public long CreatedBy { get; set; }

    [ForeignKey(nameof(CreatedBy))]
    public User? Pembuat { get; set; }

    public DateTime CreatedAt { get; set; }
}
