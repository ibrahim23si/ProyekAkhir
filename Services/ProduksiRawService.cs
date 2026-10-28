using Microsoft.EntityFrameworkCore;
using ProyekAkhir.Data;
using ProyekAkhir.Models.Entities;
using ProyekAkhir.Models.Enums;

namespace ProyekAkhir.Services;

// Simpan, ubah, hapus Produksi Raw beserta mutasi stoknya (BR-04, BR-30, BR-31).
// Setiap perubahan dibungkus satu database transaction (NF-03).
public class ProduksiRawService
{
    private readonly ApplicationDbContext _db;
    private readonly StokService _stok;

    public ProduksiRawService(ApplicationDbContext db, StokService stok)
    {
        _db = db;
        _stok = stok;
    }

    // Validasi lengkap: aturan murni + pemeriksaan supplier di database.
    // supplierLamaId: supplier yang sudah tersimpan (boleh tetap dipakai walau kini nonaktif).
    public async Task<List<ErrorIsian>> ValidasiAsync(InputProduksiRaw input, long? supplierLamaId)
    {
        var error = ProduksiRawValidator.Validasi(input);

        if (input.Sumber == SumberRaw.Supplier && input.SupplierId is long supplierId)
        {
            var supplier = await _db.Suppliers.FindAsync(supplierId);
            if (supplier is null || (!supplier.IsActive && supplierId != supplierLamaId))
            {
                error.Add(new("SupplierId", "Supplier tidak ditemukan atau sudah nonaktif."));
            }
        }

        return error;
    }

    // Mengisi kolom hasil hitung lalu menyimpan header + mutasi dalam satu transaction.
    // data.Id == 0 berarti data baru.
    public async Task SimpanAsync(ProduksiRaw data)
    {
        // Tugas 12.6: tonase = netto timbang, dihitung server
        data.Gross = PembulatanTonase.Bulatkan(data.Gross);
        data.Tara = PembulatanTonase.Bulatkan(data.Tara);
        data.Tonase = GrossTara.Netto(data.Gross, data.Tara);

        if (data.Sumber == SumberRaw.Tambang)
        {
            // BR-03
            var (totalJam, produktivitas) = ProduksiRawValidator.Hitung(data.Tonase, data.JamMulai!.Value, data.JamSelesai!.Value);
            data.SupplierId = null;
            data.TotalJam = totalJam;
            data.ProduktivitasPerJam = produktivitas;
        }
        else
        {
            // BR-02: jam boleh kosong, produktivitas tidak dihitung
            data.JamMulai = null;
            data.JamSelesai = null;
            data.TotalJam = null;
            data.ProduktivitasPerJam = null;
        }

        var materialRawId = await MaterialRawIdAsync();

        await using var trx = await _db.Database.BeginTransactionAsync();

        if (data.Id == 0)
        {
            _db.ProduksiRaw.Add(data);
            await _db.SaveChangesAsync(); // agar Id terisi untuk sumber_id
        }
        else
        {
            // BR-31: mutasi lama dihapus lalu dibuat ulang
            await _stok.HapusMutasiAsync(SumberTipe.ProduksiRaw, data.Id);
        }

        _stok.TulisMutasi(new[] { MutasiBuilder.Satu(data.Tanggal, materialRawId, ArahMutasi.Masuk, data.Tonase, SumberTipe.ProduksiRaw) }, data.Id);
        await _db.SaveChangesAsync();
        await trx.CommitAsync();
    }

    // BR-31: data dan mutasinya dihapus bersama
    public async Task HapusAsync(ProduksiRaw data)
    {
        await using var trx = await _db.Database.BeginTransactionAsync();

        await _stok.HapusMutasiAsync(SumberTipe.ProduksiRaw, data.Id);
        _db.ProduksiRaw.Remove(data);
        await _db.SaveChangesAsync();
        await trx.CommitAsync();
    }

    // Material Raw dikunci satu-satunya (keputusan Baim, tugas 3.1)
    private async Task<long> MaterialRawIdAsync() =>
        await _db.Materials.Where(m => m.Kategori == KategoriMaterial.Raw).Select(m => m.Id).SingleAsync();
}
