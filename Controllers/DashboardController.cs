using Microsoft.AspNetCore.Mvc;
using ProyekAkhir.Helpers;
using ProyekAkhir.Services;

namespace ProyekAkhir.Controllers;

// Halaman awal setelah login, untuk semua role (dashboard monitoring, F-16).
public class DashboardController : Controller
{
    private readonly DashboardService _service;

    public DashboardController(DashboardService service)
    {
        _service = service;
    }

    // Filter periode; default bulan berjalan. Tanggal terbalik ditukar agar tetap tampil.
    public async Task<IActionResult> Index(DateOnly? dari, DateOnly? sampai)
    {
        var hariIni = Format.HariIniJakarta();
        var awal = dari ?? new DateOnly(hariIni.Year, hariIni.Month, 1);
        var akhir = sampai ?? hariIni;
        if (akhir < awal)
        {
            (awal, akhir) = (akhir, awal);
        }

        return View(await _service.HitungAsync(awal, akhir));
    }
}
