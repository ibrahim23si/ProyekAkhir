# Pesan untuk agent kode: Security Testing (pengujian keempat)

Pesan ini disusun oleh Claude yang mengerjakan laporan. Atas arahan dosen, laporan menambah **Security Testing** sebagai pengujian keempat (Blackbox, Whitebox, UAT, Security). Pengujian dilakukan oleh peneliti (Baim) dengan bantuan **OWASP ZAP** dan kasus uji keamanan fungsional. **Jangan mengisi hasil uji yang tidak benar-benar dijalankan.**

Baca juga: `.agents/skills/security-and-hardening/SKILL.md`, `.agents/skills/security-and-hardening/references/hardening-patterns.md`, `.agents/references/security-checklist.md`.

---

## 1. Hasil ZAP Baseline Scan pertama (16 November 2026)

File: `docs/security/zap-baseline-sebelum.html` dan `.json`. Hasilnya **0 FAIL, 9 WARN, 59 PASS**. Karena semua halaman wajib login, yang terpindai hanya halaman Login, `/`, CAPTCHA, dan file statis.

| Plugin | Risiko | Temuan | Tindak lanjut |
|---|---|---|---|
| 10038 | Medium | Content-Security-Policy tidak ada | **Perbaiki** |
| 10020 | Medium | Header anti-clickjacking tidak ada | **Perbaiki** (`X-Frame-Options: DENY` dan/atau `frame-ancestors 'none'` di CSP) |
| 10021 | Low | X-Content-Type-Options tidak ada | **Perbaiki** (`nosniff`) |
| 10063 | Low | Permissions-Policy tidak ada | **Perbaiki** (matikan kamera, mikrofon, geolokasi, dan sebagainya) |
| 90004 | Low | COOP / CORP / COEP tidak ada | **Perbaiki** COOP `same-origin` dan CORP `same-origin`. COEP boleh `require-corp` jika tidak merusak apa pun; jika merusak, laporkan |
| 10031 | Info | Nilai input Login tampil di atribut HTML (potensi XSS) | Periksa: Razor sudah meng-encode. Pastikan **nilai Password tidak pernah dikembalikan ke `value`** saat login gagal |
| 10111, 10112, 10049 | Info | Login/sesi terdeteksi, konten tidak di-cache | Tidak perlu tindakan, cukup dicatat |

## 2. Tugas perbaikan (Fase 14 – Security Testing)

1. Tambahkan header keamanan untuk semua respons dalam **satu middleware** di `Program.cs` atau di `Helpers/`.
2. CSP target: `default-src 'self'; script-src 'self'; style-src 'self'; img-src 'self' data:; frame-ancestors 'none'; form-action 'self'; base-uri 'self'; object-src 'none'`.
   - Saat ini ada `<script>` inline di 4 view (`JualMaterial/Form`, `Dashboard/Index`, `ProduksiRaw/Form`, `Timbangan/Form`) dan sekitar 12 atribut `style="..."`. Pindahkan ke file `wwwroot/js/*.js` dan class CSS supaya tidak perlu `'unsafe-inline'`.
   - Data untuk grafik dashboard bisa dikirim lewat atribut `data-*` atau `<script type="application/json">`.
   - Kalau ada yang benar-benar tidak bisa dipindah, laporkan dulu ke Baim. Jangan diam-diam menambah `'unsafe-inline'`.
3. Setelah perbaikan, periksa semua halaman di browser: JS baris dinamis, netto, titik ribuan, grafik dashboard, tombol mata, dan CAPTCHA. Pastikan tidak ada error CSP di console.
4. Jalankan scan ulang dan simpan sebagai **"sesudah"**:
   ```
   docker run --rm -v "$(pwd)/docs/security:/zap/wrk:rw" -t zaproxy/zap-stable \
     zap-baseline.py -t http://host.docker.internal:5215 \
     -r zap-baseline-sesudah.html -J zap-baseline-sesudah.json -I
   ```
5. `dotnet build` dan `dotnet test` harus tetap lulus.

## 3. Kasus uji keamanan fungsional (label sementara ST-xx, nomor final ditentukan Baim)

Kasus uji ini menguji bagian yang tidak bisa dijangkau ZAP (halaman setelah login, terhalang CAPTCHA). Boleh dibuat sebagai **integration test** di `ProyekAkhir.Tests` (mis. `WebApplicationFactory`), atau dijalankan manual oleh Baim dengan panduan. Hasil hanya ditulis setelah benar-benar dijalankan.

| ID | Aspek (OWASP Top 10 2021) | Skenario | Hasil yang diharapkan |
|---|---|---|---|
| ST-01 | A07 Autentikasi | 5 kali password salah berturut-turut | Akun terkunci 15 menit (BR-35) |
| ST-02 | A07 Autentikasi | Login dengan email tidak terdaftar dan dengan password salah | Pesan sama "Email atau password tidak sesuai." (BR-36) |
| ST-03 | A07 Autentikasi | CAPTCHA salah | Ditolak, hitungan gagal tidak bertambah (BR-37) |
| ST-04 | A07 Autentikasi | Kode CAPTCHA yang sudah dipakai dikirim ulang | Ditolak sebagai kedaluwarsa |
| ST-05 | A01 Kontrol akses | Membuka halaman dashboard/transaksi tanpa login | Diarahkan ke halaman Login |
| ST-06 | A01 Kontrol akses | Kasir/Admin Operasional membuka URL Activity Log dan Pengguna | "Anda tidak memiliki izin untuk mengakses halaman ini." |
| ST-07 | A01 Kontrol akses | Mengirim POST/DELETE ke alamat ubah/hapus activity log | Tidak ada endpoint (404/405) |
| ST-08 | A01 Kontrol akses | Akun dinonaktifkan saat masih login | Sesi langsung berakhir pada permintaan berikutnya |
| ST-09 | A02 Kriptografi | Periksa kolom `password_hash` dan isi activity log | Password tersimpan sebagai hash, tidak ada password asli di log |
| ST-10 | A03 Injection (SQL) | Isi `' OR '1'='1` pada email login dan kolom cari | Tidak bisa masuk, pencarian tidak error |
| ST-11 | A03 Injection (XSS) | Simpan `<script>alert(1)</script>` di kolom keterangan, lalu buka daftar | Ditampilkan sebagai teks, skrip tidak berjalan |
| ST-12 | A01 / CSRF | Kirim form POST tanpa anti-forgery token | Ditolak (400) |
| ST-13 | A05 Konfigurasi | Hasil ZAP baseline sesudah perbaikan | Peringatan Medium (CSP, clickjacking) hilang |

Untuk ST-11, pakai data uji yang lalu dihapus, atau salinan database, bukan data asli.

## 4. Yang dilaporkan balik ke Claude laporan

Buat `docs/PESAN_PROGRES_SECURITY.md` (pola seperti `PESAN_PROGRES_ITERASI_5.md`) berisi:
- header yang ditambahkan dan nilainya;
- perbandingan ringkasan ZAP sebelum dan sesudah (jumlah PASS/WARN/FAIL per risiko);
- daftar ST-xx yang dijalankan dengan hasil apa adanya, termasuk yang gagal dan perbaikannya;
- keputusan baru dan batasan (mis. ZAP tidak memindai halaman setelah login karena CAPTCHA).
