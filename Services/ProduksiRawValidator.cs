using ProyekAkhir.Models.Enums;

namespace ProyekAkhir.Services;

// Isian Produksi Raw yang divalidasi (kolom wajib dasar sudah dicek DataAnnotations)
public record InputProduksiRaw(SumberRaw Sumber, long? SupplierId, decimal Tonase, TimeOnly? JamMulai, TimeOnly? JamSelesai);

// Error untuk satu isian form; Field = nama properti di view model
public record ErrorIsian(string Field, string Pesan);

// Aturan Produksi Raw (BR-01 s.d. BR-03). Kelas murni tanpa database.
public static class ProduksiRawValidator
{
    // Batas NUMERIC(10,2) kolom produktivitas_per_jam
    private const decimal ProduktivitasMaksimal = 99_999_999.99m;

    public static List<ErrorIsian> Validasi(InputProduksiRaw input)
    {
        var error = new List<ErrorIsian>();

        // BR-01: tonase tidak boleh negatif, 0 diterima (T017, T018)
        if (input.Tonase < 0)
        {
            error.Add(new("Tonase", "Tonase tidak boleh negatif."));
        }

        if (input.Sumber == SumberRaw.Supplier)
        {
            // BR-02
            if (input.SupplierId is null)
            {
                error.Add(new("SupplierId", "Supplier wajib dipilih untuk Raw dari supplier."));
            }
        }
        else
        {
            // BR-03
            if (input.JamMulai is null)
            {
                error.Add(new("JamMulai", "Jam mulai wajib diisi untuk Raw hasil tambang."));
            }

            if (input.JamSelesai is null)
            {
                error.Add(new("JamSelesai", "Jam selesai wajib diisi untuk Raw hasil tambang."));
            }

            if (input.JamMulai is not null && input.JamSelesai is not null)
            {
                if (input.JamSelesai <= input.JamMulai)
                {
                    // T016
                    error.Add(new("JamSelesai", "Jam selesai harus lebih besar dari jam mulai."));
                }
                else if (TotalJam(input.JamMulai.Value, input.JamSelesai.Value) == 0)
                {
                    // Selisih di bawah 1 menit dibulatkan menjadi 0,00 jam
                    error.Add(new("JamSelesai", "Selisih jam mulai dan jam selesai minimal 1 menit."));
                }
                else if (input.Tonase >= 0 && Hitung(input.Tonase, input.JamMulai.Value, input.JamSelesai.Value).Produktivitas > ProduktivitasMaksimal)
                {
                    error.Add(new("Tonase", "Produktivitas melebihi batas yang dapat disimpan. Periksa tonase dan jam."));
                }
            }
        }

        return error;
    }

    // BR-03: total jam = selisih jam (2 desimal), produktivitas = tonase ÷ total jam (2 desimal)
    // Panggil hanya setelah Validasi lolos (total jam > 0)
    public static (decimal TotalJam, decimal Produktivitas) Hitung(decimal tonase, TimeOnly jamMulai, TimeOnly jamSelesai)
    {
        var totalJam = TotalJam(jamMulai, jamSelesai);
        var produktivitas = Math.Round(tonase / totalJam, 2, MidpointRounding.AwayFromZero);
        return (totalJam, produktivitas);
    }

    private static decimal TotalJam(TimeOnly jamMulai, TimeOnly jamSelesai) =>
        Math.Round((decimal)(jamSelesai - jamMulai).TotalHours, 2, MidpointRounding.AwayFromZero);
}
