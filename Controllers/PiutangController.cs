using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyekAkhir.Data;
using ProyekAkhir.Helpers;
using ProyekAkhir.Models.Entities;
using ProyekAkhir.Models.Enums;
using ProyekAkhir.Services;

namespace ProyekAkhir.Controllers;

// Daftar piutang dan tandai lunas (BR-22), khusus Kasir.
[Authorize(Roles = Roles.Kasir)]
public class PiutangController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly PiutangService _service;

    public PiutangController(ApplicationDbContext db, PiutangService service)
    {
        _db = db;
        _service = service;
    }

    // semua = true menampilkan semua status; default belum lunas, jatuh tempo terdekat di atas
    public async Task<IActionResult> Index(StatusPiutang? status, bool semua = false)
    {
        StatusPiutang? filter = semua ? null : status ?? StatusPiutang.BelumLunas;

        var daftar = await _db.Piutang
            .Include(p => p.JualMaterial).ThenInclude(j => j!.Timbangan).ThenInclude(t => t!.Customer)
            .Include(p => p.Pengubah)
            .Where(p => filter == null || p.Status == filter)
            .OrderBy(p => p.Status)
            .ThenBy(p => p.TanggalJatuhTempo)
            .ToListAsync();

        ViewBag.Status = filter;
        ViewBag.HariIni = Format.HariIniJakarta();
        return View(daftar);
    }

    [HttpGet]
    public async Task<IActionResult> TandaiLunas(long id)
    {
        var data = await AmbilAsync(id);
        if (data is null)
        {
            return NotFound();
        }

        if (data.Status == StatusPiutang.Lunas)
        {
            TempData["Error"] = PiutangService.PesanSudahLunas;
            return RedirectToAction(nameof(Index), new { semua = true });
        }

        ViewBag.TanggalLunas = Format.HariIniJakarta();
        return View(data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TandaiLunas(long id, DateOnly? tanggalLunas)
    {
        var data = await AmbilAsync(id);
        if (data is null)
        {
            return NotFound();
        }

        foreach (var e in PiutangService.ValidasiLunas(tanggalLunas, Format.HariIniJakarta()))
        {
            ModelState.AddModelError(e.Field, e.Pesan);
        }

        if (!ModelState.IsValid)
        {
            ViewBag.TanggalLunas = tanggalLunas;
            return View(data);
        }

        if (!await _service.TandaiLunasAsync(id, tanggalLunas!.Value, IdLogin()))
        {
            TempData["Error"] = PiutangService.PesanSudahLunas;
            return RedirectToAction(nameof(Index), new { semua = true });
        }

        TempData["Sukses"] = $"Piutang {data.JualMaterial!.NomorTransaksi} ditandai lunas per {Format.Tanggal(tanggalLunas)}.";
        return RedirectToAction(nameof(Index));
    }

    // Halaman ini wajib login sebagai Kasir, jadi klaim NameIdentifier selalu ada
    private long IdLogin() => long.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private Task<Piutang?> AmbilAsync(long id) =>
        _db.Piutang
            .Include(p => p.JualMaterial).ThenInclude(j => j!.Timbangan).ThenInclude(t => t!.Customer)
            .Include(p => p.JualMaterial).ThenInclude(j => j!.Timbangan).ThenInclude(t => t!.Material)
            .FirstOrDefaultAsync(p => p.Id == id);
}
