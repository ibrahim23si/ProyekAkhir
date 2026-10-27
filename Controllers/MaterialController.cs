using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyekAkhir.Data;
using ProyekAkhir.Helpers;
using ProyekAkhir.Models.Entities;
using ProyekAkhir.Models.Enums;
using ProyekAkhir.ViewModels;

namespace ProyekAkhir.Controllers;

// Data master Material. Tidak ada hapus: material dinonaktifkan saja.
// Hanya Super Admin (draf 23: F-02, Tabel 3.12)
[Authorize(Roles = Roles.SuperAdmin)]
public class MaterialController : Controller
{
    // Kategori yang boleh dipilih untuk material baru (Raw dan Tanah dikunci)
    public static readonly KategoriMaterial[] KategoriBaru = { KategoriMaterial.Olahan, KategoriMaterial.Base };

    // Material bawaan yang tidak bisa dinonaktifkan: Raw dan Tanah (dibutuhkan Produksi Raw/Tanah dan
    // Pembentukan Base), serta Batu Kotor (draf 23). Kode, kelompok, dan kategori material mana pun tidak bisa diubah.
    public static bool Dikunci(KategoriMaterial kategori) =>
        kategori is KategoriMaterial.Raw or KategoriMaterial.Tanah or KategoriMaterial.BatuKotor;

    private readonly ApplicationDbContext _db;

    public MaterialController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? cari)
    {
        var query = _db.Materials.AsQueryable();

        if (!string.IsNullOrWhiteSpace(cari))
        {
            var kata = cari.Trim().ToLower();
            query = query.Where(m => m.Kode.ToLower().Contains(kata) || m.Nama.ToLower().Contains(kata));
        }

        // Diurutkan di memori agar mengikuti urutan enum (Raw, Tanah, Olahan, Base),
        // bukan urutan abjad teks di database. Jumlah material sedikit.
        var daftar = (await query.ToListAsync())
            .OrderBy(m => m.Kelompok)
            .ThenBy(m => m.Kategori)
            .ThenBy(m => m.Kode)
            .ToList();

        ViewBag.Cari = cari;
        return View(daftar);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View("Form", new MaterialFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MaterialFormViewModel model)
    {
        var kode = (model.Kode ?? string.Empty).Trim().ToUpperInvariant();

        if (model.Kategori.HasValue && !KategoriBaru.Contains(model.Kategori.Value))
        {
            ModelState.AddModelError(nameof(model.Kategori), "Material baru hanya boleh berkategori Olahan atau Base.");
        }

        if (kode.Length > 0 && await _db.Materials.AnyAsync(m => m.Kode == kode))
        {
            ModelState.AddModelError(nameof(model.Kode), "Kode sudah digunakan.");
        }

        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        var material = new Material
        {
            Kode = kode,
            Nama = model.Nama.Trim(),
            // Olahan dan Base selalu Sub Stok
            Kelompok = KelompokMaterial.Sub,
            Kategori = model.Kategori!.Value,
            IsActive = true,
        };

        _db.Materials.Add(material);
        await _db.SaveChangesAsync();

        TempData["Sukses"] = $"Material {material.Kode} berhasil ditambahkan.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(long id)
    {
        var material = await _db.Materials.FindAsync(id);
        if (material is null)
        {
            return NotFound();
        }

        return View("Form", new MaterialFormViewModel
        {
            Id = material.Id,
            Kode = material.Kode,
            Nama = material.Nama,
            Kategori = material.Kategori,
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(long id, MaterialFormViewModel model)
    {
        var material = await _db.Materials.FindAsync(id);
        if (material is null)
        {
            return NotFound();
        }

        // Kode dan kategori tidak bisa diubah, jadi tidak ikut divalidasi
        ModelState.Remove(nameof(model.Kode));
        ModelState.Remove(nameof(model.Kategori));

        if (!ModelState.IsValid)
        {
            model.Id = id;
            model.Kode = material.Kode;
            model.Kategori = material.Kategori;
            return View("Form", model);
        }

        material.Nama = model.Nama.Trim();
        await _db.SaveChangesAsync();

        TempData["Sukses"] = $"Material {material.Kode} berhasil diubah.";
        return RedirectToAction(nameof(Index));
    }

    // Nonaktifkan atau aktifkan kembali. Material nonaktif tidak muncul di pilihan transaksi baru.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UbahStatus(long id)
    {
        var material = await _db.Materials.FindAsync(id);
        if (material is null)
        {
            return NotFound();
        }

        if (Dikunci(material.Kategori))
        {
            TempData["Error"] = $"Material {material.Kode} tidak dapat dinonaktifkan.";
            return RedirectToAction(nameof(Index));
        }

        material.IsActive = !material.IsActive;
        await _db.SaveChangesAsync();

        TempData["Sukses"] = material.IsActive
            ? $"Material {material.Kode} diaktifkan kembali."
            : $"Material {material.Kode} dinonaktifkan.";
        return RedirectToAction(nameof(Index));
    }
}
