using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyekAkhir.Data;
using ProyekAkhir.Helpers;
using ProyekAkhir.Models.Entities;
using ProyekAkhir.ViewModels;

namespace ProyekAkhir.Controllers;

// Kelola Pengguna (Lampiran A), khusus Super Admin
[Authorize(Roles = Roles.SuperAdmin)]
public class PenggunaController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly PasswordHasher<User> _hasher = new();

    public PenggunaController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var daftar = await _db.Users
            .OrderByDescending(u => u.IsActive)
            .ThenBy(u => u.Name)
            .ToListAsync();

        ViewBag.IdSaya = IdSaya();
        return View(daftar);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View("Form", new PenggunaFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PenggunaFormViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Password))
        {
            ModelState.AddModelError(nameof(model.Password), "Password wajib diisi.");
        }

        var email = NormalisasiEmail(model.Email);
        if (await EmailSudahDipakai(email, null))
        {
            ModelState.AddModelError(nameof(model.Email), "Email sudah digunakan.");
        }

        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        var user = new User
        {
            Name = model.Name.Trim(),
            Email = email,
            Role = model.Role!.Value,
            IsActive = true,
        };
        user.PasswordHash = _hasher.HashPassword(user, model.Password!);

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        TempData["Sukses"] = $"Pengguna {user.Name} berhasil ditambahkan.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(long id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        return View("Form", new PenggunaFormViewModel
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Role = user.Role,
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(long id, PenggunaFormViewModel model)
    {
        var user = await _db.Users.FindAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        model.Id = id;
        var email = NormalisasiEmail(model.Email);
        if (await EmailSudahDipakai(email, id))
        {
            ModelState.AddModelError(nameof(model.Email), "Email sudah digunakan.");
        }

        // Mencegah Super Admin kehilangan aksesnya sendiri
        if (id == IdSaya() && model.Role != user.Role)
        {
            ModelState.AddModelError(nameof(model.Role), "Anda tidak dapat mengubah role akun Anda sendiri.");
        }

        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        user.Name = model.Name.Trim();
        user.Email = email;
        user.Role = model.Role!.Value;
        if (!string.IsNullOrWhiteSpace(model.Password))
        {
            user.PasswordHash = _hasher.HashPassword(user, model.Password);
        }

        await _db.SaveChangesAsync();

        TempData["Sukses"] = $"Data pengguna {user.Name} berhasil diubah.";
        return RedirectToAction(nameof(Index));
    }

    // Nonaktifkan atau aktifkan kembali. Akun nonaktif tidak dapat login.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UbahStatus(long id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        if (id == IdSaya())
        {
            TempData["Error"] = "Anda tidak dapat menonaktifkan akun Anda sendiri.";
            return RedirectToAction(nameof(Index));
        }

        user.IsActive = !user.IsActive;
        await _db.SaveChangesAsync();

        TempData["Sukses"] = user.IsActive
            ? $"Akun {user.Name} diaktifkan kembali."
            : $"Akun {user.Name} dinonaktifkan dan tidak dapat login.";
        return RedirectToAction(nameof(Index));
    }

    // Isian kosong dari form dikirim sebagai null oleh model binding
    private static string NormalisasiEmail(string? email) => (email ?? string.Empty).Trim().ToLowerInvariant();

    private async Task<bool> EmailSudahDipakai(string email, long? kecualiId) =>
        email.Length > 0 && await _db.Users.AnyAsync(u => u.Email == email && u.Id != kecualiId);

    private long? IdSaya() =>
        long.TryParse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value, out var id) ? id : null;
}
