using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyekAkhir.Data;
using ProyekAkhir.Helpers;
using ProyekAkhir.Models.Entities;
using ProyekAkhir.ViewModels;

namespace ProyekAkhir.Controllers;

// Data master Supplier, asal Raw dari luar (Produksi Raw sumber supplier, BR-02).
// Tidak ada hapus: supplier dinonaktifkan saja.
// Hanya Super Admin (draf 23: F-02, Tabel 3.12)
[Authorize(Roles = Roles.SuperAdmin)]
public class SupplierController : Controller
{
    private readonly ApplicationDbContext _db;

    public SupplierController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? cari)
    {
        var query = _db.Suppliers.AsQueryable();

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

        var supplier = new Supplier
        {
            Nama = model.Nama.Trim(),
            Telepon = MitraFormViewModel.Rapikan(model.Telepon),
            Alamat = MitraFormViewModel.Rapikan(model.Alamat),
            IsActive = true,
        };

        _db.Suppliers.Add(supplier);
        await _db.SaveChangesAsync();

        TempData["Sukses"] = $"Supplier {supplier.Nama} berhasil ditambahkan.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(long id)
    {
        var supplier = await _db.Suppliers.FindAsync(id);
        if (supplier is null)
        {
            return NotFound();
        }

        return View("Form", new MitraFormViewModel
        {
            Id = supplier.Id,
            Nama = supplier.Nama,
            Telepon = supplier.Telepon,
            Alamat = supplier.Alamat,
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(long id, MitraFormViewModel model)
    {
        var supplier = await _db.Suppliers.FindAsync(id);
        if (supplier is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            model.Id = id;
            return View("Form", model);
        }

        supplier.Nama = model.Nama.Trim();
        supplier.Telepon = MitraFormViewModel.Rapikan(model.Telepon);
        supplier.Alamat = MitraFormViewModel.Rapikan(model.Alamat);
        await _db.SaveChangesAsync();

        TempData["Sukses"] = $"Supplier {supplier.Nama} berhasil diubah.";
        return RedirectToAction(nameof(Index));
    }

    // Nonaktifkan atau aktifkan kembali. Supplier nonaktif tidak muncul di pilihan transaksi baru.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UbahStatus(long id)
    {
        var supplier = await _db.Suppliers.FindAsync(id);
        if (supplier is null)
        {
            return NotFound();
        }

        supplier.IsActive = !supplier.IsActive;
        await _db.SaveChangesAsync();

        TempData["Sukses"] = supplier.IsActive
            ? $"Supplier {supplier.Nama} diaktifkan kembali."
            : $"Supplier {supplier.Nama} dinonaktifkan.";
        return RedirectToAction(nameof(Index));
    }
}
