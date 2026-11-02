using System.Globalization;

namespace ProyekAkhir.Helpers;

// Helper tampilan angka, tanggal, dan waktu dengan format Indonesia.
// Hanya untuk tampilan. Culture model binding sengaja tidak diubah,
// karena input type="number" mengirim titik sebagai pemisah desimal.
public static class Format
{
    private static readonly CultureInfo Indonesia = CultureInfo.GetCultureInfo("id-ID");
    private static readonly TimeZoneInfo Jakarta = TimeZoneInfo.FindSystemTimeZoneById("Asia/Jakarta");

    // 1234.5m -> "1.234,50"
    public static string Angka(decimal nilai) => nilai.ToString("N2", Indonesia);

    public static string Angka(decimal? nilai) => nilai.HasValue ? Angka(nilai.Value) : "-";

    // 1500000m -> "Rp 1.500.000,00"
    public static string Rupiah(decimal nilai) => "Rp " + Angka(nilai);

    public static string Rupiah(decimal? nilai) => nilai.HasValue ? Rupiah(nilai.Value) : "-";

    // Tanggal transaksi dari input pengguna, tidak dikonversi zona waktu.
    public static string Tanggal(DateOnly tanggal) =>
        tanggal.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

    public static string Tanggal(DateOnly? tanggal) => tanggal.HasValue ? Tanggal(tanggal.Value) : "-";

    public static string Jam(TimeOnly? jam) =>
        jam.HasValue ? jam.Value.ToString("HH:mm", CultureInfo.InvariantCulture) : "-";

    // Waktu dari database (UTC) -> waktu Jakarta.
    public static DateTime KeJakarta(DateTime waktuUtc) =>
        TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(waktuUtc, DateTimeKind.Utc), Jakarta);

    // Kolom TIMESTAMPTZ (created_at, approved_at) -> "21/10/2026 14:30"
    public static string Waktu(DateTime waktuUtc) =>
        KeJakarta(waktuUtc).ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);

    public static string Waktu(DateTime? waktuUtc) => waktuUtc.HasValue ? Waktu(waktuUtc.Value) : "-";

    // Tanggal hari ini menurut Jakarta, mis. untuk tanggal approval (BR-20)
    // dan nomor transaksi JM-/AK-yyyyMMdd (BR-18, BR-23).
    public static DateOnly HariIniJakarta() => DateOnly.FromDateTime(KeJakarta(DateTime.UtcNow));

    // Pukul 00:00 WIB pada tanggal itu, dalam UTC. Untuk menyaring kolom TIMESTAMPTZ per tanggal Jakarta
    // (filter tanggal Activity Log): created_at >= AwalHariUtc(dari) && created_at < AwalHariUtc(sampai + 1 hari).
    public static DateTime AwalHariUtc(DateOnly tanggal) =>
        TimeZoneInfo.ConvertTimeToUtc(tanggal.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified), Jakarta);
}
