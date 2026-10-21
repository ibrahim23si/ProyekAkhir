using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace ProyekAkhir.Data;

// Menyimpan enum sebagai teks snake_case di database, misalnya
// Role.AdminOperasional <-> "admin_operasional".
// Dipasang ke semua properti enum di OnModelCreating (tugas 1.5).
public class EnumSnakeCaseConverter<TEnum> : ValueConverter<TEnum, string>
    where TEnum : struct, Enum
{
    private static readonly Dictionary<TEnum, string> KeTeksMap =
        Enum.GetValues<TEnum>().ToDictionary(nilai => nilai, nilai => NamaSnakeCase.ToSnakeCase(nilai.ToString()));

    private static readonly Dictionary<string, TEnum> DariTeksMap =
        KeTeksMap.ToDictionary(pasangan => pasangan.Value, pasangan => pasangan.Key);

    public EnumSnakeCaseConverter()
        : base(nilai => KeTeks(nilai), teks => DariTeks(teks))
    {
    }

    public static string KeTeks(TEnum nilai) => KeTeksMap[nilai];

    public static TEnum DariTeks(string teks) =>
        DariTeksMap.TryGetValue(teks, out var nilai)
            ? nilai
            : throw new InvalidOperationException($"Nilai '{teks}' tidak dikenal untuk {typeof(TEnum).Name}.");
}
