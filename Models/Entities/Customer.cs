using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyekAkhir.Models.Entities;

// Customer atau pihak penerima material (Lampiran B: customers).
[Table("customers")]
public class Customer
{
    public long Id { get; set; }

    [MaxLength(150)]
    public string Nama { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? Telepon { get; set; }

    public string? Alamat { get; set; }

    public bool IsActive { get; set; } = true;
}
