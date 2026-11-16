namespace ProyekAkhir.Services;

// Sumber kode CAPTCHA login (BR-37), didaftarkan di Program.cs.
// Dibuat sebagai service agar integration test (Fase 14, ST-01 s.d. ST-04) bisa menggantinya dengan kode tetap,
// karena jawaban asli tersimpan di session server dan tidak bisa dibaca dari luar.
// Aplikasi selalu memakai kode acak dari Captcha.BuatKode().
public class PembuatKodeCaptcha
{
    public virtual string Buat() => Captcha.BuatKode();
}
