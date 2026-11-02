using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ProyekAkhir.Models.Enums;

namespace ProyekAkhir.Models.Entities;

// Akun pengguna dan role (Lampiran B: users).
[Table("users")]
public class User
{
    public long Id { get; set; }

    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(255)]
    public string PasswordHash { get; set; } = string.Empty;

    public Role Role { get; set; }

    public bool IsActive { get; set; } = true;

    // Penguncian akun sementara (Iterasi 5, BR-35): jumlah login gagal berturut-turut
    public int FailedLoginCount { get; set; }

    // Batas waktu penguncian (UTC); null = tidak terkunci
    public DateTime? LockoutEnd { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
