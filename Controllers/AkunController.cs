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
using ProyekAkhir.Services;
using ProyekAkhir.ViewModels;

namespace ProyekAkhir.Controllers;

// Login, logout, dan halaman akses ditolak. Bisa dibuka tanpa login.
[AllowAnonymous]
public class AkunController : Controller
{
    // Kunci session tempat jawaban CAPTCHA disimpan (BR-37)
    private const string SesiCaptcha = "KodeCaptcha";

    private readonly ApplicationDbContext _db;
    private readonly PembuatKodeCaptcha _pembuatKode;

    public AkunController(ApplicationDbContext db, PembuatKodeCaptcha pembuatKode)
    {
        _db = db;
        _pembuatKode = pembuatKode;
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
        // CAPTCHA diperiksa sebelum password dan langsung dihapus dari session, jadi satu kode hanya
        // berlaku sekali. CAPTCHA salah tidak dihitung sebagai login gagal (BR-37).
        var kodeCaptcha = HttpContext.Session.GetString(SesiCaptcha);
        HttpContext.Session.Remove(SesiCaptcha);
        if (!string.IsNullOrWhiteSpace(model.KodeCaptcha))
        {
            if (kodeCaptcha is null)
            {
                ModelState.AddModelError(nameof(model.KodeCaptcha), "Kode CAPTCHA kedaluwarsa. Ketik kode yang baru.");
            }
            else if (!Captcha.Cocok(model.KodeCaptcha, kodeCaptcha))
            {
                ModelState.AddModelError(nameof(model.KodeCaptcha), "Kode CAPTCHA tidak sesuai. Ketik kode yang baru.");
            }
        }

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

        var sekarang = DateTime.UtcNow;

        // Pesan sama untuk email tidak terdaftar dan password salah, termasuk saat akun terkunci (T002, BR-36)
        if (user is null || hasil == PasswordVerificationResult.Failed)
        {
            if (user is not null)
            {
                await CatatGagalAsync(user.Id, new StatusKunci(user.FailedLoginCount, user.LockoutEnd), sekarang);
            }

            ModelState.AddModelError(string.Empty, "Email atau password tidak sesuai.");
            return View(model);
        }

        // Password benar tetapi akun masih terkunci (BR-35)
        if (KunciLogin.Terkunci(user.LockoutEnd, sekarang))
        {
            ModelState.AddModelError(string.Empty, KunciLogin.PesanTerkunci(user.LockoutEnd!.Value));
            return View(model);
        }

        if (!user.IsActive)
        {
            ModelState.AddModelError(string.Empty, "Akun Anda tidak aktif. Hubungi Super Admin.");
            return View(model);
        }

        // Login berhasil: hitungan gagal direset (BR-35)
        if (user.FailedLoginCount != 0 || user.LockoutEnd is not null)
        {
            await _db.Users
                .Where(u => u.Id == user.Id)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(u => u.FailedLoginCount, 0)
                    .SetProperty(u => u.LockoutEnd, (DateTime?)null));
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

    // Gambar CAPTCHA baru; setiap kali diminta, kode lama di session diganti (BR-37)
    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult GambarCaptcha()
    {
        var kode = _pembuatKode.Buat();
        HttpContext.Session.SetString(SesiCaptcha, kode);
        return Content(Captcha.GambarSvg(kode, Random.Shared), "image/svg+xml");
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

    // Menambah hitungan gagal dengan update bersyarat: hanya berhasil bila status di database masih
    // sama dengan yang dibaca. Bila dua percobaan datang bersamaan, yang kalah membaca ulang lalu mencoba lagi,
    // sehingga tidak ada percobaan yang lolos dari hitungan.
    private async Task CatatGagalAsync(long idUser, StatusKunci status, DateTime sekarang)
    {
        for (var coba = 0; coba < 5; coba++)
        {
            var baru = KunciLogin.SetelahGagal(status, sekarang);
            if (baru == status)
            {
                return;
            }

            var berubah = await _db.Users
                .Where(u => u.Id == idUser && u.FailedLoginCount == status.Hitungan && u.LockoutEnd == status.KunciSampai)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(u => u.FailedLoginCount, baru.Hitungan)
                    .SetProperty(u => u.LockoutEnd, baru.KunciSampai));
            if (berubah > 0)
            {
                return;
            }

            status = await _db.Users
                .AsNoTracking()
                .Where(u => u.Id == idUser)
                .Select(u => new StatusKunci(u.FailedLoginCount, u.LockoutEnd))
                .SingleAsync();
        }
    }

    // Halaman awal setelah login untuk semua role (T001, T005–T007)
    private IActionResult KeHalamanAwal()
    {
        return RedirectToAction("Index", "Dashboard");
    }
}
