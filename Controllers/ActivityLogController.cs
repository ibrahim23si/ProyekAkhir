using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyekAkhir.Data;
using ProyekAkhir.Helpers;
using ProyekAkhir.Models.Enums;
using ProyekAkhir.Services;

namespace ProyekAkhir.Controllers;

// Melihat Activity Log (Iterasi 5, BR-39), khusus Super Admin.
// Hanya baca: sengaja tidak ada action tambah, ubah, atau hapus untuk role mana pun.
[Authorize(Roles = Roles.SuperAdmin)]
public class ActivityLogController : Controller
{
    private readonly ApplicationDbContext _db;

    public ActivityLogController(ApplicationDbContext db)
    {
        _db = db;
    }

    // Filter tanggal (WIB), pengguna, modul, dan aksi; terbaru dulu, 50 per halaman; periode default bulan berjalan
    [HttpGet]
    public async Task<IActionResult> Index(DateOnly? dari, DateOnly? sampai, long? pengguna, string? modul, AksiLog? aksi, int halaman = 1)
    {
        var hariIni = Format.HariIniJakarta();
        var awal = dari ?? new DateOnly(hariIni.Year, hariIni.Month, 1);
        var akhir = sampai ?? hariIni;
        var mulaiUtc = Format.AwalHariUtc(awal);
        var selesaiUtc = Format.AwalHariUtc(akhir.AddDays(1));

        var query = _db.ActivityLogs
            .AsNoTracking()
            .Where(a => a.CreatedAt >= mulaiUtc && a.CreatedAt < selesaiUtc)
            .Where(a => pengguna == null || a.UserId == pengguna)
            .Where(a => string.IsNullOrEmpty(modul) || a.Modul == modul)
            .Where(a => aksi == null || a.Aksi == aksi);

        var jumlah = await query.CountAsync();
        halaman = ActivityLogTampilan.HalamanValid(halaman, jumlah);
        var daftar = await query
            .Include(a => a.User)
            .OrderByDescending(a => a.CreatedAt)
            .ThenByDescending(a => a.Id)
            .Skip((halaman - 1) * ActivityLogTampilan.PerHalaman)
            .Take(ActivityLogTampilan.PerHalaman)
            .ToListAsync();

        ViewBag.Dari = awal;
        ViewBag.Sampai = akhir;
        ViewBag.Pengguna = pengguna;
        ViewBag.Modul = modul;
        ViewBag.Aksi = aksi;
        ViewBag.Halaman = halaman;
        ViewBag.Jumlah = jumlah;
        ViewBag.DaftarPengguna = await _db.Users.AsNoTracking().OrderBy(u => u.Name).ToListAsync();
        // Pilihan modul hanya yang pernah tercatat
        ViewBag.DaftarModul = await _db.ActivityLogs.Select(a => a.Modul).Distinct().OrderBy(m => m).ToListAsync();
        return View(daftar);
    }

    [HttpGet]
    public async Task<IActionResult> Detail(long id)
    {
        var data = await _db.ActivityLogs
            .AsNoTracking()
            .Include(a => a.User)
            .SingleOrDefaultAsync(a => a.Id == id);
        if (data is null)
        {
            return NotFound();
        }

        ViewBag.Baris = ActivityLogTampilan.Baris(data.NilaiSebelum, data.NilaiSesudah);
        return View(data);
    }
}
