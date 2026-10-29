using ProyekAkhir.Models.Entities;
using ProyekAkhir.Models.Enums;

namespace ProyekAkhir.Services;

// Satu baris detail (hasil olahan Terima Raw atau bahan Pembentukan Base).
// Kategori ikut dibawa agar validator tidak perlu membaca database.
// Tonase = netto. Gross/Tara diisi dari form (Tugas 12.7); null = tanpa timbang (gross = tonase, tara = 0).
public record BarisDetail(long MaterialId, KategoriMaterial Kategori, decimal Tonase, decimal? Gross = null, decimal? Tara = null);

// Hasil MutasiBuilder: daftar error, atau daftar mutasi jika valid.
// Jika ada error, Mutasi selalu kosong sehingga saldo tidak berubah (WB-07, WB-09).
public record HasilMutasi(IReadOnlyList<string> Error, IReadOnlyList<MutasiStok> Mutasi)
{
    public bool Valid => Error.Count == 0;

    public static HasilMutasi Gagal(IReadOnlyList<string> error) => new(error, Array.Empty<MutasiStok>());
}

// Tonase dibandingkan pada 2 desimal, sesuai NUMERIC(12,2) (BR-07, BR-10)
public static class PembulatanTonase
{
    public static decimal Bulatkan(decimal nilai) => Math.Round(nilai, 2, MidpointRounding.AwayFromZero);

    public static bool Sama(decimal a, decimal b) => Bulatkan(a) == Bulatkan(b);
}
