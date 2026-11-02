using Microsoft.EntityFrameworkCore;
using ProyekAkhir.Data;
using ProyekAkhir.Helpers;
using ProyekAkhir.Models.Entities;
using ProyekAkhir.Models.Enums;

namespace ProyekAkhir.Services;

// Hasil satu keputusan approval
public enum HasilApproval
{
    Berhasil,
    TidakDitemukan,
    // Sudah diputuskan (approved/rejected) atau diputuskan Super Admin lain lebih dulu (T057)
    BukanPending,
}

// Approval Jual Material (BR-20, BR-21) dan Aju Kas (BR-24) oleh Super Admin.
// Status diubah dengan update bersyarat "masih pending" agar satu transaksi tidak diputuskan dua kali.
public class ApprovalService
{
    public const string PesanBukanPending = "Transaksi ini sudah diputuskan sebelumnya.";

    private readonly ApplicationDbContext _db;

    // Isi nilai sebelum/sesudah activity log untuk keputusan approval (BR-38)
    private static readonly Dictionary<string, object?> StatusSebelum = Status(StatusApproval.Pending);

    private static Dictionary<string, object?> Status(StatusApproval status) => new() { ["status"] = status };

    private static Dictionary<string, object?> Ditolak(string catatan) =>
        new() { ["status"] = StatusApproval.Rejected, ["catatan_reject"] = catatan.Trim() };

    public ApprovalService(ApplicationDbContext db)
    {
        _db = db;
    }

    // BR-20: approved + lap_kas debit (cash/transfer/deposito) atau piutang (tempo), dalam satu transaction
    public async Task<HasilApproval> SetujuiJualAsync(long id, long idSuperAdmin)
    {
        await using var trx = await _db.Database.BeginTransactionAsync();

        var berubah = await _db.JualMaterial
            .Where(j => j.Id == id && j.Status == StatusApproval.Pending)
            .ExecuteUpdateAsync(s => s
                .SetProperty(j => j.Status, StatusApproval.Approved)
                .SetProperty(j => j.ApprovedBy, idSuperAdmin)
                .SetProperty(j => j.ApprovedAt, DateTime.UtcNow));
        if (berubah == 0)
        {
            return await AdaAsync(id) ? HasilApproval.BukanPending : HasilApproval.TidakDitemukan;
        }

        // Update bersyarat tidak lewat ChangeTracker, jadi dicatat sendiri (BR-38)
        _db.CatatAktivitas<JualMaterial>(AksiLog.Approve, id, StatusSebelum, Status(StatusApproval.Approved));

        var data = await _db.JualMaterial.AsNoTracking().SingleAsync(j => j.Id == id);
        if (data.MetodeBayar == MetodeBayar.Tempo)
        {
            _db.Piutang.Add(new Piutang
            {
                JualMaterialId = data.Id,
                Nominal = data.TotalHarga,
                TanggalJatuhTempo = data.TanggalJatuhTempo!.Value,
                Status = StatusPiutang.BelumLunas,
            });
        }
        else
        {
            _db.LapKas.Add(new LapKas
            {
                Tanggal = Format.HariIniJakarta(),
                Jenis = JenisKas.Debit,
                Nominal = data.TotalHarga,
                Keterangan = $"Penjualan {data.NomorTransaksi}",
                JualMaterialId = data.Id,
            });
        }

        await _db.SaveChangesAsync();
        await trx.CommitAsync();
        return HasilApproval.Berhasil;
    }

    // BR-21: rejected + catatan wajib; Timbangan dan mutasi stok tidak disentuh (T083)
    public async Task<HasilApproval> TolakJualAsync(long id, string catatan, long idSuperAdmin)
    {
        if (string.IsNullOrWhiteSpace(catatan))
        {
            throw new ArgumentException("Catatan penolakan wajib diisi.", nameof(catatan));
        }

        // Transaksi agar status dan activity log tersimpan bersama
        await using var trx = await _db.Database.BeginTransactionAsync();

        var berubah = await _db.JualMaterial
            .Where(j => j.Id == id && j.Status == StatusApproval.Pending)
            .ExecuteUpdateAsync(s => s
                .SetProperty(j => j.Status, StatusApproval.Rejected)
                .SetProperty(j => j.CatatanReject, catatan.Trim())
                .SetProperty(j => j.ApprovedBy, idSuperAdmin)
                .SetProperty(j => j.ApprovedAt, DateTime.UtcNow));
        if (berubah == 0)
        {
            return await AdaAsync(id) ? HasilApproval.BukanPending : HasilApproval.TidakDitemukan;
        }

        _db.CatatAktivitas<JualMaterial>(AksiLog.Tolak, id, StatusSebelum, Ditolak(catatan));
        await _db.SaveChangesAsync();
        await trx.CommitAsync();
        return HasilApproval.Berhasil;
    }

    // BR-24: approved + lap_kas kredit sebesar nominal, dalam satu transaction
    public async Task<HasilApproval> SetujuiAjuKasAsync(long id, long idSuperAdmin)
    {
        await using var trx = await _db.Database.BeginTransactionAsync();

        var berubah = await _db.AjuKas
            .Where(a => a.Id == id && a.Status == StatusApproval.Pending)
            .ExecuteUpdateAsync(s => s
                .SetProperty(a => a.Status, StatusApproval.Approved)
                .SetProperty(a => a.ApprovedBy, idSuperAdmin)
                .SetProperty(a => a.ApprovedAt, DateTime.UtcNow));
        if (berubah == 0)
        {
            return await _db.AjuKas.AnyAsync(a => a.Id == id) ? HasilApproval.BukanPending : HasilApproval.TidakDitemukan;
        }

        _db.CatatAktivitas<AjuKas>(AksiLog.Approve, id, StatusSebelum, Status(StatusApproval.Approved));

        var data = await _db.AjuKas.AsNoTracking().SingleAsync(a => a.Id == id);
        _db.LapKas.Add(new LapKas
        {
            Tanggal = Format.HariIniJakarta(),
            Jenis = JenisKas.Kredit,
            Nominal = data.Nominal,
            Keterangan = $"Aju kas {data.NomorPengajuan}: {data.Keterangan}",
            AjuKasId = data.Id,
        });

        await _db.SaveChangesAsync();
        await trx.CommitAsync();
        return HasilApproval.Berhasil;
    }

    // BR-24: penolakan wajib catatan; kas tidak berubah
    public async Task<HasilApproval> TolakAjuKasAsync(long id, string catatan, long idSuperAdmin)
    {
        if (string.IsNullOrWhiteSpace(catatan))
        {
            throw new ArgumentException("Catatan penolakan wajib diisi.", nameof(catatan));
        }

        await using var trx = await _db.Database.BeginTransactionAsync();

        var berubah = await _db.AjuKas
            .Where(a => a.Id == id && a.Status == StatusApproval.Pending)
            .ExecuteUpdateAsync(s => s
                .SetProperty(a => a.Status, StatusApproval.Rejected)
                .SetProperty(a => a.CatatanReject, catatan.Trim())
                .SetProperty(a => a.ApprovedBy, idSuperAdmin)
                .SetProperty(a => a.ApprovedAt, DateTime.UtcNow));
        if (berubah == 0)
        {
            return await _db.AjuKas.AnyAsync(a => a.Id == id) ? HasilApproval.BukanPending : HasilApproval.TidakDitemukan;
        }

        _db.CatatAktivitas<AjuKas>(AksiLog.Tolak, id, StatusSebelum, Ditolak(catatan));
        await _db.SaveChangesAsync();
        await trx.CommitAsync();
        return HasilApproval.Berhasil;
    }

    private Task<bool> AdaAsync(long id) => _db.JualMaterial.AnyAsync(j => j.Id == id);
}
