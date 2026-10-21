using System.Text;

namespace ProyekAkhir.Data;

// Satu-satunya fungsi pengubah nama ke snake_case.
// Dipakai untuk nama kolom (OnModelCreating) dan nilai enum di database.
public static class NamaSnakeCase
{
    // "ProduktivitasPerJam" -> "produktivitas_per_jam", "AdminOperasional" -> "admin_operasional"
    public static string ToSnakeCase(string nama)
    {
        var hasil = new StringBuilder();

        for (var i = 0; i < nama.Length; i++)
        {
            var huruf = nama[i];

            if (char.IsUpper(huruf) && i > 0)
            {
                var sebelumnya = nama[i - 1];
                var adaBerikutnyaKecil = i + 1 < nama.Length && char.IsLower(nama[i + 1]);

                // Garis bawah di awal kata baru: "perJam", atau "XMLData" -> "xml_data"
                if (char.IsLower(sebelumnya) || char.IsDigit(sebelumnya) ||
                    (char.IsUpper(sebelumnya) && adaBerikutnyaKecil))
                {
                    hasil.Append('_');
                }
            }

            hasil.Append(char.ToLowerInvariant(huruf));
        }

        return hasil.ToString();
    }
}
