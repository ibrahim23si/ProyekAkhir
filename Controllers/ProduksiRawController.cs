using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProyekAkhir.Data;
using ProyekAkhir.Helpers;
using ProyekAkhir.Models.Entities;
using ProyekAkhir.Models.Enums;
using ProyekAkhir.Services;
using ProyekAkhir.ViewModels;

namespace ProyekAkhir.Controllers;

// Kelola Produksi Raw (F-03, Lampiran A), khusus Admin Operasional.
// Aturan bisnis di ProduksiRawValidator / ProduksiRawService, bukan di sini.
[Authorize(Roles = Roles.AdminOperasional)]
public class ProduksiRawController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly ProduksiRawService _service;

    public ProduksiRawController(ApplicationDbContext db, ProduksiRawService service)
    {
        _db = db;
        _service = service;
    }

    // Filter tanggal dan sumber; periode default bulan berjalan
    public async Task<IActionResult> Index(DateOnly? dari, DateOnly? sampai, SumberRaw? sumber)
    {
        var hariIni = Format.HariIniJakarta();
        var awal = dari ?? new DateOnly(hariIni.Year, hariIni.Month, 1);
        var akhir = sampai ?? hariIni;

        var daftar = await _db.ProduksiRaw
            .Include(p => p.Supplier)
            .Where(p => p.Tanggal >= awal && p.Tanggal <= akhir)
            .Where(p => sumber == null || p.Sumber == sumber)
            .OrderByDescending(p => p.Tanggal)
            .ThenByDescending(p => p.Id)
            .ToListAsync();

        ViewBag.Dari = awal;
        ViewBag.Sampai = akhir;
        ViewBag.Sumber = sumber;
        return View(daftar);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        return await TampilkanFormAsync(new ProduksiRawFormViewModel { Tanggal = Format.HariIniJakarta(), Sumber = SumberRaw.Tambang }, null);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProduksiRawFormViewModel model)
    {
        await ValidasiAsync(model, null);
        if (!ModelState.IsValid)
        {
            return await TampilkanFormAsync(model, null);
        }

        var data = new ProduksiRaw();
        Salin(model, data);
        await _service.SimpanAsync(data);

        TempData["Sukses"] = $"Produksi Raw {Format.Tanggal(data.Tanggal)} sebesar {Format.Angka(data.Tonase)} ton berhasil disimpan.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(long id)
    {
        var data = await _db.ProduksiRaw.FindAsync(id);
        if (data is null)
        {
            return NotFound();
        }

        var model = new ProduksiRawFormViewModel
        {
            Id = data.Id,
            Tanggal = data.Tanggal,
            Sumber = data.Sumber,
            SupplierId = data.SupplierId,
            Nopol = data.Nopol,
            Gross = data.Gross,
            Tara = data.Tara,
            JamMulai = data.JamMulai,
            JamSelesai = data.JamSelesai,
            Keterangan = data.Keterangan,
        };
        return await TampilkanFormAsync(model, data.SupplierId);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(long id, ProduksiRawFormViewModel model)
    {
        var data = await _db.ProduksiRaw.FindAsync(id);
        if (data is null)
        {
            return NotFound();
        }

        model.Id = id;
        await ValidasiAsync(model, data.SupplierId);
        if (!ModelState.IsValid)
        {
            return await TampilkanFormAsync(model, data.SupplierId);
        }

        Salin(model, data);
        await _service.SimpanAsync(data);

        TempData["Sukses"] = $"Produksi Raw {Format.Tanggal(data.Tanggal)} berhasil diubah.";
        return RedirectToAction(nameof(Index));
    }

    // Halaman konfirmasi hapus (tanpa confirm() JavaScript)
    [HttpGet]
    public async Task<IActionResult> Delete(long id)
    {
        var data = await _db.ProduksiRaw.Include(p => p.Supplier).FirstOrDefaultAsync(p => p.Id == id);
        return data is null ? NotFound() : View(data);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(long id)
    {
        var data = await _db.ProduksiRaw.FindAsync(id);
        if (data is null)
        {
            return NotFound();
        }

        await _service.HapusAsync(data);

        TempData["Sukses"] = $"Produksi Raw {Format.Tanggal(data.Tanggal)} sebesar {Format.Angka(data.Tonase)} ton berhasil dihapus.";
        return RedirectToAction(nameof(Index));
    }

    // Aturan bersyarat hanya dicek jika isian dasar (sumber, gross, tara) sudah ada.
    // Gross/tara dicek dulu (Tugas 12.6); aturan BR-01 s.d. BR-03 memakai netto sebagai tonase.
    private async Task ValidasiAsync(ProduksiRawFormViewModel model, long? supplierLamaId)
    {
        if (model.Sumber is null || model.Gross is null || model.Tara is null)
        {
            return;
        }

        var errorBerat = GrossTara.Validasi(model.Gross.Value, model.Tara.Value);
        foreach (var e in errorBerat)
        {
            ModelState.AddModelError(e.Field, e.Pesan);
        }

        var netto = errorBerat.Count == 0 ? GrossTara.Netto(model.Gross.Value, model.Tara.Value) : 0;
        var input = new InputProduksiRaw(model.Sumber.Value, model.SupplierId, netto, model.JamMulai, model.JamSelesai);
        foreach (var e in await _service.ValidasiAsync(input, supplierLamaId))
        {
            // Form tidak punya isian Tonase; pesan tonase ditempel di isian Gross
            ModelState.AddModelError(e.Field == "Tonase" ? nameof(model.Gross) : e.Field, e.Pesan);
        }
    }

    private static void Salin(ProduksiRawFormViewModel model, ProduksiRaw data)
    {
        data.Tanggal = model.Tanggal!.Value;
        data.Sumber = model.Sumber!.Value;
        data.SupplierId = model.SupplierId;
        data.Nopol = Nopol.Rapikan(model.Nopol);
        data.Gross = model.Gross!.Value;
        data.Tara = model.Tara!.Value; // tonase (netto) dihitung ProduksiRawService.SimpanAsync
        data.JamMulai = model.JamMulai;
        data.JamSelesai = model.JamSelesai;
        data.Keterangan = MitraFormViewModel.Rapikan(model.Keterangan);
    }

    // Pilihan supplier: yang aktif, ditambah supplier lama data ini (walau sudah nonaktif)
    private async Task<IActionResult> TampilkanFormAsync(ProduksiRawFormViewModel model, long? supplierLamaId)
    {
        var suppliers = await _db.Suppliers
            .Where(s => s.IsActive || s.Id == supplierLamaId)
            .OrderBy(s => s.Nama)
            .ToListAsync();

        ViewBag.PilihanSupplier = suppliers
            .Select(s => new SelectListItem(s.IsActive ? s.Nama : $"{s.Nama} (nonaktif)", s.Id.ToString()))
            .ToList();
        return View("Form", model);
    }
}
