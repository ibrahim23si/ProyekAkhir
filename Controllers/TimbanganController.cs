using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProyekAkhir.Data;
using ProyekAkhir.Helpers;
using ProyekAkhir.Models.Entities;
using ProyekAkhir.Models.Enums;
using ProyekAkhir.Services;
using ProyekAkhir.ViewModels;

namespace ProyekAkhir.Controllers;

// Kelola tiket Timbangan dan material keluar (F-09 s.d. F-11), khusus Admin Operasional.
// Aturan bisnis di TiketValidator / TimbanganService; netto via JS hanya tampilan.
[Authorize(Roles = Roles.AdminOperasional)]
public class TimbanganController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly TimbanganService _service;

    public TimbanganController(ApplicationDbContext db, TimbanganService service)
    {
        _db = db;
        _service = service;
    }

    // Tab jenis keluar (kosong = semua) dan filter tanggal; periode default bulan berjalan
    public async Task<IActionResult> Index(JenisKeluar? jenis, DateOnly? dari, DateOnly? sampai)
    {
        var hariIni = Format.HariIniJakarta();
        var awal = dari ?? new DateOnly(hariIni.Year, hariIni.Month, 1);
        var akhir = sampai ?? hariIni;

        var daftar = await _db.Timbangan
            .Include(t => t.Material)
            .Include(t => t.Customer)
            .Include(t => t.Transporter)
            .Include(t => t.JualMaterial)
            .Where(t => t.Tanggal >= awal && t.Tanggal <= akhir)
            .Where(t => jenis == null || t.JenisKeluar == jenis)
            .OrderByDescending(t => t.Tanggal)
            .ThenByDescending(t => t.Id)
            .ToListAsync();

        ViewBag.Jenis = jenis;
        ViewBag.Dari = awal;
        ViewBag.Sampai = akhir;
        return View(daftar);
    }

    public async Task<IActionResult> Detail(long id)
    {
        var data = await AmbilAsync(id);
        return data is null ? NotFound() : View(data);
    }

    // Jenis dari tab yang sedang dibuka menjadi pilihan awal
    [HttpGet]
    public async Task<IActionResult> Create(JenisKeluar? jenis)
    {
        var model = new TimbanganFormViewModel { Tanggal = Format.HariIniJakarta(), JenisKeluar = jenis ?? JenisKeluar.Jual };
        return await TampilkanFormAsync(model, null);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TimbanganFormViewModel model)
    {
        await ValidasiAsync(model, null);
        if (!ModelState.IsValid)
        {
            return await TampilkanFormAsync(model, null);
        }

        var data = new Timbangan();
        Salin(model, data);
        if (!await _service.SimpanAsync(data))
        {
            // Hampir tidak mungkin dengan sequence; tetap dijaga unique index (BR-13)
            ModelState.AddModelError(string.Empty, TiketValidator.PesanTiketGanda + " Silakan simpan ulang.");
            return await TampilkanFormAsync(model, null);
        }

        TempData["Sukses"] = $"Tiket {data.NomorTiket} ({Label.JenisKeluar(data.JenisKeluar)}) netto {Format.Angka(data.Netto)} ton berhasil disimpan.";
        return RedirectToAction(nameof(Index), new { jenis = data.JenisKeluar });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(long id)
    {
        var data = await _db.Timbangan.FindAsync(id);
        if (data is null)
        {
            return NotFound();
        }

        var model = new TimbanganFormViewModel
        {
            Id = data.Id,
            NomorTiket = data.NomorTiket,
            Tanggal = data.Tanggal,
            Nopol = data.Nopol,
            TransporterId = data.TransporterId,
            CustomerId = data.CustomerId,
            MaterialId = data.MaterialId,
            Gross = data.Gross,
            Tara = data.Tara,
            JenisKeluar = data.JenisKeluar,
            Keterangan = data.Keterangan,
        };
        return await TampilkanFormAsync(model, data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(long id, TimbanganFormViewModel model)
    {
        var data = await _db.Timbangan.FindAsync(id);
        if (data is null)
        {
            return NotFound();
        }

        model.Id = id;
        await ValidasiAsync(model, data);
        if (!ModelState.IsValid)
        {
            return await TampilkanFormAsync(model, data);
        }

        Salin(model, data);
        if (!await _service.SimpanAsync(data))
        {
            // Hampir tidak mungkin dengan sequence; tetap dijaga unique index (BR-13)
            ModelState.AddModelError(string.Empty, TiketValidator.PesanTiketGanda + " Silakan simpan ulang.");
            return await TampilkanFormAsync(model, data);
        }

        TempData["Sukses"] = $"Tiket {data.NomorTiket} berhasil diubah.";
        return RedirectToAction(nameof(Index), new { jenis = data.JenisKeluar });
    }

    // Halaman konfirmasi hapus (tanpa confirm() JavaScript); tiket yang sudah diproses Kasir hanya ditampilkan
    [HttpGet]
    public async Task<IActionResult> Delete(long id)
    {
        var data = await AmbilAsync(id);
        return data is null ? NotFound() : View(data);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(long id)
    {
        var data = await _db.Timbangan.FindAsync(id);
        if (data is null)
        {
            return NotFound();
        }

        // BR-14
        if (await _service.SudahDiprosesAsync(id))
        {
            TempData["Error"] = TimbanganService.PesanTidakBisaDihapus;
            return RedirectToAction(nameof(Index), new { jenis = data.JenisKeluar });
        }

        await _service.HapusAsync(data);

        TempData["Sukses"] = $"Tiket {data.NomorTiket} berhasil dihapus.";
        return RedirectToAction(nameof(Index), new { jenis = data.JenisKeluar });
    }

    // Aturan tambahan hanya dicek jika isian dasar sudah lengkap
    private async Task ValidasiAsync(TimbanganFormViewModel model, Timbangan? lama)
    {
        if (model.MaterialId is null || model.Gross is null || model.Tara is null || model.JenisKeluar is null)
        {
            return;
        }

        var input = new InputTimbangan(model.JenisKeluar.Value, model.CustomerId, model.Gross.Value, model.Tara.Value);
        foreach (var e in await _service.ValidasiAsync(model.MaterialId.Value, model.TransporterId, input, lama))
        {
            ModelState.AddModelError(e.Field, e.Pesan);
        }
    }

    private Task<Timbangan?> AmbilAsync(long id) =>
        _db.Timbangan
            .Include(t => t.Material)
            .Include(t => t.Customer)
            .Include(t => t.Transporter)
            .Include(t => t.JualMaterial)
            .FirstOrDefaultAsync(t => t.Id == id);

    // Nomor tiket tidak disalin dari isian: dibuat sistem saat tambah dan tetap saat ubah (Tugas 12.5).
    // Nopol dirapikan TimbanganService.SimpanAsync.
    private static void Salin(TimbanganFormViewModel model, Timbangan data)
    {
        data.Tanggal = model.Tanggal!.Value;
        data.Nopol = model.Nopol!;
        data.TransporterId = model.TransporterId;
        data.CustomerId = model.CustomerId;
        data.MaterialId = model.MaterialId!.Value;
        data.Gross = model.Gross!.Value;
        data.Tara = model.Tara!.Value;
        data.JenisKeluar = model.JenisKeluar!.Value;
        data.Keterangan = MitraFormViewModel.Rapikan(model.Keterangan);
    }

    // Pilihan master: yang aktif, ditambah yang sudah dipakai tiket ini (walau kini nonaktif)
    private async Task<IActionResult> TampilkanFormAsync(TimbanganFormViewModel model, Timbangan? lama)
    {
        model.Terkunci = lama is not null && await _service.SudahDiprosesAsync(lama.Id);
        model.NomorTiket = lama?.NomorTiket;

        var materialLama = lama?.MaterialId;
        var customerLama = lama?.CustomerId;
        var transporterLama = lama?.TransporterId;

        var materials = await _db.Materials
            .Where(m => m.IsActive || m.Id == materialLama)
            .OrderBy(m => m.Kelompok).ThenBy(m => m.Kode)
            .ToListAsync();
        var customers = await _db.Customers
            .Where(c => c.IsActive || c.Id == customerLama)
            .OrderBy(c => c.Nama)
            .ToListAsync();
        var transporters = await _db.Transporters
            .Where(t => t.IsActive || t.Id == transporterLama)
            .OrderBy(t => t.Nama)
            .ToListAsync();

        static string Nama(string nama, bool aktif) => aktif ? nama : $"{nama} (nonaktif)";
        ViewBag.PilihanMaterial = materials.Select(m => new SelectListItem(Nama($"{m.Kode} – {m.Nama}", m.IsActive), m.Id.ToString())).ToList();
        ViewBag.PilihanCustomer = customers.Select(c => new SelectListItem(Nama(c.Nama, c.IsActive), c.Id.ToString())).ToList();
        ViewBag.PilihanTransporter = transporters.Select(t => new SelectListItem(Nama(t.Nama, t.IsActive), t.Id.ToString())).ToList();
        return View("Form", model);
    }
}
