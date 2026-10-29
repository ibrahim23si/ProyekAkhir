using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyekAkhir.Models.Entities;

// Bahan pembentukan Base: material olahan atau Tanah (Lampiran B: pembentukan_base_detail).
// Kombinasi PembentukanBaseId + MaterialId unik.
[Table("pembentukan_base_detail")]
public class PembentukanBaseDetail
{
    public long Id { get; set; }

    public long PembentukanBaseId { get; set; }

    public PembentukanBase? PembentukanBase { get; set; }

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
