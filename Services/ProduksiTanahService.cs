using Microsoft.EntityFrameworkCore;
using ProyekAkhir.Data;
using ProyekAkhir.Models.Entities;
using ProyekAkhir.Models.Enums;

namespace ProyekAkhir.Services;

// Simpan, ubah, hapus Produksi Tanah beserta mutasi stoknya (BR-05, BR-30, BR-31).
// Setiap perubahan dibungkus satu database transaction (NF-03).
public class ProduksiTanahService
{
    private readonly ApplicationDbContext _db;
    private readonly StokService _stok;

    public ProduksiTanahService(ApplicationDbContext db, StokService stok)
    {
        _db = db;
        _stok = stok;
    }

    // BR-05: tonase tidak boleh negatif (0 diterima). Kelas murni, tanpa database.
    public static List<ErrorIsian> Validasi(decimal tonase)
    {
        var error = new List<ErrorIsian>();
        if (tonase < 0)
        {
            error.Add(new("Tonase", "Tonase tidak boleh negatif."));
        }

        return error;
    }

    // data.Id == 0 berarti data baru
    public async Task SimpanAsync(ProduksiTanah data)
    {
        // Tugas 12.6: tonase = netto timbang, dihitung server
        data.Gross = PembulatanTonase.Bulatkan(data.Gross);
        data.Tara = PembulatanTonase.Bulatkan(data.Tara);
        data.Tonase = GrossTara.Netto(data.Gross, data.Tara);
        var materialTanahId = await _db.Materials
            .Where(m => m.Kategori == KategoriMaterial.Tanah)
            .Select(m => m.Id)
            .SingleAsync();

        await using var trx = await _db.Database.BeginTransactionAsync();

        if (data.Id == 0)
        {
            _db.ProduksiTanah.Add(data);
            await _db.SaveChangesAsync(); // agar Id terisi untuk sumber_id
        }
        else
        {
            // BR-31: mutasi lama dihapus lalu dibuat ulang
            await _stok.HapusMutasiAsync(SumberTipe.ProduksiTanah, data.Id);
        }

        _stok.TulisMutasi(new[] { MutasiBuilder.Satu(data.Tanggal, materialTanahId, ArahMutasi.Masuk, data.Tonase, SumberTipe.ProduksiTanah) }, data.Id);
        await _db.SaveChangesAsync();
        await trx.CommitAsync();
    }

    // BR-31: data dan mutasinya dihapus bersama
    public async Task HapusAsync(ProduksiTanah data)
    {
        await using var trx = await _db.Database.BeginTransactionAsync();

        await _stok.HapusMutasiAsync(SumberTipe.ProduksiTanah, data.Id);
        _db.ProduksiTanah.Remove(data);
        await _db.SaveChangesAsync();
        await trx.CommitAsync();
    }
}
