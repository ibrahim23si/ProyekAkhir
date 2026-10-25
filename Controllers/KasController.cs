using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyekAkhir.Data;
using ProyekAkhir.Helpers;
using ProyekAkhir.Models.Entities;
using ProyekAkhir.Services;
using ProyekAkhir.ViewModels;

namespace ProyekAkhir.Controllers;

// Laporan kas dengan saldo berjalan dan transaksi kas manual (BR-26), khusus Kasir.
[Authorize(Roles = Roles.Kasir)]
public class KasController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly KasService _service;

    public KasController(ApplicationDbContext db, KasService service)
    {
        _db = db;
        _service = service;
    }

    // Filter periode; default bulan berjalan. Saldo awal = saldo sebelum tanggal "dari".
    public async Task<IActionResult> Index(DateOnly? dari, DateOnly? sampai)
    {
        var hariIni = Format.HariIniJakarta();
        var awal = dari ?? new DateOnly(hariIni.Year, hariIni.Month, 1);
        var akhir = sampai ?? hariIni;

        var saldoAwal = await _service.SaldoSebelumAsync(awal);
        var baris = KasService.SaldoBerjalan(saldoAwal, await _service.PeriodeAsync(awal, akhir));

        ViewBag.Dari = awal;
        ViewBag.Sampai = akhir;
        ViewBag.SaldoAwal = saldoAwal;
        return View(baris);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View("Form", new KasFormViewModel { Tanggal = Format.HariIniJakarta() });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(KasFormViewModel model)
    {
        Validasi(model);
        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        var data = new LapKas();
        Salin(model, data);
        await _service.SimpanManualAsync(data);

        TempData["Sukses"] = $"Transaksi kas {Label.JenisKas(data.Jenis).ToLowerInvariant()} {Format.Rupiah(data.Nominal)} berhasil disimpan.";
        return RedirectToAction(nameof(Index), PeriodeUntuk(data.Tanggal));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(long id)
    {
        var data = await _db.LapKas.FindAsync(id);
        if (data is null)
        {
            return NotFound();
        }

        if (!KasService.Manual(data))
        {
            TempData["Error"] = KasService.PesanOtomatis;
            return RedirectToAction(nameof(Index), PeriodeUntuk(data.Tanggal));
        }

        return View("Form", new KasFormViewModel
        {
            Id = data.Id,
            Tanggal = data.Tanggal,
            Jenis = data.Jenis,
            Nominal = data.Nominal,
            Keterangan = data.Keterangan,
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(long id, KasFormViewModel model)
    {
        var data = await _db.LapKas.FindAsync(id);
        if (data is null)
        {
            return NotFound();
        }

        if (!KasService.Manual(data))
        {
            TempData["Error"] = KasService.PesanOtomatis;
            return RedirectToAction(nameof(Index), PeriodeUntuk(data.Tanggal));
        }

        model.Id = id;
        Validasi(model);
        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        Salin(model, data);
        await _service.SimpanManualAsync(data);

        TempData["Sukses"] = "Transaksi kas berhasil diubah.";
        return RedirectToAction(nameof(Index), PeriodeUntuk(data.Tanggal));
    }

    // Halaman konfirmasi hapus (tanpa confirm() JavaScript)
    [HttpGet]
    public async Task<IActionResult> Delete(long id)
    {
        var data = await _db.LapKas.Include(k => k.Pembuat).FirstOrDefaultAsync(k => k.Id == id);
        if (data is null)
        {
            return NotFound();
        }

        if (!KasService.Manual(data))
        {
            TempData["Error"] = KasService.PesanOtomatis;
            return RedirectToAction(nameof(Index), PeriodeUntuk(data.Tanggal));
        }

        return View(data);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(long id)
    {
        var data = await _db.LapKas.FindAsync(id);
        if (data is null)
        {
            return NotFound();
        }

        if (!KasService.Manual(data))
        {
            TempData["Error"] = KasService.PesanOtomatis;
            return RedirectToAction(nameof(Index), PeriodeUntuk(data.Tanggal));
        }

        await _service.HapusManualAsync(data);

        TempData["Sukses"] = "Transaksi kas berhasil dihapus.";
        return RedirectToAction(nameof(Index), PeriodeUntuk(data.Tanggal));
    }

    private void Validasi(KasFormViewModel model)
    {
        if (model.Nominal is null)
        {
            return;
        }

        foreach (var e in KasService.Validasi(model.Nominal.Value))
        {
            ModelState.AddModelError(e.Field, e.Pesan);
        }
    }

    private static void Salin(KasFormViewModel model, LapKas data)
    {
        data.Tanggal = model.Tanggal!.Value;
        data.Jenis = model.Jenis!.Value;
        data.Nominal = model.Nominal!.Value;
        data.Keterangan = model.Keterangan!.Trim();
    }

    // Kembali ke laporan bulan transaksi agar barisnya langsung terlihat
    private static object PeriodeUntuk(DateOnly tanggal)
    {
        var awal = new DateOnly(tanggal.Year, tanggal.Month, 1);
        return new { dari = awal.ToString("yyyy-MM-dd"), sampai = awal.AddMonths(1).AddDays(-1).ToString("yyyy-MM-dd") };
    }
}
