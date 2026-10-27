using ProyekAkhir.Models.Entities;
using ProyekAkhir.Models.Enums;

namespace ProyekAkhir.Services;

// Menyusun mutasi stok dari satu transaksi (BR-30). Kelas murni tanpa database.
// SumberId dibiarkan null; StokService mengisinya setelah header transaksi tersimpan.
public static class MutasiBuilder
{
    // Terima Raw: Raw keluar sebesar tonaseRaw, setiap olahan masuk sesuai detail (WB-06, WB-07)
    public static HasilMutasi UntukTerimaRaw(DateOnly tanggal, long materialRawId, decimal tonaseRaw, IReadOnlyList<BarisDetail> details)
    {
        var error = TerimaRawValidator.Validasi(tonaseRaw, details);
        if (error.Count > 0)
        {
            return HasilMutasi.Gagal(error);
        }

        var mutasi = new List<MutasiStok>
        {
            Satu(tanggal, materialRawId, ArahMutasi.Keluar, tonaseRaw, SumberTipe.TerimaRaw),
        };
        mutasi.AddRange(details.Select(d => Satu(tanggal, d.MaterialId, ArahMutasi.Masuk, d.Tonase, SumberTipe.TerimaRaw)));

        return new HasilMutasi(error, mutasi);
    }

    // Pembentukan Base: setiap bahan keluar sesuai detail, Base masuk sebesar tonaseHasil (WB-08, WB-09)
    public static HasilMutasi UntukPembentukanBase(DateOnly tanggal, long materialBaseId, KategoriMaterial kategoriProduk,
        decimal tonaseHasil, IReadOnlyList<BarisDetail> bahan)
    {
        var error = PembentukanBaseValidator.Validasi(kategoriProduk, tonaseHasil, bahan);
        if (error.Count > 0)
        {
            return HasilMutasi.Gagal(error);
        }

        var mutasi = bahan
            .Select(b => Satu(tanggal, b.MaterialId, ArahMutasi.Keluar, b.Tonase, SumberTipe.PembentukanBase))
            .ToList();
        mutasi.Add(Satu(tanggal, materialBaseId, ArahMutasi.Masuk, tonaseHasil, SumberTipe.PembentukanBase));

        return new HasilMutasi(error, mutasi);
    }

    // Timbangan: material stok keluar sebesar netto untuk ketiga jenis keluar (BR-15, T082);
    // material non_stok (Batu Kotor) tidak membuat mutasi sama sekali (BR-34, T085)
    public static IReadOnlyList<MutasiStok> UntukTimbangan(DateOnly tanggal, long materialId, KelompokMaterial kelompok, decimal netto) =>
        kelompok == KelompokMaterial.NonStok
            ? Array.Empty<MutasiStok>()
            : new[] { Satu(tanggal, materialId, ArahMutasi.Keluar, netto, SumberTipe.Timbangan) };

    // Satu mutasi: Produksi Raw/Tanah (masuk), Timbangan (keluar), saldo awal (masuk)
    public static MutasiStok Satu(DateOnly tanggal, long materialId, ArahMutasi arah, decimal tonase, SumberTipe sumber) => new()
    {
        Tanggal = tanggal,
        MaterialId = materialId,
        Arah = arah,
        Tonase = PembulatanTonase.Bulatkan(tonase),
        SumberTipe = sumber,
    };
}
