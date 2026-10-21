using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using ProyekAkhir.Data;
using ProyekAkhir.Models.Enums;

namespace ProyekAkhir.Helpers;

// Dipanggil pada setiap request yang membawa cookie login.
// Akun yang dinonaktifkan atau diubah rolenya oleh Super Admin langsung keluar,
// tanpa menunggu cookie kedaluwarsa (8 jam).
public static class ValidasiSesi
{
    public static async Task PeriksaAsync(CookieValidatePrincipalContext context)
    {
        var principal = context.Principal;
        var roleDiCookie = principal?.FindFirstValue(ClaimTypes.Role);

        if (long.TryParse(principal?.FindFirstValue(ClaimTypes.NameIdentifier), out var id))
        {
            var db = context.HttpContext.RequestServices.GetRequiredService<ApplicationDbContext>();
            var user = await db.Users
                .AsNoTracking()
                .Where(u => u.Id == id)
                .Select(u => new { u.IsActive, u.Role })
                .SingleOrDefaultAsync();

            if (user is not null && user.IsActive && EnumSnakeCaseConverter<Role>.KeTeks(user.Role) == roleDiCookie)
            {
                return;
            }
        }

        context.RejectPrincipal();
        await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    }
}
