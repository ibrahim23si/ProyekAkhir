using Microsoft.EntityFrameworkCore;
using ProyekAkhir.Data;
using ProyekAkhir.Models.Entities;
using ProyekAkhir.Models.Enums;

namespace ProyekAkhir.Services;

// Piutang hanya dibuat otomatis saat approval tempo (BR-20). Kasir hanya menandai lunas (BR-22),
// tanpa pencatatan kas otomatis.
public class PiutangService
{
    // Piutang belum lunas yang jatuh tempo dalam sekian hari disorot di daftar
    public const int HariPeringatan = 7;

    public const string PesanSudahLunas = "Piutang ini sudah ditandai lunas.";

    private readonly ApplicationDbContext _db;

    public PiutangService(ApplicationDbContext db)
    {
        _db = db;
    }

    // Sisa hari menuju jatuh tempo; negatif berarti sudah lewat. Kelas murni.
    public static int SisaHari(DateOnly jatuhTempo, DateOnly hariIni) => jatuhTempo.DayNumber - hariIni.DayNumber;

    // Disorot jika belum lunas dan jatuh tempo ≤ 7 hari lagi (termasuk yang sudah lewat)
    public static bool PerluPerhatian(StatusPiutang status, DateOnly jatuhTempo, DateOnly hariIni) =>
        status == StatusPiutang.BelumLunas && SisaHari(jatuhTempo, hariIni) <= HariPeringatan;

    // Tanggal lunas wajib dan tidak boleh melewati hari ini
    public static List<ErrorIsian> ValidasiLunas(DateOnly? tanggalLunas, DateOnly hariIni)
    {
        var error = new List<ErrorIsian>();
        if (tanggalLunas is null)
        {
            error.Add(new("TanggalLunas", "Tanggal lunas wajib diisi."));
        }
        else if (tanggalLunas > hariIni)
        {
            error.Add(new("TanggalLunas", "Tanggal lunas tidak boleh melewati hari ini."));
        }

        return error;
    }

    // Update bersyarat "masih belum lunas" agar tidak ditandai dua kali.
    // Mengembalikan false jika piutang tidak ada atau sudah lunas.
    public async Task<bool> TandaiLunasAsync(long id, DateOnly tanggalLunas, long idKasir)
    {
        // Transaksi agar status dan activity log tersimpan bersama
        await using var trx = await _db.Database.BeginTransactionAsync();

        var berubah = await _db.Piutang
            .Where(p => p.Id == id && p.Status == StatusPiutang.BelumLunas)
            .ExecuteUpdateAsync(s => s
                .SetProperty(p => p.Status, StatusPiutang.Lunas)
                .SetProperty(p => p.TanggalLunas, tanggalLunas)
                .SetProperty(p => p.UpdatedBy, idKasir)
                .SetProperty(p => p.UpdatedAt, DateTime.UtcNow));
        if (berubah == 0)
        {
            return false;
        }

        // Update bersyarat tidak lewat ChangeTracker, jadi dicatat sendiri (BR-38)
        _db.CatatAktivitas<Piutang>(AksiLog.Ubah, id,
            new Dictionary<string, object?> { ["status"] = StatusPiutang.BelumLunas, ["tanggal_lunas"] = null },
            new Dictionary<string, object?> { ["status"] = StatusPiutang.Lunas, ["tanggal_lunas"] = tanggalLunas });
        await _db.SaveChangesAsync();
        await trx.CommitAsync();
        return true;
    }
}
