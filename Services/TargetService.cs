using Microsoft.EntityFrameworkCore;
using ProyekAkhir.Data;
using ProyekAkhir.Helpers;

namespace ProyekAkhir.Services;

// Aturan bisnis target produksi (BR-27)
public class TargetService
{
    private readonly ApplicationDbContext _db;

    public TargetService(ApplicationDbContext db)
    {
        _db = db;
    }

    // BR-27: rentang target tidak boleh tumpang tindih dengan target lain.
    // Dua rentang bertabrakan jika ada minimal satu tanggal yang sama (batas ikut dihitung).
    // Mengembalikan pesan error, atau null jika rentang boleh dipakai.
    public async Task<string?> CekRentangAsync(DateOnly mulai, DateOnly selesai, long? kecualiId)
    {
        if (selesai < mulai)
        {
            return "Tanggal selesai tidak boleh sebelum tanggal mulai.";
        }

        var bentrok = await _db.Targets
            .Where(t => t.Id != kecualiId && t.TanggalMulai <= selesai && t.TanggalSelesai >= mulai)
            .OrderBy(t => t.TanggalMulai)
            .FirstOrDefaultAsync();

        return bentrok is null
            ? null
            : $"Rentang tanggal bertabrakan dengan target lain ({Format.Tanggal(bentrok.TanggalMulai)} – {Format.Tanggal(bentrok.TanggalSelesai)}).";
    }
}
