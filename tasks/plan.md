# Rencana Implementasi: SI Operasional Produksi & Penjualan Batu Andesit

## Ringkasan

Membangun aplikasi ASP.NET Core MVC + PostgreSQL sesuai `docs/SPESIFIKASI_SISTEM.md` (RAD Tahap 2).
Rencana ini memecah 11 fase di spesifikasi bagian 8 menjadi tugas kecil (ukuran XS–M) yang masing-masing
bisa dikerjakan, di-build, dan diverifikasi dalam satu langkah. Rincian tugas ada di `tasks/todo.md`.

**Sumber kebenaran:** `docs/SPESIFIKASI_SISTEM.md` (dan Laporan Akhir PA draf 31 sejak 2026-11-02; sebelumnya draf 23 dan draf 21).
Checklist fase di spesifikasi bagian 8 tetap dicentang setelah satu fase selesai; `tasks/todo.md` adalah rincian per tugas.

## Kondisi awal (diperiksa 2026-10-21)

| Item | Status |
|---|---|
| Project MVC `net10.0`, `dotnet build` | Ada, build terakhir sukses |
| `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.3 | Terpasang |
| `Program.cs` → `AddDbContext` + `UseNpgsql` | Sudah |
| `appsettings.json` → `DefaultConnection` | Ada, **berisi password** (akan dipindah ke user-secrets) |
| `Data/ApplicationDbContext.cs` | Ada, belum ada `DbSet` |
| `Microsoft.EntityFrameworkCore.Design` | Belum |
| `dotnet-ef` | Belum terpasang |
| Migration | Belum ada |
| Git | Belum `git init` |
| Docker daemon | **Tidak berjalan** saat diperiksa |

## Keputusan arsitektur

- **Satu migration awal `InitialSchemaTahap2`** untuk seluruh skema (sesuai spesifikasi), bukan `BuatTabelPegawai`.
  Tabel `pegawai` tidak ada di bagian 5, dan "data karyawan" di luar ruang lingkup (bagian 2.3).
- **Logika bisnis di `Services/`**, controller tipis. Validasi yang diuji whitebox dibuat sebagai kelas murni
  (`TerimaRawValidator`, `TiketValidator`, `MutasiBuilder`) agar bisa diuji tanpa database.
- **`mutasi_stok` satu-satunya sumber saldo** (BR-30). Karena itu halaman Stok dibangun *sebelum* modul transaksi,
  supaya setiap modul baru langsung bisa dicek pengaruhnya ke saldo.
- **Pola CRUD dibuat sekali di Material**, lalu disalin ke Customer/Supplier/Transporter.
- **Audit otomatis di `SaveChangesAsync`** (spesifikasi 2.2): `created_at`/`updated_at` (UTC) dan
  `created_by`/`updated_by` dari claim `NameIdentifier` lewat `IHttpContextAccessor`. Sebelum ada login (Fase 1),
  tidak ada user sehingga kolom `*_by` belum bisa diisi; baru terbukti di Fase 2+.

## Daftar tugas (indeks)

Ukuran: XS = 1 file, S = 1–2 file, M = 3–5 file.

### Fase 0 – Persiapan
- [x] 0.1 Nyalakan Docker & cek database (XS)
- [x] 0.2 Git init + commit awal (XS)
- [x] 0.3 Pasang EF Design + dotnet-ef (XS)
- [x] 0.4 Pindahkan connection string ke user-secrets (S)
- [x] 0.5 `Format.cs` + konstanta `Roles` (S)
- [ ] **Checkpoint 0**

### Fase 1 – Model, DbContext, migration
- [x] 1.1 Enum + converter snake_case (S)
- [x] 1.2 Entity master (M)
- [x] 1.3 Entity produksi & stok (M)
- [x] 1.4 Entity timbangan & keuangan (M)
- [x] 1.5 Konfigurasi `ApplicationDbContext` (S)
- [x] 1.6 Audit di `SaveChangesAsync` (S)
- [x] 1.7 Seed material + Super Admin (S)
- [x] 1.8 Migration `InitialSchemaTahap2` + verifikasi psql (S)
- [ ] **Checkpoint 1** – koneksi database terbukti

### Fase 2 – Autentikasi & pengguna
- [x] 2.1 Cookie auth + filter global (S)
- [x] 2.2 Login / Logout / AksesDitolak (M)
- [x] 2.3 `_Layout` menu per role + Dashboard kosong (S)
- [x] 2.4 Pengelolaan pengguna (M)
- [x] **Checkpoint 2** – T001–T007 (T008–T013 menunggu halaman di Fase 4–8)

### Fase 3 – Data master & target
- [x] 3.1 CRUD Material (pola acuan) (M)
- [x] 3.2 CRUD Customer (M)
- [x] 3.3 CRUD Supplier (M)
- [x] 3.4 CRUD Transporter (M)
- [x] 3.5 CRUD Target + BR-27 (M)
- [x] **Checkpoint 3**

### Fase 4 – Inti stok
- [x] 4.1 Kelas murni: `TerimaRawValidator`, `MutasiBuilder` + project test (S)
- [x] 4.2 `StokService` (S)
- [x] 4.3 Halaman Stok: saldo, mutasi, saldo awal (M)
- [x] 4.4 Produksi Raw (M)
- [x] 4.5 Produksi Tanah (M)
- [x] 4.6 Terima Raw (M)
- [x] 4.7 Pembentukan Base (M)
- [x] 4.8 Nopol truk di Produksi Raw (S) — tambahan 2026-10-25
- [x] **Checkpoint 4** – saldo cocok dengan hitungan manual

### Fase 5 – Timbangan
- [x] 5.1 `TiketValidator` + `TimbanganService` (S)
- [x] 5.2 Halaman Timbangan dengan tab jenis keluar (M)
- [x] **Checkpoint 5**

### Fase 6 – Jual Material, approval, piutang
- [x] 6.1 Generator nomor transaksi (S)
- [x] 6.2 Tiket tersedia + buat Jual Material (M)
- [x] 6.3 Ubah / hapus / ajukan ulang (S)
- [x] 6.4 Approval penjualan (M)
- [x] 6.5 Piutang (S)
- [x] **Checkpoint 6**

### Fase 7 – Kas & aju kas
- [x] 7.1 CRUD Aju Kas (M)
- [x] 7.2 Approval aju kas + refund (S)
- [x] 7.3 Laporan kas + transaksi manual (M)
- [x] **Checkpoint 7**

### Fase 8 – Dashboard & laporan
- [x] 8.1 Kartu dashboard (M)
- [x] 8.2 Grafik Chart.js (S)
- [x] 8.3 Laporan operasional + ekspor CSV (M)
- [x] 8.4 Laporan penjualan & keuangan (M)
- [x] **Checkpoint 8**

### Fase 9 – Whitebox testing
- [x] 9.1 Project xUnit + WB-01 s.d. WB-09 (M)

### Fase 10 – Perapihan
- [ ] 10.1 Uji manual alur per role
- [x] 10.2 Rapikan tampilan (sisi kode; visual menunggu masukan Baim)
- [x] 10.3 Data contoh demo (seed terpisah, bisa dihapus)

### Fase 11 – Penyesuaian draf 23 (2026-10-27)
> Catatan 2026-10-29: bagian Batu Kotor `non_stok` (BR-34, T085, grafik dan rincian Batu Kotor) **dibatalkan** oleh Tugas 12.8 — Batu Kotor = Raw. Centang di bawah adalah riwayat.
- [x] 11.1 Data master hanya Super Admin
- [x] 11.2 Material Batu Kotor (`non_stok`): enum, seed, kunci
- [x] 11.3 Timbangan Batu Kotor tanpa mutasi (BR-34)
- [x] 11.4 `non_stok` dilarang di Terima Raw/Base/saldo awal, disembunyikan dari Stok
- [x] 11.5 Dashboard & laporan Jual Material memisahkan Batu Kotor
- [x] 11.6 Unit test T085 + regresi, panduan uji manual, data demo
- [x] 11.7 Dashboard: kartu saldo per material (otomatis untuk material baru)
- [x] 11.8 Dashboard: grafik Batu Kotor harian

### Fase 12 – Perbaikan hasil uji manual Baim (2026-10-27)
- [x] 12.1 Titik ribuan isian rupiah
- [x] 12.2 Petunjuk Terima Raw / Base yang jelas
- [x] 12.3 Kolom cari Laporan, Stok, Approval
- [x] 12.4 Ekspor Excel .xlsx menggantikan CSV
- [x] 12.5 Nomor tiket Timbangan otomatis (migration)
- [x] 12.6 Gross/tara/netto Produksi Raw & Tanah (migration)
- [x] 12.7 Gross/tara/netto per baris Terima Raw & Pembentukan Base (migration)
- [x] 12.8 Batu Kotor = Raw: material BTK/`non_stok` dihapus (migration)

### Fase 13 – Iterasi 5 (draf 31, 2026-11-02)
- [x] 13.1 Tombol tampilkan/sembunyikan password (XS)
- [x] 13.2 Nama dan logo PT ITB di header (XS)
- [x] 13.3 Migration lockout + `activity_logs` (S)
- [x] 13.4 Penguncian akun sementara (S)
- [x] 13.5 CAPTCHA buatan sendiri (M)
- [x] 13.6 Activity log otomatis di `SaveChanges` (M)
- [x] 13.7 Activity log approve/tolak dan tandai lunas (S)
- [x] 13.8 Halaman Activity Log Super Admin (M)
- [x] 13.9 Panduan uji manual, dokumen, log progres (S)
- [x] **Checkpoint 13**

**Keputusan arsitektur Fase 13:**
- Activity log dibuat di `ApplicationDbContext` (tempat `IsiAudit`): perubahan dibaca dari `ChangeTracker` sebelum disimpan, lalu baris log ditambahkan **setelah** simpan pertama (supaya `id` data baru sudah ada) dan disimpan dalam transaksi yang sama. Bila pemanggil belum membuka transaksi, `SaveChanges` membukanya sendiri.
- Approve/tolak Jual Material, approve/tolak aju kas, dan tandai lunas piutang memakai `ExecuteUpdateAsync` (update bersyarat, tidak lewat `ChangeTracker`), jadi dicatat eksplisit lewat satu method bersama.
- Aturan "kolom apa yang dicatat" dibuat kelas murni agar bisa diuji tanpa database (pola sama dengan `MutasiBuilder`).
- CAPTCHA tanpa paket tambahan: angka digambar sebagai garis SVG (bukan teks), sehingga kode tidak bisa dibaca langsung dari HTML. Jawaban disimpan di session (`AddSession`), sekali pakai.

### Fase 14 – Security Testing (2026-11-16)
Pesan: `docs/PESAN_SECURITY_TESTING.md`. ZAP sebelum: 0 FAIL, 9 WARN, 59 PASS.
- [x] 14.1 Pindahkan skrip inline ke file `wwwroot/js/` (S)
- [x] 14.2 Ganti atribut `style` dengan class CSS (XS)
- [x] 14.3 Middleware header keamanan (S)
- [x] 14.4 Password tidak kembali ke `value` + periksa halaman tanpa pelanggaran CSP (S)
- [x] 14.5 Fondasi integration test: `WebApplicationFactory`, database uji, CAPTCHA tetap (M)
- [x] 14.6 Kasus uji ST-01 s.d. ST-12 (M)
- [x] 14.7 ZAP baseline sesudah dan perbandingan (ST-13) (XS)
- [x] 14.8 Dokumen progres, panduan, whitebox, log (S)
- [x] **Checkpoint 14**

**Keputusan arsitektur Fase 14 (dikonfirmasi Baim 2026-11-16, pertanyaan 8–11):**
- Header keamanan dipasang di **satu middleware** `Helpers/HeaderKeamanan.cs` (dipanggil `app.UseHeaderKeamanan()`), diletakkan paling awal di pipeline supaya berlaku juga untuk file statis, halaman error, dan halaman status 404/400. Nilai header ditulis sebagai konstanta di satu tempat, sehingga test dan dokumen mengutip sumber yang sama.
- CSP persis seperti pesan: `default-src 'self'; script-src 'self'; style-src 'self'; img-src 'self' data:; frame-ancestors 'none'; form-action 'self'; base-uri 'self'; object-src 'none'`. **Tanpa `'unsafe-inline'` dan tanpa nonce**: semua skrip menjadi file statis.
- Data grafik dashboard dikirim dalam `<script type="application/json" id="data-dashboard">` (blok data, tidak dijalankan browser sehingga tidak dihalangi CSP), lalu dibaca `JSON.parse` di `wwwroot/js/dashboard.js`. Isinya tetap dari `Json.Serialize` (meng-encode `<` sehingga aman dari penutupan tag).
- Lebar progress bar (nilai dihitung server) diatur skrip lewat `element.style.width` dari `data-persen`. Mengubah gaya lewat JavaScript (CSSOM) tidak dihalangi `style-src 'self'`; yang dihalangi hanya atribut `style="..."` dan tag `<style>`. Persentase tetap tampil sebagai teks bila JavaScript mati.
- `<script type="importmap"></script>` kosong di `_Layout` dihapus: tidak dipakai, dan sebagai skrip inline akan memunculkan pelanggaran CSP.
- Tambahan dari `.agents/references/security-checklist.md`: `Referrer-Policy: strict-origin-when-cross-origin` (dilaporkan sebagai keputusan baru). HSTS sudah aktif di luar Development, tidak diubah. Cookie login/session tetap `HttpOnly` + `SameSite=Lax` bawaan; `Secure` wajib tidak dipaksakan karena aplikasi lokal berjalan di HTTP.
- Integration test memakai `WebApplicationFactory<Program>` (paket `Microsoft.AspNetCore.Mvc.Testing` versi 10.0.x **di project test saja**). Aplikasi hanya perlu satu baris `public partial class Program;` agar kelas `Program` terlihat dari project test.
- Database integration test: **PostgreSQL asli, bukan InMemory**, karena update bersyarat (`ExecuteUpdate`) penguncian akun, sequence nomor tiket, dan `jsonb` activity log tidak didukung InMemory. Database terpisah `proyekakhir_uji_keamanan` di container yang sama, dibuat lewat migration saat test mulai dan dihapus saat selesai. Fixture **menolak berjalan** bila nama database sama dengan `proyekakhir`.
- CAPTCHA saat test: jawaban tersimpan di session server dan tidak bisa dibaca dari luar. Usulan: pembuatan kode CAPTCHA dipindah ke service kecil yang didaftarkan di DI (`PembuatKodeCaptcha`), lalu di test diganti dengan kode tetap. Perilaku aplikasi tidak berubah. Pemeriksaan jawaban (`Captcha.Cocok`) tetap kode asli.

### Fase 15 – Bahan Bab 4 Laporan (draf 35, 2026-11-17)
Permintaan Baim: bahan 4.1, 4.2, flow graph + V(G) whitebox, 4.5 UAT, berurutan. Tidak mengubah kode aplikasi.
- [x] 15.1 Flow graph dan V(G) 4 unit whitebox (S)
- [x] 15.2 Tangkapan layar Hasil Implementasi (4.1) (M)
- [x] 15.3 Black Box T001–T085 (4.2) (M, cara menunggu pertanyaan 12)
- [x] 15.4 Kuesioner dan rekap UAT (4.5) (S) — formulir siap, data responden belum ada
- [ ] 15.5 Pesan bahan Bab 4 untuk Claude penulis laporan (XS)
- [x] 15.6 Perbaikan hasil Black Box: pesan validasi Indonesia (T018), pesan negatif di baris dinamis (T032) (S)
- [ ] **Checkpoint 15**

**Keputusan teknis Fase 15 (dikonfirmasi Baim 2026-11-17, pertanyaan 12–14):**
- Flow graph dibuat dari kode asli `TerimaRawValidator.Validasi`, `TiketValidator.BolehDipakai`, `MutasiBuilder.UntukTerimaRaw`, dan `MutasiBuilder.UntukPembentukanBase`: node diberi nomor pada baris kode, V(G) dihitung dua cara (E − N + 2 dan jumlah percabangan + 1), lalu setiap jalur independen dipasangkan dengan WB-xx. **Bila jumlah jalur independen tidak sama dengan 9 jalur WB di Tabel 3.29, dilaporkan apa adanya** (bisa perlu test tambahan atau penyesuaian Tabel 3.29). Gambar berupa SVG yang dirender ke PNG dengan Chromium headless (graphviz tidak terpasang).
- Tangkapan layar diambil dengan Playwright dari salinan aplikasi (port 5299) dan **salinan** database utama yang diisi data demo (`demo isi`, 1 Sep – 25 Okt 2026), ukuran layar 1366 × 768 (desktop). Database utama tidak disentuh. Disimpan di `docs/gambar-bab4/` beserta daftar keterangan gambar.
- Kuesioner UAT tidak mengubah isi Tabel 3.31 (19 pernyataan) dan skala Tabel 3.32; rekap memakai rumus persentase di Bab 2. Jawaban responden hanya diisi dari kuesioner yang benar-benar terkumpul.

## Risiko dan mitigasi

| Risiko | Dampak | Mitigasi |
|---|---|---|
| Koneksi ke PostgreSQL belum pernah terbukti dari aplikasi | Tinggi | Tugas 1.8 adalah bukti pertama; jangan lanjut Fase 2 sebelum `\dt` cocok |
| Docker daemon mati / container hilang | Tinggi | Tugas 0.1 cek dulu; **jangan** buat ulang container atau hapus volume tanpa izin |
| Versi `dotnet-ef` / EF Design tidak cocok dengan EF Core 10 dari Npgsql | Sedang | Patok versi mayor 10, cek `dotnet ef --version` |
| Culture server (mis. en-ID di Mac Baim) membaca titik sebagai pemisah ribuan → angka salah 100x | Tinggi | **Terjadi di 3.5, sudah diperbaiki**: `UseRequestLocalization` InvariantCulture. Setiap input decimal baru diuji dengan nilai berkoma (mis. 5000.50) |
| Kesalahan nama kolom/tipe → beda dengan Lampiran B | Tinggi | Satu fungsi `ToSnakeCase` + bandingkan hasil `\d nama_tabel` dengan bagian 5 |
| Saldo stok salah karena mutasi tidak dihapus/ditulis ulang saat edit | Tinggi | Semua lewat `StokService` dalam satu DB transaction (BR-31); halaman Stok dibuat lebih awal (4.3) |
| Bug validasi baru ketahuan di Fase 9 | Sedang | Kelas murni sudah ada di 4.1/5.1; pertimbangkan membuat project test lebih awal (lihat pertanyaan) |
| Password/rahasia ikut ter-commit | Sedang | 0.4 dikerjakan sebelum commit yang berisi konfigurasi baru; cek `git diff` sebelum commit |
| Activity log memperlambat simpan atau gagal sebagian | Sedang | Log disimpan di transaksi yang sama; bila gagal, perubahan data ikut batal. Uji dengan transaksi stok (Terima Raw) dan approval |
| Password atau hash bocor ke activity log | Tinggi | Daftar kolom terlarang di kelas murni + unit test; cek isi `jsonb` di salinan database |
| Super Admin terkunci dan tidak ada yang bisa membuka | Sedang | Kunci otomatis habis 15 menit; tidak ada buka kunci manual (di luar laporan) |
| Session hilang (aplikasi restart) saat form login terbuka | Rendah | Pesan "Kode CAPTCHA kedaluwarsa" + kode baru, bukan error |
| CSP memblokir skrip, grafik, atau tampilan setelah diaktifkan | Tinggi | Pindahkan skrip dan gaya dulu (14.1, 14.2), baru aktifkan CSP (14.3); cek tidak ada `<script>` tanpa `src` dan `style="` di `Views/`; console browser asli dicek Baim |
| COEP `require-corp` memblokir sumber daya | Rendah | Semua skrip, CSS, gambar, dan font berasal dari origin sendiri; bila ada yang terblokir, lapor ke Baim dulu, tidak diam-diam dilonggarkan |
| Integration test menyentuh database utama | Tinggi | Database uji bernama lain; fixture menolak berjalan bila namanya `proyekakhir`; dihapus setelah test |
| Hasil ZAP sesudah tidak sebanding dengan sebelum | Sedang | Perintah, konfigurasi, dan target sama (`host.docker.internal:5215`, aplikasi Baim) |
| Hasil uji keamanan ditulis tanpa dijalankan | Tinggi | Setiap ST-xx di dokumen merujuk nama test atau keluaran asli; yang tidak dijalankan ditulis "belum dijalankan" |

## Pertanyaan terbuka (perlu jawaban Baim)

1. ~~Pegawai vs spesifikasi~~ **Diputuskan 2026-10-21:** ikuti spesifikasi, migration `InitialSchemaTahap2`, tanpa `pegawai`.
2. ~~Jumlah tabel~~ **Terverifikasi 2026-10-21 dengan Lampiran B draf 21: 18 tabel database**, sama persis dengan
   bagian 5 spesifikasi. Lampiran B memang berisi 19 tabel Word, tetapi tabel pertama adalah daftar isi
   (No / Nama Tabel / Kelompok Data), bukan tabel database. Hasil `\dt` di tugas 1.8: 18 tabel + `__EFMigrationsHistory`.
3. ~~**BR-28**~~ **Dikonfirmasi Baim 2026-10-25:** realisasi target = Produksi Raw sumber tambang saja; Raw supplier tampil terpisah sebagai informasi.
4. ~~Project test lebih awal?~~ **Diputuskan 2026-10-21: boleh.** Project `~/Developer/CSharp/ProyekAkhir.Tests` dibuat di tugas 4.1; WB-04/WB-05 ditambahkan di 5.1; Fase 9 tinggal merapikan dan menyimpan output.

5. **Data master: hapus atau nonaktif? Diputuskan 2026-10-21: Nonaktifkan/Aktifkan saja** (ikut spesifikasi bagian 6), tanpa tombol hapus. **Tindakan Baim:** revisi Lampiran A use case Kelola Data Master skenario 4 ("Menghapus data master") menjadi menonaktifkan.
6. **Kategori material. Diputuskan 2026-10-21: Raw dan Tanah dikunci.** Material baru hanya kategori `olahan` atau `base` (kelompok otomatis `sub`). Kode, kelompok, dan kategori material yang sudah ada tidak bisa diubah, hanya nama dan status. Material berkategori raw/tanah tidak bisa dinonaktifkan (dibutuhkan BR-30 dan BR-09).
7. ~~**Nopol untuk Raw dari supplier?**~~ **Diputuskan Baim 2026-10-25: ya, perlu dicatat.** Perubahan skema `produksi_raw` (kolom `nopol`) + migration baru; Lampiran B perlu direvisi Baim. Diputuskan: wajib untuk tambang maupun supplier (tugas 4.8, selesai). (2026-10-21) Perusahaan minta nopol (plat BM) tercatat. Nopol **sudah** ada di tiket Timbangan (Lampiran B `timbangan.nopol`, BR-11 wajib) untuk semua material keluar. **Perlu dikonfirmasi Baim ke perusahaan:** apakah truk yang membawa Raw **masuk** dari supplier juga perlu dicatat nopolnya? Jika ya, ini perubahan skema (`produksi_raw`) dan Lampiran B.
8. ~~Integration test~~ **Diputuskan Baim 2026-11-16: boleh** membuat database uji `proyekakhir_uji_keamanan` (dibuat dan dihapus otomatis). Pertanyaan semula: boleh membuat database uji terpisah `proyekakhir_uji_keamanan` di container `db-proyekakhir` (dibuat dan dihapus otomatis oleh test)? Alternatifnya ST-xx hanya dijalankan manual oleh Baim dengan panduan bagian H.
9. ~~CAPTCHA di test~~ **Diputuskan Baim 2026-11-16: ya**, service DI dengan kode tetap di test. Pertanyaan semula: boleh pembuatan kode CAPTCHA dipindah ke service DI kecil agar test bisa memakai kode tetap (perilaku aplikasi sama)?
10. ~~Scan ZAP sesudah~~ **Diputuskan Baim 2026-11-16: agent menjalankan**; **diubah 2026-11-17 (arahan Claude lokal): scan resmi dijalankan Copilot**, agent mengolah hasil JSON-nya. Pertanyaan semula: dijalankan Baim di aplikasinya (port 5215, sama dengan scan sebelum), atau agent menjalankannya dengan perintah yang sama?
11. ~~Pemeriksaan browser~~ **Diputuskan Baim 2026-11-16: agent memasang Playwright + Chromium di folder sementara** (scratchpad, tidak ikut git). Pertanyaan semula: di Mac ini belum ada browser headless. Pemeriksaan console CSP dilakukan Baim di browser asli (agent memberi daftar halaman), atau agent memasang Playwright + Chromium di scratchpad untuk memeriksanya otomatis?
12. ~~Black Box~~ **Diputuskan Baim 2026-11-17: (b)** agent menjalankan T001–T085 otomatis dan mencatat hasil sebenarnya + tangkapan layar; Baim memeriksa dan memutuskan Berhasil/Gagal. Pengecualian atas spesifikasi bagian 0 aturan 5, khusus Fase 15. **Tambahan Baim 17/11: agent juga menentukan Berhasil/Gagal dari hasil yang teramati; Baim tetap mengecek mandiri.** Pertanyaan semula: spesifikasi bagian 0 aturan 5 menyatakan agent tidak mengisi hasil Black Box. Pilih: (a) Baim menjalankan manual dengan formulir dan panduan dari agent; (b) agent menjalankan T001–T085 secara otomatis (Playwright, salinan database) dan mencatat hasil sebenarnya + tangkapan layar per kasus, lalu Baim memeriksa dan memutuskan Berhasil/Gagal; (c) gabungan.
13. ~~UAT~~ **Diputuskan Baim 2026-11-17: 4 responden** (1 Kasir, 2 Admin Operasional, 1 Super Admin). Bentuk tidak disebut → agent memakai dokumen cetak .docx + rekap Excel. Pertanyaan semula: siapa respondennya (jumlah per role) dan bentuk kuesioner: Google Form, dokumen cetak (.docx), atau keduanya?
14. ~~Gambar 4.1~~ **Diputuskan Baim 2026-11-17: tampilan desktop** dengan data demo. Pertanyaan semula: cukup data demo (1 Sep – 25 Okt 2026) dan tampilan desktop, atau perlu juga tampilan ponsel?
