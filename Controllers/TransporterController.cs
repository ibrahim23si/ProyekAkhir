using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyekAkhir.Data;
using ProyekAkhir.Helpers;
using ProyekAkhir.Models.Entities;
using ProyekAkhir.ViewModels;

namespace ProyekAkhir.Controllers;

// Data master Transporter, pengangkut material keluar (Timbangan).
// Tidak ada alamat (Lampiran B). Tidak ada hapus: transporter dinonaktifkan saja.
// Hanya Super Admin (draf 23: F-02, Tabel 3.12)
[Authorize(Roles = Roles.SuperAdmin)]
public class TransporterController : Controller
{
    private readonly ApplicationDbContext _db;

    public TransporterController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? cari)
    {
        var query = _db.Transporters.AsQueryable();

        if (!string.IsNullOrWhiteSpace(cari))
        {
            var kata = cari.Trim().ToLower();
            query = query.Where(c => c.Nama.ToLower().Contains(kata) || (c.Telepon != null && c.Telepon.Contains(kata)));
        }

        var daftar = await query
            .OrderByDescending(c => c.IsActive)
            .ThenBy(c => c.Nama)
            .ToListAsync();

        ViewBag.Cari = cari;
        return View(daftar);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View("Form", new MitraFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MitraFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        var transporter = new Transporter
        {
            Nama = model.Nama.Trim(),
            Telepon = MitraFormViewModel.Rapikan(model.Telepon),
            IsActive = true,
        };

        _db.Transporters.Add(transporter);
        await _db.SaveChangesAsync();

        TempData["Sukses"] = $"Transporter {transporter.Nama} berhasil ditambahkan.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(long id)
    {
        var transporter = await _db.Transporters.FindAsync(id);
        if (transporter is null)
        {
            return NotFound();
        }

        return View("Form", new MitraFormViewModel
        {
            Id = transporter.Id,
            Nama = transporter.Nama,
            Telepon = transporter.Telepon,
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(long id, MitraFormViewModel model)
    {
        var transporter = await _db.Transporters.FindAsync(id);
        if (transporter is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            model.Id = id;
            return View("Form", model);
        }

        transporter.Nama = model.Nama.Trim();
        transporter.Telepon = MitraFormViewModel.Rapikan(model.Telepon);
        await _db.SaveChangesAsync();

        TempData["Sukses"] = $"Transporter {transporter.Nama} berhasil diubah.";
        return RedirectToAction(nameof(Index));
    }

    // Nonaktifkan atau aktifkan kembali. Transporter nonaktif tidak muncul di pilihan transaksi baru.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UbahStatus(long id)
    {
        var transporter = await _db.Transporters.FindAsync(id);
        if (transporter is null)
        {
            return NotFound();
        }

        transporter.IsActive = !transporter.IsActive;
        await _db.SaveChangesAsync();

        TempData["Sukses"] = transporter.IsActive
            ? $"Transporter {transporter.Nama} diaktifkan kembali."
            : $"Transporter {transporter.Nama} dinonaktifkan.";
        return RedirectToAction(nameof(Index));
    }
}
