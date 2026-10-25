using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyekAkhir.Data;
using ProyekAkhir.Helpers;
using ProyekAkhir.Models.Entities;
using ProyekAkhir.Models.Enums;
using ProyekAkhir.Services;
using ProyekAkhir.ViewModels;

namespace ProyekAkhir.Controllers;

// Pengajuan Aju Kas (F-15, BR-23), khusus Kasir. Approval oleh Super Admin di ApprovalController.
[Authorize(Roles = Roles.Kasir)]
public class AjuKasController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly AjuKasService _service;

    public AjuKasController(ApplicationDbContext db, AjuKasService service)
    {
        _db = db;
        _service = service;
    }

    // Tab status (kosong = semua)
    public async Task<IActionResult> Index(StatusApproval? status)
    {
        var daftar = await _db.AjuKas
            .Where(a => status == null || a.Status == status)
            .OrderByDescending(a => a.Tanggal)
            .ThenByDescending(a => a.Id)
            .ToListAsync();

        ViewBag.Status = status;
        return View(daftar);
    }

    public async Task<IActionResult> Detail(long id)
    {
        var data = await AmbilAsync(id);
        return data is null ? NotFound() : View(data);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View("Form", new AjuKasFormViewModel { Tanggal = Format.HariIniJakarta() });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AjuKasFormViewModel model)
    {
        Validasi(model);
        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        var data = new AjuKas();
        Salin(model, data);
        await _service.SimpanBaruAsync(data);

        TempData["Sukses"] = $"Aju kas {data.NomorPengajuan} sebesar {Format.Rupiah(data.Nominal)} diajukan untuk approval.";
        return RedirectToAction(nameof(Detail), new { id = data.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(long id)
    {
        var data = await _db.AjuKas.FindAsync(id);
        if (data is null)
        {
            return NotFound();
        }

        if (!AjuKasValidator.BolehDiubah(data.Status))
        {
            TempData["Error"] = AjuKasService.PesanTerkunci;
            return RedirectToAction(nameof(Detail), new { id });
        }

        return View("Form", new AjuKasFormViewModel
        {
            Id = data.Id,
            NomorPengajuan = data.NomorPengajuan,
            Tanggal = data.Tanggal,
            Keterangan = data.Keterangan,
            Nominal = data.Nominal,
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(long id, AjuKasFormViewModel model)
    {
        var data = await _db.AjuKas.FindAsync(id);
        if (data is null)
        {
            return NotFound();
        }

        // T061–T063
        if (!AjuKasValidator.BolehDiubah(data.Status))
        {
            TempData["Error"] = AjuKasService.PesanTerkunci;
            return RedirectToAction(nameof(Detail), new { id });
        }

        model.Id = id;
        model.NomorPengajuan = data.NomorPengajuan;
        Validasi(model);
        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        Salin(model, data);
        await _service.UbahAsync(data);

        TempData["Sukses"] = $"Aju kas {data.NomorPengajuan} berhasil diubah.";
        return RedirectToAction(nameof(Detail), new { id });
    }

    // Halaman konfirmasi hapus (tanpa confirm() JavaScript)
    [HttpGet]
    public async Task<IActionResult> Delete(long id)
    {
        var data = await AmbilAsync(id);
        if (data is null)
        {
            return NotFound();
        }

        if (!AjuKasValidator.BolehDiubah(data.Status))
        {
            TempData["Error"] = AjuKasService.PesanTerkunci;
            return RedirectToAction(nameof(Detail), new { id });
        }

        return View(data);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(long id)
    {
        var data = await _db.AjuKas.FindAsync(id);
        if (data is null)
        {
            return NotFound();
        }

        if (!AjuKasValidator.BolehDiubah(data.Status))
        {
            TempData["Error"] = AjuKasService.PesanTerkunci;
            return RedirectToAction(nameof(Detail), new { id });
        }

        await _service.HapusAsync(data);

        TempData["Sukses"] = $"Aju kas {data.NomorPengajuan} berhasil dihapus.";
        return RedirectToAction(nameof(Index));
    }

    // BR-25: pengembalian sisa dana, hanya untuk approved; boleh dicatat ulang untuk koreksi
    [HttpGet]
    public async Task<IActionResult> Refund(long id)
    {
        var data = await AmbilAsync(id);
        if (data is null)
        {
            return NotFound();
        }

        if (!AjuKasValidator.BolehRefund(data.Status))
        {
            TempData["Error"] = AjuKasService.PesanRefundBukanApproved;
            return RedirectToAction(nameof(Detail), new { id });
        }

        ViewBag.TanggalRefund = data.TanggalRefund ?? Format.HariIniJakarta();
        ViewBag.NominalRefund = data.NominalRefund;
        return View(data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Refund(long id, DateOnly? tanggalRefund, decimal? nominalRefund)
    {
        var data = await AmbilAsync(id);
        if (data is null)
        {
            return NotFound();
        }

        if (!AjuKasValidator.BolehRefund(data.Status))
        {
            TempData["Error"] = AjuKasService.PesanRefundBukanApproved;
            return RedirectToAction(nameof(Detail), new { id });
        }

        // Isian yang bukan angka/tanggal sudah ditandai model binding; pesan diganti agar seragam
        ModelState.Clear();
        foreach (var e in AjuKasValidator.ValidasiRefund(data.Nominal, nominalRefund, tanggalRefund, Format.HariIniJakarta()))
        {
            ModelState.AddModelError(e.Field, e.Pesan);
        }

        if (!ModelState.IsValid)
        {
            ViewBag.TanggalRefund = tanggalRefund;
            ViewBag.NominalRefund = nominalRefund;
            return View(data);
        }

        await _service.CatatRefundAsync(data, tanggalRefund!.Value, nominalRefund!.Value);

        TempData["Sukses"] = $"Pengembalian dana {Format.Rupiah(data.NominalRefund)} untuk {data.NomorPengajuan} dicatat.";
        return RedirectToAction(nameof(Detail), new { id });
    }

    // Aturan BR-23 hanya dicek jika nominal sudah diisi
    private void Validasi(AjuKasFormViewModel model)
    {
        if (model.Nominal is null)
        {
            return;
        }

        foreach (var e in AjuKasValidator.Validasi(model.Nominal.Value))
        {
            ModelState.AddModelError(e.Field, e.Pesan);
        }
    }

    private static void Salin(AjuKasFormViewModel model, AjuKas data)
    {
        data.Tanggal = model.Tanggal!.Value;
        data.Keterangan = model.Keterangan!.Trim();
        data.Nominal = model.Nominal!.Value;
    }

    private Task<AjuKas?> AmbilAsync(long id) =>
        _db.AjuKas
            .Include(a => a.Pembuat)
            .Include(a => a.Penyetuju)
            .Include(a => a.LapKas)
            .FirstOrDefaultAsync(a => a.Id == id);
}
