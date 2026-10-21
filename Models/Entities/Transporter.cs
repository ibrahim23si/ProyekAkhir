using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyekAkhir.Models.Entities;

// Transporter atau pengangkut material (Lampiran B: transporters).
[Table("transporters")]
public class Transporter
{
    public long Id { get; set; }

    [MaxLength(150)]
    public string Nama { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? Telepon { get; set; }

    public bool IsActive { get; set; } = true;
}
