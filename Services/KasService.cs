using Microsoft.EntityFrameworkCore;
using ProyekAkhir.Data;
using ProyekAkhir.Models.Entities;
using ProyekAkhir.Models.Enums;

namespace ProyekAkhir.Services;

// Satu baris laporan kas dengan saldo setelah baris tersebut
public record BarisKas(LapKas Data, decimal Saldo);

// Laporan kas dan transaksi kas manual (BR-26).
// Baris dari Jual Material / Aju Kas hanya dibuat lewat approval dan hanya bisa dilihat.
public class KasService
{
    public const string PesanOtomatis = "Transaksi kas dari Jual Material atau Aju Kas hanya dapat dilihat.";

    // Batas NUMERIC(15,2) kolom nominal
    private const decimal NominalMaksimal = 9_999_999_999_999.99m;

    private readonly ApplicationDbContext _db;

    public KasService(ApplicationDbContext db)
    {
        _db = db;
    }

    // ---------- Kelas murni ----------

    // BR-26: hanya baris manual (kedua FK kosong) yang boleh diubah/dihapus
    public static bool Manual(LapKas data) => data.JualMaterialId is null && data.AjuKasId is null;

    public static decimal Arah(LapKas data) => data.Jenis == JenisKas.Debit ? data.Nominal : -data.Nominal;

    // Saldo berjalan: saldo awal ditambah debit, dikurangi kredit, berurutan sesuai daftar
    public static List<BarisKas> SaldoBerjalan(decimal saldoAwal, IEnumerable<LapKas> baris)
    {
        var saldo = saldoAwal;
        var hasil = new List<BarisKas>();
        foreach (var b in baris)
        {
            saldo += Arah(b);
            hasil.Add(new BarisKas(b, saldo));
        }

        return hasil;
    }

    public static List<ErrorIsian> Validasi(decimal nominal)
    {
        var error = new List<ErrorIsian>();
        if (nominal <= 0)
        {
            error.Add(new("Nominal", "Nominal harus lebih dari 0."));
        }
        else if (nominal > NominalMaksimal)
        {
            error.Add(new("Nominal", "Nominal maksimal 9.999.999.999.999,99."));
        }

        return error;
    }

    // ---------- Database ----------

    // Saldo = Σ debit − Σ kredit sebelum tanggal tertentu
    public async Task<decimal> SaldoSebelumAsync(DateOnly tanggal) =>
        await _db.LapKas
            .Where(k => k.Tanggal < tanggal)
            .SumAsync(k => k.Jenis == JenisKas.Debit ? k.Nominal : -k.Nominal);

    // Urutan tetap: tanggal, lalu urutan dicatat
    public Task<List<LapKas>> PeriodeAsync(DateOnly dari, DateOnly sampai) =>
        _db.LapKas
            .Include(k => k.JualMaterial)
            .Include(k => k.AjuKas)
            .Include(k => k.Pembuat)
            .Where(k => k.Tanggal >= dari && k.Tanggal <= sampai)
            .OrderBy(k => k.Tanggal)
            .ThenBy(k => k.Id)
            .ToListAsync();

    // data.Id == 0 berarti data baru. Panggil hanya setelah Validasi tanpa error.
    public async Task SimpanManualAsync(LapKas data)
    {
        if (!Manual(data))
        {
            throw new InvalidOperationException(PesanOtomatis);
        }

        data.Nominal = PembulatanTonase.Bulatkan(data.Nominal);
        if (data.Id == 0)
        {
            _db.LapKas.Add(data);
        }

        await _db.SaveChangesAsync();
    }

    public async Task HapusManualAsync(LapKas data)
    {
        if (!Manual(data))
        {
            throw new InvalidOperationException(PesanOtomatis);
        }

        _db.LapKas.Remove(data);
        await _db.SaveChangesAsync();
    }
}
