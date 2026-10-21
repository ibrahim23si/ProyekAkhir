using ProyekAkhir.Data;
using ProyekAkhir.Models.Enums;

namespace ProyekAkhir.Helpers;

// Nama role persis seperti nilai kolom users.role di database.
// Dipakai di [Authorize(Roles = ...)] agar tidak salah ketik.
public static class Roles
{
    public const string SuperAdmin = "super_admin";
    public const string AdminOperasional = "admin_operasional";
    public const string Kasir = "kasir";

    // Nama role untuk ditampilkan di layar
    public static string NamaTampilan(string? role) => role switch
    {
        SuperAdmin => "Super Admin",
        AdminOperasional => "Admin Operasional",
        Kasir => "Kasir",
        _ => "-",
    };

    public static string NamaTampilan(Role role) => NamaTampilan(EnumSnakeCaseConverter<Role>.KeTeks(role));
}
