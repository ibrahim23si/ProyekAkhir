# Pesan untuk Claude: progres Security Testing (Fase 14) untuk Laporan Akhir PA

Halo Claude. Saya Baim. Pesan ini disusun oleh Claude yang mengerjakan kode aplikasi, sebagai jawaban atas `docs/PESAN_SECURITY_TESTING.md`. Isinya perbaikan keamanan yang sudah dibuat dan **hasil pengujian yang benar-benar dijalankan**. Hasil yang belum dijalankan ditulis "belum dijalankan". File ini diperbarui setiap ada perubahan; pakai versi terbaru.

Aturan kerja:
- Jangan mengarang nomor subbab, tabel, gambar, atau kasus uji. Label **ST-xx** masih sementara, nomor final saya yang menentukan.
- Angka ZAP diambil dari file JSON di `docs/security/`, jangan diubah.
- Pertahankan gaya bahasa dan format laporan yang sudah ada. Setelah selesai, beri saya daftar bagian yang diubah.

---

## 1. Progres (16 November 2026)

| Tugas | Isi | Status |
|---|---|---|
| 14.1 | Skrip inline di 4 view (`JualMaterial/Form`, `Dashboard/Index`, `ProduksiRaw/Form`, `Timbangan/Form`) dipindah ke `wwwroot/js/`; `importmap` kosong di `_Layout` dihapus | Selesai |
| 14.2 | 12 atribut `style="..."` diganti class CSS di `wwwroot/css/site.css`; lebar progress bar dashboard diatur JavaScript dari `data-persen` | Selesai |
| 14.3 | Satu middleware header keamanan (`Helpers/HeaderKeamanan.cs`) | Selesai |
| 14.4 | Password tidak kembali ke form saat login gagal; 105 halaman diperiksa di browser tanpa pelanggaran CSP | Selesai |
| 14.5 | Integration test dengan `WebApplicationFactory` dan database uji terpisah | Selesai |
| 14.6 | ST-01 s.d. ST-12 sebagai integration test | Selesai, semua lulus |
| 14.7 | ZAP baseline "sesudah" (ST-13) | Selesai. Scan resmi dijalankan Copilot (arahan Claude lokal) di port 5215, 17/11/2026 08:54 WIB: **0 FAIL, 4 WARN, 64 PASS**, Medium 0 dan Low 0 |
| 14.8 | Dokumen, panduan uji bagian H, dokumen whitebox | Selesai |

## 2. Header keamanan yang ditambahkan

Semua respons (halaman, file statis, gambar CAPTCHA, halaman 404, redirect ke Login) membawa header berikut. Sudah diperiksa dengan `curl` dan dengan integration test `HeaderKeamanan_AdaDiSemuaRespons`.

| Header | Nilai | Menjawab temuan ZAP |
|---|---|---|
| `Content-Security-Policy` | `default-src 'self'; script-src 'self'; style-src 'self'; img-src 'self' data:; frame-ancestors 'none'; form-action 'self'; base-uri 'self'; object-src 'none'` | 10038 (Medium), 10020 (Medium, lewat `frame-ancestors`) |
| `X-Frame-Options` | `DENY` | 10020 (Medium) |
| `X-Content-Type-Options` | `nosniff` | 10021 (Low) |
| `Permissions-Policy` | `accelerometer=(), camera=(), geolocation=(), gyroscope=(), magnetometer=(), microphone=(), payment=(), usb=()` | 10063 (Low) |
| `Cross-Origin-Opener-Policy` | `same-origin` | 90004 (Low) |
| `Cross-Origin-Resource-Policy` | `same-origin` | 90004 (Low) |
| `Cross-Origin-Embedder-Policy` | `require-corp` | 90004 (Low). Tidak merusak apa pun karena semua skrip, CSS, gambar, dan font berasal dari aplikasi sendiri |
| `Referrer-Policy` | `strict-origin-when-cross-origin` | Tambahan (tidak ditemukan ZAP), lihat keputusan baru no. 2 |

CSP **tidak** memakai `'unsafe-inline'`, `'unsafe-eval'`, maupun nonce. Supaya itu bisa:
- Kode JavaScript halaman dipindah ke file: `produksi-raw.js`, `timbangan.js`, `jual-material.js`, `dashboard.js`. Nilai dari server dikirim lewat atribut `data-*`.
- Data grafik dashboard dikirim dalam blok `<script type="application/json">`. Blok ini hanya data dan tidak dijalankan browser, jadi tidak dihalangi CSP.
- Gaya inline diganti class CSS. Lebar progress bar target diatur JavaScript (`element.style.width`), yang tidak dihalangi `style-src 'self'`.

## 3. Temuan ZAP 10031 (nilai input tampil di atribut HTML)

Yang terpantul ke atribut `value` hanya **email** yang diketik pengguna, dan Razor sudah meng-encode-nya. Isian password memakai `type="password"`, yang oleh ASP.NET Core **tidak pernah** diisi ulang. Diperiksa dengan:
- integration test `Login_PasswordTidakDikembalikanKeValue`: password yang dikirim tidak muncul di HTML respons (lulus);
- pemeriksaan browser: setelah login gagal, isian Password tanpa atribut `value` (lulus).

Temuan ini berlevel Informational dan tetap muncul di scan sesudah, karena ZAP mencatat setiap isian yang nilainya dipantulkan, walaupun sudah di-encode.

## 4. Perbandingan OWASP ZAP baseline

Perintah sama dengan scan sebelum: `zap-baseline.py -t http://host.docker.internal:5215 ... -I` (image `zaproxy/zap-stable`, konfigurasi `docs/security/zap.yaml` sama, hanya nama file laporan yang berbeda). Kedua scan dijalankan pada aplikasi Baim di port 5215: sebelum = kode sebelum Fase 14, sesudah = kode Fase 14 (commit `dce2477`).

### 4.1 Ringkasan

| | Sebelum (16/11/2026 15:03 WIB) | Sesudah (17/11/2026 08:54 WIB) |
|---|---|---|
| URL dipindai | – | 33 |
| FAIL | 0 | 0 |
| WARN | 9 | 4 |
| PASS | 59 | 64 |
| Peringatan Medium | 2 | 0 |
| Peringatan Low | 5 | 0 |
| Peringatan Informational | 6 | 6 |

File: `docs/security/zap-baseline-sebelum.html`/`.json` dan `docs/security/zap-baseline-sesudah.html`/`.json`. Angka WARN/PASS dari ringkasan keluaran ZAP; jumlah peringatan per risiko dari file JSON (satu peringatan 10049 dan 90004 bisa terdiri dari beberapa jenis, sehingga jumlahnya tidak sama dengan WARN). Pratinjau oleh agent kode di salinan aplikasi (port 5298, 16/11) memberi hasil yang sama: 0 FAIL, 4 WARN, 64 PASS.

### 4.2 Peringatan per risiko (dari file JSON)

| Plugin | Risiko | Peringatan | Sebelum (jumlah URL) | Sesudah (jumlah URL) |
|---|---|---|---:|---:|
| 10038 | Medium | Content Security Policy (CSP) Header Not Set | 5 | hilang |
| 10020 | Medium | Missing Anti-clickjacking Header | 2 | hilang |
| 90004 | Low | Cross-Origin-Embedder-Policy Header Missing or Invalid | 3 | hilang |
| 90004 | Low | Cross-Origin-Opener-Policy Header Missing or Invalid | 3 | hilang |
| 90004 | Low | Cross-Origin-Resource-Policy Header Missing or Invalid | 5 | hilang |
| 10063 | Low | Permissions Policy Header Not Set | 5 | hilang |
| 10021 | Low | X-Content-Type-Options Header Missing | 5 | hilang |
| 10111 | Informational | Authentication Request Identified | 1 | 1 |
| 10049 | Informational | Non-Storable Content | 5 | 5 |
| 10112 | Informational | Session Management Response Identified | 3 | 4 |
| 10049 | Informational | Storable and Cacheable Content | 2 | 3 |
| 10049 | Informational | Storable but Non-Cacheable Content | 5 | 5 |
| 10031 | Informational | User Controllable HTML Element Attribute (Potential XSS) | 3 | 3 |
| | | **Jumlah jenis peringatan per risiko** | **Medium 2, Low 5, Info 6** | **Medium 0, Low 0, Info 6** |

Peringatan Informational yang tersisa bukan kerentanan: 10111/10112 hanya menandai adanya form login dan cookie sesi, 10049 menandai sifat cache konten (jumlah URL berubah karena spider ZAP menemukan URL yang sedikit berbeda, mis. `ReturnUrl`/`returnUrl` dan parameter `?t=` gambar CAPTCHA), dan 10031 dijelaskan di bagian 3. Kesimpulan ST-13: **semua peringatan Medium dan Low hilang setelah perbaikan; tidak ada FAIL sebelum maupun sesudah.**

## 5. Hasil kasus uji keamanan fungsional

Dijalankan otomatis sebagai integration test (`ProyekAkhir.Tests/Integrasi/SecurityTests.cs`). Aplikasi lengkap dijalankan di memori dengan `WebApplicationFactory` dan PostgreSQL 17 asli, pada database sementara `proyekakhir_uji_keamanan` (dibuat lewat migration, dihapus setelah selesai). Agar test bisa login, kode CAPTCHA dibuat tetap **khusus di test**. Pemeriksaan jawaban CAPTCHA dan seluruh aplikasi lainnya tetap kode asli. Keluaran asli ada di `docs/hasil-whitebox.txt` bagian 3: **49 test, 49 lulus, 0 gagal** (16 November 2026).

| ID | Aspek (OWASP Top 10 2021) | Skenario yang dijalankan | Hasil | Status |
|---|---|---|---|---|
| ST-01 | A07 Autentikasi | 5 kali password salah (CAPTCHA benar), lalu password benar | `failed_login_count` = 5, `lockout_end` ±15 menit; password benar ditolak "Akun dikunci sementara…" | Lulus |
| ST-02 | A07 Autentikasi | Email tidak terdaftar; email terdaftar + password salah | Keduanya "Email atau password tidak sesuai." | Lulus |
| ST-03 | A07 Autentikasi | CAPTCHA salah (password salah, lalu password benar) | Ditolak "Kode CAPTCHA tidak sesuai", tidak masuk, `failed_login_count` tetap 0 | Lulus |
| ST-04 | A07 Autentikasi | Kode CAPTCHA yang sudah dipakai dikirim ulang (dengan password benar) | "Kode CAPTCHA kedaluwarsa", tidak masuk | Lulus |
| ST-05 | A01 Kontrol akses | Tanpa login membuka 10 alamat (`/`, Dashboard, Produksi Raw, form tambah Produksi Raw, Timbangan, Jual Material, Kas, Laporan, Pengguna, Activity Log) | Semua diarahkan ke `/Akun/Login` | Lulus |
| ST-06 | A01 Kontrol akses | Kasir dan Admin Operasional membuka Activity Log dan Pengguna | Diarahkan ke halaman "Anda tidak memiliki izin untuk mengakses halaman ini." | Lulus |
| ST-07 | A01 Kontrol akses | Super Admin mengirim POST/DELETE/PUT/GET ke 9 alamat ubah/hapus Activity Log | Semua 404 atau 405 | Lulus |
| ST-08 | A01 Kontrol akses | Akun dinonaktifkan di database saat masih login | Permintaan berikutnya diarahkan ke Login | Lulus |
| ST-09 | A02 Kriptografi | Super Admin menambah pengguna lalu mengganti passwordnya lewat form | `password_hash` berformat hash ASP.NET Core Identity (`AQAAAA…`, PBKDF2) dan cocok dengan password; activity log tidak memuat password asli maupun hash, hanya "(diubah)" | Lulus |
| ST-10 | A03 Injection (SQL) | `' OR '1'='1` (3 variasi) di email dan password login; 3 variasi injeksi di kolom cari pada 11 halaman (Laporan Operasional/Keuangan, Stok, Approval, Approval Aju Kas, Material, Customer, Supplier, Transporter) | Login tidak masuk; semua pencarian 200 tanpa error; tabel `users` tetap ada | Lulus |
| ST-11 | A03 Injection (XSS) | Admin menyimpan `<script>alert(1)</script>` di Keterangan Produksi Raw, lalu membuka daftar | Daftar berisi `&lt;script&gt;…` (ter-encode), tag skrip mentah tidak ada | Lulus |
| ST-12 | A01 / CSRF | POST tanpa anti-forgery token ke Login, tambah Produksi Raw (dengan cookie login sah), dan ubah status pengguna | Ketiganya 400; data tidak tersimpan, status pengguna tidak berubah | Lulus |
| ST-13 | A05 Konfigurasi | ZAP baseline sesudah perbaikan (port 5215, 17/11/2026, dijalankan Copilot) | 0 FAIL, 4 WARN (semua Informational), 64 PASS; peringatan Medium (CSP, anti-clickjacking) dan Low (X-Content-Type-Options, Permissions-Policy, COOP/CORP/COEP) hilang | Lulus |

Tidak ada ST yang gagal pada aplikasi. Satu kali percobaan pertama ST-09 gagal karena kesalahan **di query test** (bukan di aplikasi), lalu query test diperbaiki dan ST-09 lulus.

Pemeriksaan pendukung: semua 52 action POST di aplikasi memakai `[ValidateAntiForgeryToken]` (dihitung dari kode).

## 6. Pemeriksaan di browser (CSP tidak merusak tampilan)

Dijalankan otomatis dengan Playwright + Chromium headless 1194 (dipasang di folder sementara, tidak ikut git) pada salinan aplikasi. Skrip login sebagai Super Admin, Admin Operasional, dan Kasir, membuka semua halaman yang bisa dijangkau dari menu, lalu mencatat pelanggaran CSP dan error console.

| | Kode sebelum (tanpa CSP) | Kode sesudah (dengan CSP) |
|---|---|---|
| Halaman dibuka (3 role + Login) | 105 | 105 |
| Pelanggaran CSP | 0 | 0 |
| Error/peringatan console | 0 | 0 (di luar uji kontrol di bawah) |
| Cek perilaku JavaScript dan login (20 cek) | lulus | lulus |

Perilaku yang dicek: tombol mata password, "Ganti kode" CAPTCHA, isian supplier/jam Produksi Raw, netto Produksi Raw dan Timbangan (termasuk tanda tara > gross), keterangan customer Timbangan, baris dinamis + netto per baris + total Terima Raw dan Pembentukan Base, titik ribuan rupiah Aju Kas, total dan isian jatuh tempo Jual Material, 4 grafik Chart.js dan progress bar target di dashboard.

**Uji kontrol** (membuktikan CSP benar-benar bekerja): skrip inline dan atribut `style` sengaja disisipkan ke halaman Login. Di kode sebelum, skrip itu **berjalan**. Di kode sesudah, skrip itu **diblokir** dan browser mencatat pelanggaran `script-src-elem` dan `style-src-attr`.

## 7. Keputusan baru dari pengerjaan kode

| No | Keputusan | Alasan |
|---|---|---|
| 1 | Header dipasang lewat satu middleware paling awal di pipeline, ditulis tepat sebelum respons dikirim | Supaya berlaku juga untuk file statis, halaman error, dan halaman 404 |
| 2 | Ditambah `Referrer-Policy: strict-origin-when-cross-origin` (tidak diminta ZAP) | Dari checklist keamanan proyek; alamat lengkap beserta kata pencarian tidak dikirim ke situs lain |
| 3 | `X-Frame-Options: DENY` **dan** `frame-ancestors 'none'` dipasang bersamaan | Browser lama hanya mengenal `X-Frame-Options` |
| 4 | Permissions-Policy hanya memuat fitur yang dikenali browser | Fitur yang tidak dikenali menimbulkan peringatan di console |
| 5 | Pembuatan kode CAPTCHA dipindah ke service kecil (`PembuatKodeCaptcha`) yang di test diganti kode tetap (disetujui Baim 16/11) | Jawaban CAPTCHA tersimpan di session server dan tidak bisa dibaca test. Perilaku aplikasi tidak berubah |
| 6 | Integration test memakai PostgreSQL asli di database sementara, bukan database di memori (disetujui Baim 16/11) | Penguncian akun (update bersyarat), nomor tiket, dan `jsonb` activity log tidak didukung database di memori |
| 7 | Cookie login/session tidak dipaksa `Secure` | Aplikasi lokal berjalan di HTTP. Untuk penggunaan nyata dengan HTTPS, `Secure` sebaiknya diaktifkan (HSTS sudah aktif di luar mode Development) |
| 8 | Tanpa JavaScript, progress bar target kosong, tetapi persentasenya tetap tampil sebagai teks | Gaya inline tidak diizinkan CSP |

## 8. Batasan pengujian

- ZAP baseline hanya memindai halaman tanpa login (Login, `/`, gambar CAPTCHA, file statis), karena semua halaman lain wajib login dan login wajib CAPTCHA. Halaman setelah login diuji lewat ST-01 s.d. ST-12 dan pemeriksaan browser (bagian 6).
- ZAP baseline bersifat pasif (hanya mengamati respons), bukan serangan aktif.
- Pengujian dilakukan di komputer lokal dengan HTTP. HSTS dan cookie `Secure` belum bisa diuji tanpa HTTPS.
- Pemeriksaan browser memakai Chromium headless. Safari dan Firefox belum dicek.

## 9. Bagian laporan yang kemungkinan perlu disesuaikan

Cari di naskah, jangan mengarang nomor:
- Rancangan pengujian (subbab rancangan pengujian di Bab 3): tambah Security Testing sebagai pengujian keempat (OWASP ZAP + kasus uji ST-xx).
- Hasil pengujian (Bab 4): tabel perbandingan ZAP (bagian 4), tabel ST-xx (bagian 5), batasan (bagian 8).
- Bila ada tabel lingkungan pengujian: tambah OWASP ZAP (`zaproxy/zap-stable`, Docker), Microsoft.AspNetCore.Mvc.Testing 10.0.4, Playwright/Chromium headless.
- Jumlah test kini **264** (195 sebelumnya + 20 unit test header + 49 integration test keamanan). WB-01 s.d. WB-09 tidak berubah.
