using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyekAkhir.Models.Entities;

// Material olahan hasil Terima Raw (Lampiran B: terima_raw_detail).
// Kombinasi TerimaRawId + MaterialId unik.
[Table("terima_raw_detail")]
public class TerimaRawDetail
{
    public long Id { get; set; }

    public long TerimaRawId { get; set; }

    public TerimaRaw? TerimaRaw { get; set; }

    public long MaterialId { get; set; }

    public Material? Material { get; set; }

    // Berat timbang (Tugas 12.7); Tonase = netto = Gross − Tara
    [Precision(12, 2)]
    public decimal Gross { get; set; }

    [Precision(12, 2)]
    public decimal Tara { get; set; }

    [Precision(12, 2)]
    public decimal Tonase { get; set; }
}
