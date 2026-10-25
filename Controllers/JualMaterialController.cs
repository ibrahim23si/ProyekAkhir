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

// Proses tiket jual menjadi Jual Material dan ajukan approval (F-12, F-13), khusus Kasir.
// Aturan bisnis di JualMaterialValidator / JualMaterialService.
[Authorize(Roles = Roles.Kasir)]
public class JualMaterialController : Controller
{
    private const string PesanTiketTidakTersedia = "Tiket tidak tersedia: sudah diproses atau bukan tiket jual.";

    private readonly ApplicationDbContext _db;
    private readonly JualMaterialService _service;

    public JualMaterialController(ApplicationDbContext db, JualMaterialService service)
    {
        _db = db;
        _service = service;
    }

    // Tab status (kosong = semua)
    public async Task<IActionResult> Index(StatusApproval? status)
    {
        var daftar = await _db.JualMaterial
            .Include(j => j.Timbangan).ThenInclude(t => t!.Customer)
            .Include(j => j.Timbangan).ThenInclude(t => t!.Material)
            .Where(j => status == null || j.Status == status)
            .OrderByDescending(j => j.CreatedAt)
            .ToListAsync();

        ViewBag.Status = status;
        return View(daftar);
    }

    // BR-16: tiket jual yang belum diproses, yang terlama di atas
    public async Task<IActionResult> TiketTersedia()
    {
        var daftar = await _service.TiketTersedia()
            .OrderBy(t => t.Tanggal)
            .ThenBy(t => t.Id)
            .ToListAsync();
        return View(daftar);
    }

    public async Task<IActionResult> Detail(long id)
    {
        var data = await AmbilAsync(id);
        return data is null ? NotFound() : View(data);
    }

    [HttpGet]
    public async Task<IActionResult> Create(long timbanganId)
    {
        var tiket = await _service.AmbilTiketTersediaAsync(timbanganId);
        if (tiket is null)
        {
            TempData["Error"] = PesanTiketTidakTersedia;
            return RedirectToAction(nameof(TiketTersedia));
        }

        return View("Form", new JualMaterialFormViewModel { TimbanganId = tiket.Id, Tiket = tiket });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(long timbanganId, JualMaterialFormViewModel model)
    {
        var tiket = await _service.AmbilTiketTersediaAsync(timbanganId);
        if (tiket is null)
        {
            TempData["Error"] = PesanTiketTidakTersedia;
            return RedirectToAction(nameof(TiketTersedia));
        }

        model.TimbanganId = tiket.Id;
        model.Tiket = tiket;
        Validasi(model, tiket.Netto);
        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        var data = new JualMaterial
        {
            HargaSatuan = model.HargaSatuan!.Value,
            MetodeBayar = model.MetodeBayar!.Value,
            TanggalJatuhTempo = model.TanggalJatuhTempo,
        };
        if (await _service.SimpanBaruAsync(data, tiket) == HasilSimpanJual.TiketTidakTersedia)
        {
            TempData["Error"] = PesanTiketTidakTersedia;
            return RedirectToAction(nameof(TiketTersedia));
        }

        TempData["Sukses"] = $"Jual Material {data.NomorTransaksi} sebesar {Format.Rupiah(data.TotalHarga)} diajukan untuk approval.";
        return RedirectToAction(nameof(Detail), new { id = data.Id });
    }

    // Aturan BR-17 hanya dicek jika isian dasar sudah lengkap
    private void Validasi(JualMaterialFormViewModel model, decimal netto)
    {
        if (model.HargaSatuan is null || model.MetodeBayar is null)
        {
            return;
        }

        var input = new InputJualMaterial(model.HargaSatuan.Value, model.MetodeBayar.Value, model.TanggalJatuhTempo);
        foreach (var e in JualMaterialValidator.Validasi(netto, input))
        {
            ModelState.AddModelError(e.Field, e.Pesan);
        }
    }

    private Task<JualMaterial?> AmbilAsync(long id) =>
        _db.JualMaterial
            .Include(j => j.Timbangan).ThenInclude(t => t!.Customer)
            .Include(j => j.Timbangan).ThenInclude(t => t!.Material)
            .Include(j => j.Timbangan).ThenInclude(t => t!.Transporter)
            .Include(j => j.Pembuat)
            .Include(j => j.Penyetuju)
            .FirstOrDefaultAsync(j => j.Id == id);
}
