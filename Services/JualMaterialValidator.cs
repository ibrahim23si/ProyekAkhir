using ProyekAkhir.Models.Enums;

namespace ProyekAkhir.Services;

// Isian Jual Material yang divalidasi (kolom wajib dasar sudah dicek DataAnnotations)
public record InputJualMaterial(decimal HargaSatuan, MetodeBayar MetodeBayar, DateOnly? TanggalJatuhTempo);

// Aturan harga dan pembayaran Jual Material (BR-17). Kelas murni tanpa database.
public static class JualMaterialValidator
{
    // Batas NUMERIC(15,2) kolom total_harga
    private const decimal TotalMaksimal = 9_999_999_999_999.99m;

    public static List<ErrorIsian> Validasi(decimal netto, InputJualMaterial input)
    {
        var error = new List<ErrorIsian>();

        if (input.HargaSatuan <= 0)
        {
            error.Add(new("HargaSatuan", "Harga satuan harus lebih dari 0."));
        }
        else if (HitungTotal(netto, input.HargaSatuan) > TotalMaksimal)
        {
            error.Add(new("HargaSatuan", "Total harga melebihi batas yang dapat disimpan. Periksa harga satuan."));
        }

        if (input.MetodeBayar == MetodeBayar.Tempo && input.TanggalJatuhTempo is null)
        {
            error.Add(new("TanggalJatuhTempo", "Tanggal jatuh tempo wajib diisi untuk pembayaran tempo."));
        }

        return error;
    }

    // BR-19: hanya pending atau rejected yang boleh diubah/dihapus; approved terkunci (T049–T051)
    public static bool BolehDiubah(StatusApproval status) => status != StatusApproval.Approved;

    // BR-17: total = netto × harga satuan, dibulatkan 2 desimal
    public static decimal HitungTotal(decimal netto, decimal hargaSatuan) =>
        Math.Round(netto * PembulatanTonase.Bulatkan(hargaSatuan), 2, MidpointRounding.AwayFromZero);

    // BR-17: jatuh tempo hanya disimpan untuk metode tempo
    public static DateOnly? JatuhTempoDisimpan(MetodeBayar metode, DateOnly? tanggal) =>
        metode == MetodeBayar.Tempo ? tanggal : null;
}
