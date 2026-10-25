using System.Text.RegularExpressions;

namespace ProyekAkhir.Helpers;

// Nomor polisi kendaraan (Produksi Raw, Timbangan)
public static partial class Nopol
{
    // " bm  1234 ab " → "BM 1234 AB": trim, spasi ganda jadi satu, huruf besar
    public static string Rapikan(string? nopol) =>
        SpasiGanda().Replace(nopol?.Trim() ?? string.Empty, " ").ToUpperInvariant();

    [GeneratedRegex(@"\s+")]
    private static partial Regex SpasiGanda();
}
