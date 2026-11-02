using System.Globalization;
using ProyekAkhir.Helpers;

namespace ProyekAkhir.Services;

// Hitungan login gagal dan masa kunci satu akun (users.failed_login_count, users.lockout_end)
public readonly record struct StatusKunci(int Hitungan, DateTime? KunciSampai);

// Penguncian akun sementara (Iterasi 5, BR-35, BR-36). Kelas murni agar bisa diuji tanpa database.
public static class KunciLogin
{
    // Keputusan Baim 2026-11-02: 5 kali gagal berturut-turut, terkunci 15 menit
    public const int BatasGagal = 5;
    public static readonly TimeSpan LamaKunci = TimeSpan.FromMinutes(15);

    public static bool Terkunci(DateTime? kunciSampai, DateTime sekarangUtc) => kunciSampai > sekarangUtc;

    // Status baru setelah satu password salah.
    // Selama terkunci tidak berubah (tidak menambah hitungan, tidak memperpanjang kunci);
    // setelah kunci habis hitungan mulai lagi dari 0.
    public static StatusKunci SetelahGagal(StatusKunci status, DateTime sekarangUtc)
    {
        if (Terkunci(status.KunciSampai, sekarangUtc))
        {
            return status;
        }

        var hitungan = (status.KunciSampai is null ? status.Hitungan : 0) + 1;
        return hitungan >= BatasGagal
            ? new StatusKunci(hitungan, sekarangUtc + LamaKunci)
            : new StatusKunci(hitungan, null);
    }

    // Hanya ditampilkan bila password benar, agar penebak password tidak tahu email mana yang terdaftar (BR-36)
    public static string PesanTerkunci(DateTime kunciSampaiUtc) =>
        $"Akun dikunci sementara karena {BatasGagal} kali gagal login berturut-turut. " +
        $"Coba lagi setelah pukul {Format.KeJakarta(kunciSampaiUtc).ToString("HH:mm", CultureInfo.InvariantCulture)} WIB.";
}
