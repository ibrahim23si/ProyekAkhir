using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ProyekAkhir.Models.Enums;

namespace ProyekAkhir.Models.Entities;

// Catatan aktivitas pengguna, hanya ditambah dan dibaca Super Admin (Iterasi 5, BR-38, BR-39).
[Table("activity_logs")]
public class ActivityLog
{
    public long Id { get; set; }

    public long UserId { get; set; }

    public User? User { get; set; }

    // Role saat aktivitas dilakukan, disimpan sebagai teks agar tetap benar walaupun role diubah kemudian
    [MaxLength(20)]
    public string Role { get; set; } = string.Empty;

    public AksiLog Aksi { get; set; }

    // Nama tabel yang diubah, mis. produksi_raw
    [MaxLength(50)]
    public string Modul { get; set; } = string.Empty;

    public long DataId { get; set; }

    // Objek JSON berisi kolom dan nilainya; null untuk tambah (sebelum) dan hapus (sesudah)
    [Column(TypeName = "jsonb")]
    public string? NilaiSebelum { get; set; }

    [Column(TypeName = "jsonb")]
    public string? NilaiSesudah { get; set; }

    public DateTime CreatedAt { get; set; }
}
