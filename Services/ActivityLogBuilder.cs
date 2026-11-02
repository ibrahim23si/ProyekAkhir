using System.Text.Encodings.Web;
using System.Text.Json;
using ProyekAkhir.Data;
using ProyekAkhir.Models.Enums;

namespace ProyekAkhir.Services;

// Satu kolom data yang berubah: nama kolom database, nilai lama (null untuk tambah), nilai baru (null untuk hapus)
public sealed record KolomData(string Nama, object? Lama, object? Baru);

// Isi nilai_sebelum / nilai_sesudah activity log dalam bentuk JSON
public readonly record struct IsiLog(string? Sebelum, string? Sesudah);

// Menyusun isi activity log (Iterasi 5, BR-38). Kelas murni agar bisa diuji tanpa database.
public static class ActivityLogBuilder
{
    // Ditampilkan sebagai penanda saja, isinya tidak pernah dicatat
    public const string KolomPassword = "password_hash";
    public const string NamaPassword = "password";
    public const string PasswordLama = "(disembunyikan)";
    public const string PasswordBaru = "(diubah)";

    // Tidak dicatat: id sudah ada di data_id, kolom audit sudah tercermin di pengguna dan waktu log,
    // kolom lockout diubah sistem saat login (BR-35)
    private static readonly HashSet<string> KolomDiabaikan =
    [
        "id", "created_at", "created_by", "updated_at", "updated_by", "failed_login_count", "lockout_end",
    ];

    public const string ModulMutasi = "mutasi_stok";

    // activity_logs tidak mencatat dirinya sendiri
    private static readonly HashSet<string> ModulTidakDicatat = ["activity_logs"];

    private static readonly JsonSerializerOptions OpsiJson = new()
    {
        // Huruf dan tanda baca dibiarkan apa adanya agar mudah dibaca (tampilan tetap di-encode oleh Razor)
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    // mutasi_stok dibuat sistem dari transaksi sumber yang sudah tercatat, kecuali saldo awal stok
    // yang diinput langsung oleh Admin Operasional (sumber_tipe saldo_awal)
    public static bool DicatatModul(string modul, bool saldoAwal = false) =>
        !ModulTidakDicatat.Contains(modul) && (modul != ModulMutasi || saldoAwal);

    // Tambah = semua kolom (sesudah); ubah = kolom yang nilainya berubah; hapus = semua kolom (sebelum).
    // Null jika tidak ada yang perlu dicatat (mis. ubah yang hanya menyentuh kolom audit atau lockout).
    public static IsiLog? Susun(AksiLog aksi, IEnumerable<KolomData> kolom)
    {
        var sebelum = new Dictionary<string, object?>();
        var sesudah = new Dictionary<string, object?>();

        foreach (var k in kolom)
        {
            if (KolomDiabaikan.Contains(k.Nama))
            {
                continue;
            }

            if (k.Nama == KolomPassword)
            {
                // Hash password tidak pernah dicatat; perubahan password hanya ditandai
                if (aksi == AksiLog.Ubah && !Equals(k.Lama, k.Baru))
                {
                    sebelum[NamaPassword] = PasswordLama;
                    sesudah[NamaPassword] = PasswordBaru;
                }

                continue;
            }

            switch (aksi)
            {
                case AksiLog.Tambah:
                    sesudah[k.Nama] = Nilai(k.Baru);
                    break;
                case AksiLog.Hapus:
                    sebelum[k.Nama] = Nilai(k.Lama);
                    break;
                default:
                    if (!Equals(k.Lama, k.Baru))
                    {
                        sebelum[k.Nama] = Nilai(k.Lama);
                        sesudah[k.Nama] = Nilai(k.Baru);
                    }

                    break;
            }
        }

        return aksi switch
        {
            AksiLog.Tambah => new IsiLog(null, Json(sesudah)),
            AksiLog.Hapus => new IsiLog(Json(sebelum), null),
            _ => sesudah.Count == 0 ? null : new IsiLog(Json(sebelum), Json(sesudah)),
        };
    }

    public static string Json(IReadOnlyDictionary<string, object?> nilai) =>
        JsonSerializer.Serialize(nilai.ToDictionary(p => p.Key, p => Nilai(p.Value)), OpsiJson);

    // Enum dicatat sama seperti di database, mis. "admin_operasional"
    private static object? Nilai(object? nilai) => nilai is Enum e ? NamaSnakeCase.ToSnakeCase(e.ToString()) : nilai;
}
