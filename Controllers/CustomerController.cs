using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyekAkhir.Data;
using ProyekAkhir.Helpers;
using ProyekAkhir.Models.Entities;
using ProyekAkhir.ViewModels;

namespace ProyekAkhir.Controllers;

// Data master Customer. Tidak ada hapus: customer dinonaktifkan saja.
// Hanya Super Admin (draf 23: F-02, Tabel 3.12)
[Authorize(Roles = Roles.SuperAdmin)]
public class CustomerController : Controller
{
    private readonly ApplicationDbContext _db;

    public CustomerController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? cari)
    {
        var query = _db.Customers.AsQueryable();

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

        var customer = new Customer
        {
            Nama = model.Nama.Trim(),
            Telepon = MitraFormViewModel.Rapikan(model.Telepon),
            Alamat = MitraFormViewModel.Rapikan(model.Alamat),
            IsActive = true,
        };

        _db.Customers.Add(customer);
        await _db.SaveChangesAsync();

        TempData["Sukses"] = $"Customer {customer.Nama} berhasil ditambahkan.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(long id)
    {
        var customer = await _db.Customers.FindAsync(id);
        if (customer is null)
        {
            return NotFound();
        }

        return View("Form", new MitraFormViewModel
        {
            Id = customer.Id,
            Nama = customer.Nama,
            Telepon = customer.Telepon,
            Alamat = customer.Alamat,
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(long id, MitraFormViewModel model)
    {
        var customer = await _db.Customers.FindAsync(id);
        if (customer is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            model.Id = id;
            return View("Form", model);
        }

        customer.Nama = model.Nama.Trim();
        customer.Telepon = MitraFormViewModel.Rapikan(model.Telepon);
        customer.Alamat = MitraFormViewModel.Rapikan(model.Alamat);
        await _db.SaveChangesAsync();

        TempData["Sukses"] = $"Customer {customer.Nama} berhasil diubah.";
        return RedirectToAction(nameof(Index));
    }

    // Nonaktifkan atau aktifkan kembali. Customer nonaktif tidak muncul di pilihan transaksi baru.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UbahStatus(long id)
    {
        var customer = await _db.Customers.FindAsync(id);
        if (customer is null)
        {
            return NotFound();
        }

        customer.IsActive = !customer.IsActive;
        await _db.SaveChangesAsync();

        TempData["Sukses"] = customer.IsActive
            ? $"Customer {customer.Nama} diaktifkan kembali."
            : $"Customer {customer.Nama} dinonaktifkan.";
        return RedirectToAction(nameof(Index));
    }
}
