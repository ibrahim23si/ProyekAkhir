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

// Laporan read-only + ekspor Excel (bagian 6, Tugas 12.4). Akses per kelompok lewat [Authorize] (T013):
// operasional = super_admin + admin_operasional; penjualan & keuangan = super_admin + kasir.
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
        ViewBag.Keuangan = role is Roles.SuperAdmin or Roles.Kasir;
        return View();
    }

    // cari menyaring baris (Tugas 12.3); excel = true mengunduh isi yang sama sebagai file .xlsx (Tugas 12.4)
    [Authorize(Roles = Roles.SuperAdmin + "," + Roles.AdminOperasional)]
    public async Task<IActionResult> Operasional(LaporanOperasional jenis, DateOnly? dari, DateOnly? sampai,
        JenisKeluar? jenisKeluar, long? materialId, string? cari, bool excel = false)
    {
        // Nama laporan / filter yang tidak dikenal tidak boleh jatuh ke nilai default enum
        if (!ModelState.IsValid)
        {
            return BadRequest();
        }

        var (awal, akhir) = Periode(dari, sampai);
        var tabel = SaringLaporan.Cari(await _service.OperasionalAsync(jenis, awal, akhir, jenisKeluar, materialId), cari);

        if (excel)
        {
            return File(ExcelLaporan.Buat(tabel, awal, akhir, cari), ExcelLaporan.ContentType, NamaFile(jenis.ToString(), awal, akhir));
        }

        ViewBag.Jenis = jenis;
        ViewBag.Cari = cari;
        ViewBag.Dari = awal;
        ViewBag.Sampai = akhir;
        ViewBag.FilterJenisKeluar = jenis == LaporanOperasional.Timbangan;
        ViewBag.JenisKeluar = jenisKeluar;
        if (jenis == LaporanOperasional.MutasiStok)
        {
            // Batu Kotor (non_stok) tidak punya mutasi (BR-34)
            ViewBag.PilihanMaterial = await _db.Materials
                .Where(m => m.Kelompok != KelompokMaterial.NonStok)
                .OrderBy(m => m.Kelompok).ThenBy(m => m.Kode)
                .Select(m => new SelectListItem($"{m.Kode} – {m.Nama}", m.Id.ToString(), m.Id == materialId))
                .ToListAsync();
        }

        return View("Tabel", tabel);
    }

    // status untuk Jual Material & Aju Kas, statusPiutang untuk Piutang, kelompok untuk Jual Material; Kas tanpa filter
    [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Kasir)]
    public async Task<IActionResult> Keuangan(LaporanKeuangan jenis, DateOnly? dari, DateOnly? sampai,
        StatusApproval? status, StatusPiutang? statusPiutang, KelompokPenjualan? kelompok, string? cari, bool excel = false)
    {
        // Nama laporan / filter yang tidak dikenal tidak boleh jatuh ke nilai default enum
        if (!ModelState.IsValid)
        {
            return BadRequest();
        }

        var (awal, akhir) = Periode(dari, sampai);
        var tabel = SaringLaporan.Cari(await _service.KeuanganAsync(jenis, awal, akhir, status, statusPiutang, kelompok), cari);

        if (excel)
        {
            return File(ExcelLaporan.Buat(tabel, awal, akhir, cari), ExcelLaporan.ContentType, NamaFile(jenis.ToString(), awal, akhir));
        }

        ViewBag.Jenis = jenis;
        ViewBag.Cari = cari;
        ViewBag.Dari = awal;
        ViewBag.Sampai = akhir;
        if (jenis is LaporanKeuangan.JualMaterial or LaporanKeuangan.AjuKas)
        {
            ViewBag.NamaFilterStatus = "status";
            ViewBag.FilterStatus = Enum.GetValues<StatusApproval>()
                .Select(s => new SelectListItem(Label.Status(s), s.ToString(), s == status))
                .ToList();
        }
        else if (jenis == LaporanKeuangan.Piutang)
        {
            ViewBag.NamaFilterStatus = "statusPiutang";
            ViewBag.FilterStatus = Enum.GetValues<StatusPiutang>()
                .Select(s => new SelectListItem(Label.StatusPiutang(s), s.ToString(), s == statusPiutang))
                .ToList();
        }

        // Draf 23: pisahkan penjualan material stok dan Batu Kotor
        if (jenis == LaporanKeuangan.JualMaterial)
        {
            ViewBag.FilterKelompok = Enum.GetValues<KelompokPenjualan>()
                .Select(k => new SelectListItem(LaporanService.Judul(k), k.ToString(), k == kelompok))
                .ToList();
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

    // mis. laporan-ProduksiRaw-20261001-20261026.xlsx
    private static string NamaFile(string jenis, DateOnly dari, DateOnly sampai) =>
        $"laporan-{jenis}-{dari:yyyyMMdd}-{sampai:yyyyMMdd}.xlsx";
}
