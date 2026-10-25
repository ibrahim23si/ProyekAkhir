using Microsoft.EntityFrameworkCore;
using Npgsql;
using ProyekAkhir.Data;
using ProyekAkhir.Models.Entities;
using ProyekAkhir.Models.Enums;

namespace ProyekAkhir.Services;

// Pengajuan Aju Kas dan pengembalian dana oleh Kasir (BR-23, BR-25). Approval di ApprovalService.
public class AjuKasService
{
    public const string PesanTerkunci = "Aju kas yang sudah diputuskan tidak dapat diubah atau dihapus.";
    public const string PesanRefundBukanApproved = "Pengembalian dana hanya untuk aju kas yang sudah disetujui.";

    private const int PercobaanNomor = 3;

    private readonly ApplicationDbContext _db;
    private readonly NomorTransaksiService _nomor;

    public AjuKasService(ApplicationDbContext db, NomorTransaksiService nomor)
    {
        _db = db;
        _nomor = nomor;
    }

    // Data baru: nomor AK, status pending. Panggil hanya setelah AjuKasValidator.Validasi tanpa error.
    public async Task SimpanBaruAsync(AjuKas data)
    {
        data.Nominal = PembulatanTonase.Bulatkan(data.Nominal);
        data.Status = StatusApproval.Pending;

        for (var percobaan = 1; ; percobaan++)
        {
            data.NomorPengajuan = await _nomor.BerikutnyaAjuKasAsync();
            _db.AjuKas.Add(data);
            try
            {
                await _db.SaveChangesAsync();
                return;
            }
            catch (DbUpdateException e) when (e.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } pg
                && pg.ConstraintName == "IX_aju_kas_nomor_pengajuan" && percobaan < PercobaanNomor)
            {
                // Nomor bentrok dengan kasir lain: ambil nomor berikutnya
                _db.Entry(data).State = EntityState.Detached;
            }
        }
    }

    // BR-23: hanya pending. Nomor pengajuan tidak berubah.
    public async Task UbahAsync(AjuKas data)
    {
        if (!AjuKasValidator.BolehDiubah(data.Status))
        {
            throw new InvalidOperationException(PesanTerkunci);
        }

        data.Nominal = PembulatanTonase.Bulatkan(data.Nominal);
        await _db.SaveChangesAsync();
    }

    // BR-25: hanya dicatat di aju_kas, tanpa lap_kas baru. Boleh dicatat ulang untuk koreksi.
    // Panggil hanya setelah AjuKasValidator.ValidasiRefund tanpa error.
    public async Task CatatRefundAsync(AjuKas data, DateOnly tanggalRefund, decimal nominalRefund)
    {
        if (!AjuKasValidator.BolehRefund(data.Status))
        {
            throw new InvalidOperationException(PesanRefundBukanApproved);
        }

        data.TanggalRefund = tanggalRefund;
        data.NominalRefund = PembulatanTonase.Bulatkan(nominalRefund);
        await _db.SaveChangesAsync();
    }

    public async Task HapusAsync(AjuKas data)
    {
        if (!AjuKasValidator.BolehDiubah(data.Status))
        {
            throw new InvalidOperationException(PesanTerkunci);
        }

        _db.AjuKas.Remove(data);
        await _db.SaveChangesAsync();
    }
}
