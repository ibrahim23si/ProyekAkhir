using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyekAkhir.Data;
using ProyekAkhir.Helpers;
using ProyekAkhir.Models.Entities;
using ProyekAkhir.Services;
using ProyekAkhir.ViewModels;

namespace ProyekAkhir.Controllers;

// Kelola Produksi Tanah (F-04, Lampiran A), khusus Admin Operasional
[Authorize(Roles = Roles.AdminOperasional)]
public class ProduksiTanahController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly ProduksiTanahService _service;

    public ProduksiTanahController(ApplicationDbContext db, ProduksiTanahService service)
    {
        _db = db;
        _service = service;
    }

    // Filter tanggal; periode default bulan berjalan
    public async Task<IActionResult> Index(DateOnly? dari, DateOnly? sampai)
    {
        var hariIni = Format.HariIniJakarta();
        var awal = dari ?? new DateOnly(hariIni.Year, hariIni.Month, 1);
        var akhir = sampai ?? hariIni;

        var daftar = await _db.ProduksiTanah
            .Where(p => p.Tanggal >= awal && p.Tanggal <= akhir)
            .OrderByDescending(p => p.Tanggal)
            .ThenByDescending(p => p.Id)
            .ToListAsync();

        ViewBag.Dari = awal;
        ViewBag.Sampai = akhir;
        return View(daftar);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View("Form", new ProduksiTanahFormViewModel { Tanggal = Format.HariIniJakarta() });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProduksiTanahFormViewModel model)
    {
        Validasi(model);
        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        var data = new ProduksiTanah();
        Salin(model, data);
        await _service.SimpanAsync(data);

        TempData["Sukses"] = $"Produksi Tanah {Format.Tanggal(data.Tanggal)} sebesar {Format.Angka(data.Tonase)} ton berhasil disimpan.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(long id)
    {
        var data = await _db.ProduksiTanah.FindAsync(id);
        if (data is null)
        {
            return NotFound();
        }

        return View("Form", new ProduksiTanahFormViewModel
        {
            Id = data.Id,
            Tanggal = data.Tanggal,
            Gross = data.Gross,
            Tara = data.Tara,
            Keterangan = data.Keterangan,
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(long id, ProduksiTanahFormViewModel model)
    {
        var data = await _db.ProduksiTanah.FindAsync(id);
        if (data is null)
        {
            return NotFound();
        }

        model.Id = id;
        Validasi(model);
        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        Salin(model, data);
        await _service.SimpanAsync(data);

        TempData["Sukses"] = $"Produksi Tanah {Format.Tanggal(data.Tanggal)} berhasil diubah.";
        return RedirectToAction(nameof(Index));
    }

    // Halaman konfirmasi hapus (tanpa confirm() JavaScript)
    [HttpGet]
    public async Task<IActionResult> Delete(long id)
    {
        var data = await _db.ProduksiTanah.FindAsync(id);
        return data is null ? NotFound() : View(data);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(long id)
    {
        var data = await _db.ProduksiTanah.FindAsync(id);
        if (data is null)
        {
            return NotFound();
        }

        await _service.HapusAsync(data);

        TempData["Sukses"] = $"Produksi Tanah {Format.Tanggal(data.Tanggal)} sebesar {Format.Angka(data.Tonase)} ton berhasil dihapus.";
        return RedirectToAction(nameof(Index));
    }

    // Gross/tara dicek dulu (Tugas 12.6), lalu BR-05 pada netto
    private void Validasi(ProduksiTanahFormViewModel model)
    {
        if (model.Gross is null || model.Tara is null)
        {
            return;
        }

        var error = GrossTara.Validasi(model.Gross.Value, model.Tara.Value);
        if (error.Count == 0)
        {
            error.AddRange(ProduksiTanahService.Validasi(GrossTara.Netto(model.Gross.Value, model.Tara.Value)));
        }

        foreach (var e in error)
        {
            // Form tidak punya isian Tonase; pesan tonase ditempel di isian Gross
            ModelState.AddModelError(e.Field == "Tonase" ? nameof(model.Gross) : e.Field, e.Pesan);
        }
    }

    private static void Salin(ProduksiTanahFormViewModel model, ProduksiTanah data)
    {
        data.Tanggal = model.Tanggal!.Value;
        data.Gross = model.Gross!.Value;
        data.Tara = model.Tara!.Value; // tonase (netto) dihitung ProduksiTanahService.SimpanAsync
        data.Keterangan = MitraFormViewModel.Rapikan(model.Keterangan);
    }
}
