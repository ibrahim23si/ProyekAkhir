using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProyekAkhir.Data;
using ProyekAkhir.Helpers;
using ProyekAkhir.Models.Enums;
using ProyekAkhir.Services;
using ProyekAkhir.ViewModels;

namespace ProyekAkhir.Controllers;

// Saldo Main Stok dan Sub Stok (semua role), riwayat mutasi (semua role),
// dan saldo awal (khusus Admin Operasional). Semua angka berasal dari StokService (BR-30).
public class StokController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly StokService _stok;

    public StokController(ApplicationDbContext db, StokService stok)
    {
        _db = db;
        _stok = stok;
    }

    // cari: kode, nama, atau kategori material (Tugas 12.3)
    public async Task<IActionResult> Index(string? cari)
    {
        ViewBag.Cari = cari;
        return View((await _stok.HitungSaldoAsync())
            .Where(s => Cari.Cocok(cari, s.Material.Kode, s.Material.Nama, Label.Kategori(s.Material.Kategori)))
            .ToList());
    }

    // Riwayat mutasi satu material; periode default bulan berjalan (Asia/Jakarta)
    public async Task<IActionResult> Mutasi(long? materialId, DateOnly? dari, DateOnly? sampai)
    {
        var hariIni = Format.HariIniJakarta();
        var awal = dari ?? new DateOnly(hariIni.Year, hariIni.Month, 1);
        var akhir = sampai ?? hariIni;

        ViewBag.PilihanMaterial = await PilihanMaterialAsync(hanyaAktif: false, materialId);
        ViewBag.Dari = awal;
        ViewBag.Sampai = akhir;
        ViewBag.MaterialId = materialId;

        if (materialId is null)
        {
            return View(null);
        }

        if (akhir < awal)
        {
            ViewBag.Error = "Tanggal akhir tidak boleh sebelum tanggal awal.";
            return View(null);
        }

        var material = await _db.Materials.FindAsync(materialId);
        if (material is null)
        {
            return NotFound();
        }

        ViewBag.Material = material;
        return View(await _stok.RiwayatMutasiAsync(material.Id, awal, akhir));
    }

    // ---------- Saldo awal (khusus Admin Operasional) ----------

    [Authorize(Roles = Roles.AdminOperasional)]
    public async Task<IActionResult> SaldoAwal()
    {
        var daftar = (await _stok.DaftarSaldoAwalAsync())
            .OrderBy(m => m.Material!.Kelompok)
            .ThenBy(m => m.Material!.Kategori)
            .ThenBy(m => m.Material!.Kode)
            .ToList();
        return View(daftar);
    }

    // materialId terisi = ubah saldo awal material itu (atau tambah untuk material tersebut)
    [HttpGet]
    [Authorize(Roles = Roles.AdminOperasional)]
    public async Task<IActionResult> SaldoAwalForm(long? materialId)
    {
        var model = new SaldoAwalFormViewModel { MaterialId = materialId, Tanggal = Format.HariIniJakarta() };

        if (materialId.HasValue)
        {
            var ada = await _stok.SaldoAwalMaterialAsync(materialId.Value);
            if (ada is not null)
            {
                model.IsUbah = true;
                model.Tanggal = ada.Tanggal;
                model.Tonase = ada.Tonase;
            }
        }

        return await TampilkanFormAsync(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.AdminOperasional)]
    public async Task<IActionResult> SaldoAwalForm(SaldoAwalFormViewModel model)
    {
        var material = model.MaterialId.HasValue ? await _db.Materials.FindAsync(model.MaterialId.Value) : null;
        if (model.MaterialId.HasValue && material is null)
        {
            ModelState.AddModelError(nameof(model.MaterialId), "Material tidak ditemukan.");
        }
        else if (material?.Kelompok == KelompokMaterial.NonStok)
        {
            // BR-34
            ModelState.AddModelError(nameof(model.MaterialId), $"{material.Nama} tidak termasuk stok sehingga tidak memiliki saldo awal.");
        }

        // Satu saldo awal per material: material yang sudah punya saldo awal diubah, bukan ditambah
        var sudahAda = material is not null && await _stok.SaldoAwalMaterialAsync(material.Id) is not null;
        if (!model.IsUbah && sudahAda)
        {
            ModelState.AddModelError(nameof(model.MaterialId), "Material ini sudah memiliki saldo awal. Gunakan tombol Ubah.");
        }

        if (!ModelState.IsValid)
        {
            return await TampilkanFormAsync(model);
        }

        await _stok.SimpanSaldoAwalAsync(material!.Id, model.Tanggal!.Value, model.Tonase!.Value);

        TempData["Sukses"] = $"Saldo awal {material.Kode} berhasil disimpan.";
        return RedirectToAction(nameof(SaldoAwal));
    }

    // Halaman konfirmasi hapus (tanpa confirm() JavaScript)
    [HttpGet]
    [Authorize(Roles = Roles.AdminOperasional)]
    public async Task<IActionResult> HapusSaldoAwal(long materialId)
    {
        var saldoAwal = await _stok.SaldoAwalMaterialAsync(materialId);
        return saldoAwal is null ? NotFound() : View(saldoAwal);
    }

    [HttpPost, ActionName("HapusSaldoAwal")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.AdminOperasional)]
    public async Task<IActionResult> HapusSaldoAwalConfirmed(long materialId)
    {
        var saldoAwal = await _stok.SaldoAwalMaterialAsync(materialId);
        if (saldoAwal is null)
        {
            return NotFound();
        }

        await _stok.HapusSaldoAwalAsync(materialId);

        TempData["Sukses"] = $"Saldo awal {saldoAwal.Material!.Kode} berhasil dihapus.";
        return RedirectToAction(nameof(SaldoAwal));
    }

    private async Task<IActionResult> TampilkanFormAsync(SaldoAwalFormViewModel model)
    {
        // Mode ubah: material dikunci. Mode tambah: hanya material aktif.
        ViewBag.PilihanMaterial = await PilihanMaterialAsync(hanyaAktif: !model.IsUbah, model.MaterialId);
        return View("SaldoAwalForm", model);
    }

    // Hanya material Main/Sub; Batu Kotor (non_stok) tidak punya stok (BR-32, BR-34)
    private async Task<List<SelectListItem>> PilihanMaterialAsync(bool hanyaAktif, long? terpilih)
    {
        var materials = await _db.Materials
            .Where(m => m.Kelompok != KelompokMaterial.NonStok)
            .Where(m => !hanyaAktif || m.IsActive)
            .ToListAsync();

        return materials
            .OrderBy(m => m.Kelompok)
            .ThenBy(m => m.Kategori)
            .ThenBy(m => m.Kode)
            .Select(m => new SelectListItem($"{m.Kode} – {m.Nama}", m.Id.ToString(), m.Id == terpilih))
            .ToList();
    }
}
