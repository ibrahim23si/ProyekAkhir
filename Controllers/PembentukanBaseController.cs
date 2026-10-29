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

// Kelola Pembentukan Base (F-07): material olahan + Tanah menjadi Base A/B, khusus Admin Operasional.
// Validasi final di server (PembentukanBaseValidator); JavaScript hanya membantu total berjalan.
[Authorize(Roles = Roles.AdminOperasional)]
public class PembentukanBaseController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly PembentukanBaseService _service;

    public PembentukanBaseController(ApplicationDbContext db, PembentukanBaseService service)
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

        var daftar = await _db.PembentukanBase
            .Include(p => p.MaterialBase)
            .Include(p => p.Detail).ThenInclude(d => d.Material)
            .Where(p => p.Tanggal >= awal && p.Tanggal <= akhir)
            .OrderByDescending(p => p.Tanggal)
            .ThenByDescending(p => p.Id)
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
        var model = new PembentukanBaseFormViewModel { Tanggal = Format.HariIniJakarta() };
        // Dua baris awal karena bahan minimal satu Tanah dan satu olahan (BR-09)
        model.Detail.Add(new BarisDetailViewModel());
        model.Detail.Add(new BarisDetailViewModel());
        return await TampilkanFormAsync(model, Array.Empty<long>());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PembentukanBaseFormViewModel model)
    {
        var (kategoriProduk, baris) = await ValidasiAsync(model, Array.Empty<long>());
        if (!ModelState.IsValid)
        {
            return await TampilkanFormAsync(model, Array.Empty<long>());
        }

        var header = new PembentukanBase();
        Salin(model, header);
        await _service.SimpanAsync(header, kategoriProduk, baris);

        TempData["Sukses"] = $"Pembentukan Base {Format.Tanggal(header.Tanggal)} sebesar {Format.Angka(header.TonaseHasil)} ton berhasil disimpan.";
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

        var model = new PembentukanBaseFormViewModel
        {
            Id = data.Id,
            Tanggal = data.Tanggal,
            MaterialBaseId = data.MaterialBaseId,
            TonaseHasil = data.TonaseHasil, // hanya tampilan; dihitung ulang saat simpan
            Keterangan = data.Keterangan,
            Detail = data.Detail.Select(d => new BarisDetailViewModel { MaterialId = d.MaterialId, Gross = d.Gross, Tara = d.Tara }).ToList(),
        };
        return await TampilkanFormAsync(model, MaterialLama(data));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(long id, PembentukanBaseFormViewModel model)
    {
        var data = await AmbilAsync(id);
        if (data is null)
        {
            return NotFound();
        }

        model.Id = id;
        var lama = MaterialLama(data);
        var (kategoriProduk, baris) = await ValidasiAsync(model, lama);
        if (!ModelState.IsValid)
        {
            return await TampilkanFormAsync(model, lama);
        }

        Salin(model, data);
        await _service.SimpanAsync(data, kategoriProduk, baris);

        TempData["Sukses"] = $"Pembentukan Base {Format.Tanggal(data.Tanggal)} berhasil diubah.";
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

        TempData["Sukses"] = $"Pembentukan Base {Format.Tanggal(data.Tanggal)} sebesar {Format.Angka(data.TonaseHasil)} ton berhasil dihapus.";
        return RedirectToAction(nameof(Index));
    }

    // Baris kosong diabaikan; baris yang terisi sebagian diberi pesan per nomor baris.
    // Aturan BR-08 s.d. BR-10 diperiksa PembentukanBaseService (PembentukanBaseValidator).
    private async Task<(KategoriMaterial KategoriProduk, List<BarisDetail> Baris)> ValidasiAsync(
        PembentukanBaseFormViewModel model, IReadOnlyCollection<long> materialLama)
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

        // Jumlah produk akhir = total netto bahan, tidak diketik (Tugas 12.7)
        model.TonaseHasil = isian.Sum(x => GrossTara.Netto(x.Gross, x.Tara));
        if (model.MaterialBaseId is null || !ModelState.IsValid)
        {
            return (KategoriMaterial.Base, new List<BarisDetail>());
        }

        var (error, kategoriProduk, baris) = await _service.ValidasiAsync(model.MaterialBaseId.Value, model.TonaseHasil.Value, isian, materialLama);
        foreach (var e in error)
        {
            // Pesan jumlah produk akhir ditempel di bawah isiannya; sisanya di ringkasan atas form
            ModelState.AddModelError(e == PembentukanBaseValidator.PesanTonaseHasil ? nameof(model.TonaseHasil) : string.Empty, e);
        }

        return (kategoriProduk, baris);
    }

    private Task<PembentukanBase?> AmbilAsync(long id) =>
        _db.PembentukanBase
            .Include(p => p.MaterialBase)
            .Include(p => p.Detail).ThenInclude(d => d.Material)
            .FirstOrDefaultAsync(p => p.Id == id);

    private static long[] MaterialLama(PembentukanBase data) =>
        data.Detail.Select(d => d.MaterialId).Append(data.MaterialBaseId).ToArray();

    private static void Salin(PembentukanBaseFormViewModel model, PembentukanBase header)
    {
        header.Tanggal = model.Tanggal!.Value;
        header.MaterialBaseId = model.MaterialBaseId!.Value;
        header.TonaseHasil = model.TonaseHasil!.Value;
        header.Keterangan = MitraFormViewModel.Rapikan(model.Keterangan);
    }

    // Pilihan produk: material base aktif; pilihan bahan: Tanah dan olahan aktif.
    // Keduanya ditambah material lama transaksi ini walau kini nonaktif.
    private async Task<IActionResult> TampilkanFormAsync(PembentukanBaseFormViewModel model, IReadOnlyCollection<long> materialLama)
    {
        if (model.Detail.Count == 0)
        {
            model.Detail.Add(new BarisDetailViewModel());
        }

        var materials = await _db.Materials
            .Where(m => (m.Kategori == KategoriMaterial.Base || m.Kategori == KategoriMaterial.Tanah || m.Kategori == KategoriMaterial.Olahan)
                && (m.IsActive || materialLama.Contains(m.Id)))
            .OrderBy(m => m.Kategori).ThenBy(m => m.Kode)
            .ToListAsync();

        SelectListItem Item(Material m) =>
            new(m.IsActive ? $"{m.Kode} – {m.Nama}" : $"{m.Kode} – {m.Nama} (nonaktif)", m.Id.ToString());

        ViewBag.PilihanProduk = materials.Where(m => m.Kategori == KategoriMaterial.Base).Select(Item).ToList();
        ViewBag.PilihanMaterial = materials.Where(m => m.Kategori != KategoriMaterial.Base).Select(Item).ToList();
        return View("Form", model);
    }
}
