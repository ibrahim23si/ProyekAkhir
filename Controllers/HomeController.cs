using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProyekAkhir.Models;

namespace ProyekAkhir.Controllers;

// Halaman galat aplikasi. Halaman awal ada di DashboardController.
public class HomeController : Controller
{
    // Halaman error harus bisa tampil walau belum login
    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    // Kode status tanpa isi (mis. 404 alamat salah, 400 permintaan tidak valid) diganti halaman ramah
    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Status(int kode)
    {
        ViewBag.Kode = kode;
        return View();
    }
}
