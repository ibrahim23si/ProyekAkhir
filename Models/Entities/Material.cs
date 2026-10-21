using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ProyekAkhir.Models.Enums;

namespace ProyekAkhir.Models.Entities;

// Jenis material dan kelompok stoknya (Lampiran B: materials).
[Table("materials")]
public class Material
{
    public long Id { get; set; }

    [MaxLength(20)]
    public string Kode { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Nama { get; set; } = string.Empty;

    public KelompokMaterial Kelompok { get; set; }

    public KategoriMaterial Kategori { get; set; }

    public bool IsActive { get; set; } = true;
}
