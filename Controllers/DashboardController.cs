using Microsoft.AspNetCore.Mvc;

namespace ProyekAkhir.Controllers;

// Halaman awal setelah login, untuk semua role.
// Isi ringkasan (kartu dan grafik) dibuat di Fase 8.
public class DashboardController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
