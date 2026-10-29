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

// Kelola Terima Raw dan hasil olahan (F-05, F-06, Lampiran A), khusus Admin Operasional.
// Validasi final di server (TerimaRawValidator); JavaScript hanya membantu total berjalan.
[Authorize(Roles = Roles.AdminOperasional)]
public class TerimaRawController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly TerimaRawService _service;

    public TerimaRawController(ApplicationDbContext db, TerimaRawService service)
    {
        _db = db;
        _service = service;
    }

    // Filter tanggal; periode default bulan berjalan
    public async Task<IActionResult> Index(DateOnly? dari, DateOnly? sampai)
    {
        var hariIni = Format.HariIniJakarta();
        var awal = dari ?? new DateOnly(hariIni.Year, hariIni.Month, 1);
        var akhir = sampai ?? hariIni;

        var daftar = await _db.TerimaRaw
            .Include(t => t.Detail).ThenInclude(d => d.Material)
            .Where(t => t.Tanggal >= awal && t.Tanggal <= akhir)
            .OrderByDescending(t => t.Tanggal)
            .ThenByDescending(t => t.Id)
            .ToListAsync();

        ViewBag.Dari = awal;
        ViewBag.Sampai = akhir;
        return View(daftar);
    }

    public async Task<IActionResult> Detail(long id)
    {
        var data = await AmbilAsync(id);
        return data is null ? NotFound() : View(data);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new TerimaRawFormViewModel { Tanggal = Format.HariIniJakarta() };
        model.Detail.Add(new BarisDetailViewModel());
        return await TampilkanFormAsync(model, Array.Empty<long>());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TerimaRawFormViewModel model)
    {
        var baris = await ValidasiAsync(model, Array.Empty<long>());
        if (!ModelState.IsValid)
        {
            return await TampilkanFormAsync(model, Array.Empty<long>());
        }

        var header = new TerimaRaw();
        Salin(model, header);
        await _service.SimpanAsync(header, baris);

        TempData["Sukses"] = $"Terima Raw {Format.Tanggal(header.Tanggal)} sebesar {Format.Angka(header.TonaseRaw)} ton berhasil disimpan.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(long id)
    {
        var data = await AmbilAsync(id);
        if (data is null)
        {
            return NotFound();
        }

        var model = new TerimaRawFormViewModel
        {
            Id = data.Id,
            Tanggal = data.Tanggal,
            TonaseRaw = data.TonaseRaw, // hanya tampilan; dihitung ulang saat simpan
            Keterangan = data.Keterangan,
            Detail = data.Detail.Select(d => new BarisDetailViewModel { MaterialId = d.MaterialId, Gross = d.Gross, Tara = d.Tara }).ToList(),
        };
        return await TampilkanFormAsync(model, MaterialLama(data));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(long id, TerimaRawFormViewModel model)
    {
        var data = await AmbilAsync(id);
        if (data is null)
        {
            return NotFound();
        }

        model.Id = id;
        var lama = MaterialLama(data);
        var baris = await ValidasiAsync(model, lama);
        if (!ModelState.IsValid)
        {
            return await TampilkanFormAsync(model, lama);
        }

        Salin(model, data);
        await _service.SimpanAsync(data, baris);

        TempData["Sukses"] = $"Terima Raw {Format.Tanggal(data.Tanggal)} berhasil diubah.";
        return RedirectToAction(nameof(Index));
    }

    // Halaman konfirmasi hapus (tanpa confirm() JavaScript)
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
        var data = await AmbilAsync(id);
        if (data is null)
        {
            return NotFound();
        }

        await _service.HapusAsync(data);

        TempData["Sukses"] = $"Terima Raw {Format.Tanggal(data.Tanggal)} sebesar {Format.Angka(data.TonaseRaw)} ton berhasil dihapus.";
        return RedirectToAction(nameof(Index));
    }

    // Baris kosong diabaikan; baris yang terisi sebagian diberi pesan per nomor baris.
    // Aturan BR-06/BR-07 diperiksa TerimaRawService (TerimaRawValidator).
    private async Task<List<BarisDetail>> ValidasiAsync(TerimaRawFormViewModel model, IReadOnlyCollection<long> materialLama)
    {
        var isian = new List<(long MaterialId, decimal Gross, decimal Tara)>();
        for (var i = 0; i < model.Detail.Count; i++)
        {
            var b = model.Detail[i];
            if (b.Kosong)
            {
                continue;
            }

            if (b.MaterialId is null)
            {
                ModelState.AddModelError(string.Empty, $"Baris {i + 1}: material wajib dipilih.");
            }

            if (b.Gross is null)
            {
                ModelState.AddModelError(string.Empty, $"Baris {i + 1}: gross wajib diisi.");
            }

            if (b.Tara is null)
            {
                ModelState.AddModelError(string.Empty, $"Baris {i + 1}: tara wajib diisi.");
            }

            if (b.Gross is decimal gross && b.Tara is decimal tara)
            {
                foreach (var e in GrossTara.ValidasiBaris(i + 1, gross, tara))
                {
                    ModelState.AddModelError(string.Empty, e);
                }

                if (b.MaterialId is long materialId)
                {
                    isian.Add((materialId, gross, tara));
                }
            }
        }

        // Jumlah Raw = total netto hasil olahan, tidak diketik (Tugas 12.7)
        model.TonaseRaw = isian.Sum(x => GrossTara.Netto(x.Gross, x.Tara));
        if (!ModelState.IsValid)
        {
            return new List<BarisDetail>();
        }

        var (error, baris) = await _service.ValidasiAsync(model.TonaseRaw.Value, isian, materialLama);
        foreach (var e in error)
        {
            // Pesan jumlah Raw ditempel di bawah isiannya; sisanya di ringkasan atas form
            ModelState.AddModelError(e == TerimaRawValidator.PesanTonaseRaw ? nameof(model.TonaseRaw) : string.Empty, e);
        }

        return baris;
    }

    private Task<TerimaRaw?> AmbilAsync(long id) =>
        _db.TerimaRaw
            .Include(t => t.Detail).ThenInclude(d => d.Material)
            .FirstOrDefaultAsync(t => t.Id == id);

    private static long[] MaterialLama(TerimaRaw data) => data.Detail.Select(d => d.MaterialId).ToArray();

    private static void Salin(TerimaRawFormViewModel model, TerimaRaw header)
    {
        header.Tanggal = model.Tanggal!.Value;
        header.TonaseRaw = model.TonaseRaw!.Value;
        header.Keterangan = MitraFormViewModel.Rapikan(model.Keterangan);
    }

    // Pilihan: material olahan yang aktif, ditambah material lama transaksi ini
    private async Task<IActionResult> TampilkanFormAsync(TerimaRawFormViewModel model, IReadOnlyCollection<long> materialLama)
    {
        if (model.Detail.Count == 0)
        {
            model.Detail.Add(new BarisDetailViewModel());
        }

        var materials = await _db.Materials
            .Where(m => m.Kategori == KategoriMaterial.Olahan && (m.IsActive || materialLama.Contains(m.Id)))
            .OrderBy(m => m.Kode)
            .ToListAsync();

        ViewBag.PilihanMaterial = materials
            .Select(m => new SelectListItem(m.IsActive ? $"{m.Kode} – {m.Nama}" : $"{m.Kode} – {m.Nama} (nonaktif)", m.Id.ToString()))
            .ToList();
        return View("Form", model);
    }
}
