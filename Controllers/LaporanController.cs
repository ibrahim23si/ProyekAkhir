using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProyekAkhir.Data;
using ProyekAkhir.Helpers;
using ProyekAkhir.Models.Enums;
using ProyekAkhir.Services;

namespace ProyekAkhir.Controllers;

// Laporan read-only + ekspor CSV (bagian 6). Akses per kelompok lewat [Authorize] (T013):
// operasional = super_admin + admin_operasional; penjualan & keuangan menyusul (Tugas 8.4).
public class LaporanController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly LaporanService _service;

    public LaporanController(ApplicationDbContext db, LaporanService service)
    {
        _db = db;
        _service = service;
    }

    // Daftar laporan sesuai role yang login
    public IActionResult Index()
    {
        var role = User.FindFirstValue(ClaimTypes.Role);
        ViewBag.Operasional = role is Roles.SuperAdmin or Roles.AdminOperasional;
        return View();
    }

    // csv = true mengunduh isi yang sama sebagai file CSV
    [Authorize(Roles = Roles.SuperAdmin + "," + Roles.AdminOperasional)]
    public async Task<IActionResult> Operasional(LaporanOperasional jenis, DateOnly? dari, DateOnly? sampai,
        JenisKeluar? jenisKeluar, long? materialId, bool csv = false)
    {
        // Nama laporan / filter yang tidak dikenal tidak boleh jatuh ke nilai default enum
        if (!ModelState.IsValid)
        {
            return BadRequest();
        }

        var (awal, akhir) = Periode(dari, sampai);
        var tabel = await _service.OperasionalAsync(jenis, awal, akhir, jenisKeluar, materialId);

        if (csv)
        {
            return File(CsvLaporan.Buat(tabel), "text/csv; charset=utf-8", NamaFile(jenis.ToString(), awal, akhir));
        }

        ViewBag.Jenis = jenis;
        ViewBag.Dari = awal;
        ViewBag.Sampai = akhir;
        ViewBag.JenisKeluar = jenisKeluar;
        ViewBag.MaterialId = materialId;
        if (jenis == LaporanOperasional.MutasiStok)
        {
            ViewBag.PilihanMaterial = await _db.Materials
                .OrderBy(m => m.Kelompok).ThenBy(m => m.Kode)
                .Select(m => new SelectListItem($"{m.Kode} – {m.Nama}", m.Id.ToString(), m.Id == materialId))
                .ToListAsync();
        }

        return View("Tabel", tabel);
    }

    // Default bulan berjalan; tanggal terbalik ditukar
    private static (DateOnly, DateOnly) Periode(DateOnly? dari, DateOnly? sampai)
    {
        var hariIni = Format.HariIniJakarta();
        var awal = dari ?? new DateOnly(hariIni.Year, hariIni.Month, 1);
        var akhir = sampai ?? hariIni;
        return akhir < awal ? (akhir, awal) : (awal, akhir);
    }

    // mis. laporan-ProduksiRaw-20261001-20261026.csv
    private static string NamaFile(string jenis, DateOnly dari, DateOnly sampai) =>
        $"laporan-{jenis}-{dari:yyyyMMdd}-{sampai:yyyyMMdd}.csv";
}
