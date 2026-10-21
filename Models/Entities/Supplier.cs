using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyekAkhir.Models.Entities;

// Supplier Raw (Lampiran B: suppliers).
[Table("suppliers")]
public class Supplier
{
    public long Id { get; set; }

    [MaxLength(150)]
    public string Nama { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? Telepon { get; set; }

    public string? Alamat { get; set; }

    public bool IsActive { get; set; } = true;
}
