using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyekAkhir.Data;
using ProyekAkhir.Models.Entities;
using ProyekAkhir.Models.Enums;
using ProyekAkhir.ViewModels;

namespace ProyekAkhir.Controllers;

// Login, logout, dan halaman akses ditolak. Bisa dibuka tanpa login.
[AllowAnonymous]
public class AkunController : Controller
{
    private readonly ApplicationDbContext _db;

    public AkunController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return KeHalamanAwal();
        }

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Email disimpan dalam huruf kecil (lihat SeedData)
        var email = model.Email.Trim().ToLowerInvariant();
        var user = await _db.Users.SingleOrDefaultAsync(u => u.Email == email);

        var hasher = new PasswordHasher<User>();
        var hasil = user is null
            ? PasswordVerificationResult.Failed
            : hasher.VerifyHashedPassword(user, user.PasswordHash, model.Password);

        // Pesan sama untuk email tidak terdaftar dan password salah (Lampiran A, T002)
        if (user is null || hasil == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError(string.Empty, "Email atau password tidak sesuai.");
            return View(model);
        }

        if (!user.IsActive)
        {
            ModelState.AddModelError(string.Empty, "Akun Anda tidak aktif. Hubungi Super Admin.");
            return View(model);
        }

        // Hash lama diperbarui ke format terbaru bila diminta PasswordHasher
        if (hasil == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = hasher.HashPassword(user, model.Password);
            await _db.SaveChangesAsync();
        }

        var claims = new List<Claim>
        {
            // NameIdentifier dibaca ApplicationDbContext untuk created_by / updated_by
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Name),
            new(ClaimTypes.Email, user.Email),
            // Nilai sama dengan konstanta Roles, mis. "super_admin"
            new(ClaimTypes.Role, EnumSnakeCaseConverter<Role>.KeTeks(user.Role)),
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

        // Url.IsLocalUrl mencegah diarahkan ke situs lain lewat ReturnUrl
        if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
        {
            return LocalRedirect(model.ReturnUrl);
        }

        return KeHalamanAwal();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult AksesDitolak()
    {
        return View();
    }

    // Halaman awal setelah login untuk semua role (T001, T005–T007)
    private IActionResult KeHalamanAwal()
    {
        return RedirectToAction("Index", "Dashboard");
    }
}
