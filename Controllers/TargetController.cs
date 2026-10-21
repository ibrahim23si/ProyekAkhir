using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyekAkhir.Data;
using ProyekAkhir.Helpers;
using ProyekAkhir.Models.Entities;
using ProyekAkhir.Services;
using ProyekAkhir.ViewModels;

namespace ProyekAkhir.Controllers;

// Kelola Target produksi (Lampiran A), khusus Super Admin.
// created_by / updated_by diisi otomatis oleh ApplicationDbContext.
[Authorize(Roles = Roles.SuperAdmin)]
public class TargetController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly TargetService _targetService;

    public TargetController(ApplicationDbContext db, TargetService targetService)
    {
        _db = db;
        _targetService = targetService;
    }

    public async Task<IActionResult> Index()
    {
        var daftar = await _db.Targets
            .Include(t => t.Pembuat)
            .OrderByDescending(t => t.TanggalMulai)
            .ToListAsync();

        ViewBag.HariIni = Format.HariIniJakarta();
        return View(daftar);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View("Form", new TargetFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TargetFormViewModel model)
    {
        await ValidasiRentangAsync(model, null);
        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        var target = new Target
        {
            TonaseTarget = model.TonaseTarget!.Value,
            TanggalMulai = model.TanggalMulai!.Value,
            TanggalSelesai = model.TanggalSelesai!.Value,
            Keterangan = MitraFormViewModel.Rapikan(model.Keterangan),
        };

        _db.Targets.Add(target);
        await _db.SaveChangesAsync();

        TempData["Sukses"] = $"Target {Periode(target)} berhasil ditambahkan.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(long id)
    {
        var target = await _db.Targets.FindAsync(id);
        if (target is null)
        {
            return NotFound();
        }

        return View("Form", new TargetFormViewModel
        {
            Id = target.Id,
            TonaseTarget = target.TonaseTarget,
            TanggalMulai = target.TanggalMulai,
            TanggalSelesai = target.TanggalSelesai,
            Keterangan = target.Keterangan,
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(long id, TargetFormViewModel model)
    {
        var target = await _db.Targets.FindAsync(id);
        if (target is null)
        {
            return NotFound();
        }

        model.Id = id;
        await ValidasiRentangAsync(model, id);
        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        target.TonaseTarget = model.TonaseTarget!.Value;
        target.TanggalMulai = model.TanggalMulai!.Value;
        target.TanggalSelesai = model.TanggalSelesai!.Value;
        target.Keterangan = MitraFormViewModel.Rapikan(model.Keterangan);
        await _db.SaveChangesAsync();

        TempData["Sukses"] = $"Target {Periode(target)} berhasil diubah.";
        return RedirectToAction(nameof(Index));
    }

    // Halaman konfirmasi hapus (tanpa confirm() JavaScript, spesifikasi 2.2)
    [HttpGet]
    public async Task<IActionResult> Delete(long id)
    {
        var target = await _db.Targets.FindAsync(id);
        return target is null ? NotFound() : View(target);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(long id)
    {
        var target = await _db.Targets.FindAsync(id);
        if (target is null)
        {
            return NotFound();
        }

        _db.Targets.Remove(target);
        await _db.SaveChangesAsync();

        TempData["Sukses"] = $"Target {Periode(target)} berhasil dihapus.";
        return RedirectToAction(nameof(Index));
    }

    // BR-27 dicek hanya jika kedua tanggal sudah terisi
    private async Task ValidasiRentangAsync(TargetFormViewModel model, long? kecualiId)
    {
        if (model.TanggalMulai.HasValue && model.TanggalSelesai.HasValue)
        {
            var pesan = await _targetService.CekRentangAsync(model.TanggalMulai.Value, model.TanggalSelesai.Value, kecualiId);
            if (pesan is not null)
            {
                ModelState.AddModelError(nameof(model.TanggalSelesai), pesan);
            }
        }
    }

    private static string Periode(Target target) =>
        $"{Format.Tanggal(target.TanggalMulai)} – {Format.Tanggal(target.TanggalSelesai)}";
}
