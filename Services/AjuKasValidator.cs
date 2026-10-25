using ProyekAkhir.Models.Enums;

namespace ProyekAkhir.Services;

// Aturan pengajuan Aju Kas (BR-23). Kelas murni tanpa database.
public static class AjuKasValidator
{
    // Batas NUMERIC(15,2) kolom nominal
    private const decimal NominalMaksimal = 9_999_999_999_999.99m;

    // T060: nominal lebih dari 0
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

    // BR-23: ubah/hapus hanya untuk status pending (T061–T063)
    public static bool BolehDiubah(StatusApproval status) => status == StatusApproval.Pending;
}
