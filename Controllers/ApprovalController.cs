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

// Approval Jual Material (F-14) dan Aju Kas (F-15), khusus Super Admin.
[Authorize(Roles = Roles.SuperAdmin)]
public class ApprovalController : Controller
{
    private const string PesanCatatanWajib = "Catatan penolakan wajib diisi.";

    private readonly ApplicationDbContext _db;
    private readonly ApprovalService _service;

    public ApprovalController(ApplicationDbContext db, ApprovalService service)
    {
        _db = db;
        _service = service;
    }

    // Tab status; default menunggu approval, yang terlama di atas.
    // cari (Tugas 12.3): nomor transaksi, nomor tiket, customer, material, metode, atau nama pengaju.
    public async Task<IActionResult> Index(StatusApproval? status = StatusApproval.Pending, string? cari = null)
    {
        var query = _db.JualMaterial
            .Include(j => j.Timbangan).ThenInclude(t => t!.Customer)
            .Include(j => j.Timbangan).ThenInclude(t => t!.Material)
            .Include(j => j.Pembuat)
            .Where(j => status == null || j.Status == status);

        var daftar = status == StatusApproval.Pending
            ? await query.OrderBy(j => j.CreatedAt).ToListAsync()
            : await query.OrderByDescending(j => j.ApprovedAt ?? j.CreatedAt).ToListAsync();

        ViewBag.Status = status;
        ViewBag.Cari = cari;
        return View(daftar
            .Where(j => Cari.Cocok(cari, j.NomorTransaksi, j.Timbangan!.NomorTiket, j.Timbangan.Customer?.Nama,
                j.Timbangan.Material!.Kode, j.Timbangan.Material.Nama, Label.MetodeBayar(j.MetodeBayar), j.Pembuat?.Name))
            .ToList());
    }

    public async Task<IActionResult> Detail(long id)
    {
        var data = await AmbilAsync(id);
        return data is null ? NotFound() : View(data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Setujui(long id)
    {
        var hasil = await _service.SetujuiJualAsync(id, IdLogin());
        if (hasil == HasilApproval.TidakDitemukan)
        {
            return NotFound();
        }

        if (hasil == HasilApproval.BukanPending)
        {
            TempData["Error"] = ApprovalService.PesanBukanPending;
            return RedirectToAction(nameof(Detail), new { id });
        }

        var nomor = await _db.JualMaterial.Where(j => j.Id == id).Select(j => new { j.NomorTransaksi, j.MetodeBayar }).SingleAsync();
        TempData["Sukses"] = nomor.MetodeBayar == MetodeBayar.Tempo
            ? $"{nomor.NomorTransaksi} disetujui. Piutang dibuat."
            : $"{nomor.NomorTransaksi} disetujui. Kas masuk dicatat.";
        return RedirectToAction(nameof(Index));
    }

    // BR-21: catatan wajib (T055, T056)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Tolak(long id, string? catatanReject)
    {
        if (string.IsNullOrWhiteSpace(catatanReject))
        {
            var data = await AmbilAsync(id);
            if (data is null)
            {
                return NotFound();
            }

            ModelState.AddModelError("catatanReject", PesanCatatanWajib);
            return View("Detail", data);
        }

        var hasil = await _service.TolakJualAsync(id, catatanReject, IdLogin());
        if (hasil == HasilApproval.TidakDitemukan)
        {
            return NotFound();
        }

        if (hasil == HasilApproval.BukanPending)
        {
            TempData["Error"] = ApprovalService.PesanBukanPending;
            return RedirectToAction(nameof(Detail), new { id });
        }

        TempData["Sukses"] = "Transaksi ditolak. Kasir dapat mengubah dan mengajukan ulang.";
        return RedirectToAction(nameof(Index));
    }

    // ---------- Aju Kas (BR-24) ----------

    // cari (Tugas 12.3): nomor pengajuan, keperluan, atau nama pengaju
    public async Task<IActionResult> AjuKas(StatusApproval? status = StatusApproval.Pending, string? cari = null)
    {
        var query = _db.AjuKas
            .Include(a => a.Pembuat)
            .Where(a => status == null || a.Status == status);

        var daftar = status == StatusApproval.Pending
            ? await query.OrderBy(a => a.CreatedAt).ToListAsync()
            : await query.OrderByDescending(a => a.ApprovedAt ?? a.CreatedAt).ToListAsync();

        ViewBag.Status = status;
        ViewBag.Cari = cari;
        return View(daftar.Where(a => Cari.Cocok(cari, a.NomorPengajuan, a.Keterangan, a.Pembuat?.Name)).ToList());
    }

    public async Task<IActionResult> DetailAjuKas(long id)
    {
        var data = await AmbilAjuKasAsync(id);
        return data is null ? NotFound() : View(data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetujuiAjuKas(long id)
    {
        var hasil = await _service.SetujuiAjuKasAsync(id, IdLogin());
        if (hasil == HasilApproval.TidakDitemukan)
        {
            return NotFound();
        }

        if (hasil == HasilApproval.BukanPending)
        {
            TempData["Error"] = ApprovalService.PesanBukanPending;
            return RedirectToAction(nameof(DetailAjuKas), new { id });
        }

        var nomor = await _db.AjuKas.Where(a => a.Id == id).Select(a => a.NomorPengajuan).SingleAsync();
        TempData["Sukses"] = $"{nomor} disetujui. Kas keluar dicatat.";
        return RedirectToAction(nameof(AjuKas));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TolakAjuKas(long id, string? catatanReject)
    {
        if (string.IsNullOrWhiteSpace(catatanReject))
        {
            var data = await AmbilAjuKasAsync(id);
            if (data is null)
            {
                return NotFound();
            }

            ModelState.AddModelError("catatanReject", PesanCatatanWajib);
            return View("DetailAjuKas", data);
        }

        var hasil = await _service.TolakAjuKasAsync(id, catatanReject, IdLogin());
        if (hasil == HasilApproval.TidakDitemukan)
        {
            return NotFound();
        }

        if (hasil == HasilApproval.BukanPending)
        {
            TempData["Error"] = ApprovalService.PesanBukanPending;
            return RedirectToAction(nameof(DetailAjuKas), new { id });
        }

        TempData["Sukses"] = "Aju kas ditolak.";
        return RedirectToAction(nameof(AjuKas));
    }

    private Task<AjuKas?> AmbilAjuKasAsync(long id) =>
        _db.AjuKas
            .Include(a => a.Pembuat)
            .Include(a => a.Penyetuju)
            .Include(a => a.LapKas)
            .FirstOrDefaultAsync(a => a.Id == id);

    // Halaman ini wajib login sebagai Super Admin, jadi klaim NameIdentifier selalu ada
    private long IdLogin() => long.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private Task<JualMaterial?> AmbilAsync(long id) =>
        _db.JualMaterial
            .Include(j => j.Timbangan).ThenInclude(t => t!.Customer)
            .Include(j => j.Timbangan).ThenInclude(t => t!.Material)
            .Include(j => j.Timbangan).ThenInclude(t => t!.Transporter)
            .Include(j => j.Pembuat)
            .Include(j => j.Penyetuju)
            .Include(j => j.LapKas)
            .Include(j => j.Piutang)
            .FirstOrDefaultAsync(j => j.Id == id);
}
