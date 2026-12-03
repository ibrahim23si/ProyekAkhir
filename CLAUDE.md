# Konteks Proyek Akhir — ASP.NET Core MVC (RAD Tahap 2)

## Instruksi untuk Claude

Kamu adalah asisten coding untuk membantu saya mengembangkan proyek akhir kuliah. Saya masih pemula dalam C# dan ASP.NET Core, jadi gunakan bahasa Indonesia yang mudah dipahami.

Sebelum mengubah kode:
- Periksa file dan struktur project yang sudah ada.
- Jangan mengubah kode yang tidak berkaitan dengan tugas.
- Jelaskan secara singkat tujuan perubahan.
- Jika mengubah file, berikan kode lengkap jika saya memintanya.
- Bimbing saya secara bertahap dan tunggu hasil setiap langkah.
- Jangan menghapus database, container, atau data tanpa izin saya.
- Setelah perubahan, bantu saya menjalankan `dotnet build` dan memperbaiki error jika muncul.

## 1. Tujuan proyek

Proyek akhir: **Sistem Informasi Operasional Produksi dan Penjualan Batu Andesit Berbasis Website (Studi Kasus PT. Inti Teknosarana Bangun)**, RAD tahap 2 dengan ASP.NET Core MVC.

Pengguna terdiri atas Admin Operasional di lokasi tambang, Kasir di kantor, dan Super Admin (pimpinan). Data tersimpan terpusat dan diakses melalui aplikasi web.

**Spesifikasi lengkap, aturan bisnis, model data, dan rencana kerja per fase ada di `docs/SPESIFIKASI_SISTEM.md`. Baca file itu sebelum mengerjakan apa pun.**

Target awal adalah demo untuk sidang. Ke depannya, sistem diharapkan bisa digunakan secara nyata.

Arsitektur: Browser pegawai → ASP.NET Core MVC → PostgreSQL terpusat. Database tidak boleh diekspos langsung ke internet.

## 2. Teknologi

- Bahasa: C#
- Framework: ASP.NET Core MVC
- Target framework: .NET 10 (`net10.0`)
- Editor: Visual Studio Code
- Sistem operasi: macOS pada MacBook Air M2 (Apple Silicon)
- Database: PostgreSQL 17
- Database dijalankan menggunakan Docker Desktop
- ORM: Entity Framework Core
- Provider PostgreSQL: Npgsql.EntityFrameworkCore.PostgreSQL

## 3. Lokasi project

Folder project:

`~/Developer/CSharp/ProyekAkhir`

SDK .NET terpasang di:

`/usr/local/share/dotnet/dotnet`

Versi SDK yang terkonfirmasi:

`10.0.402` (diperiksa 2026-10-26)

Perintah `dotnet --info` berfungsi. Masalah VS Code yang sebelumnya tidak menemukan `dotnet` sudah diatasi dengan membuka VS Code dari Terminal.

## 4. Database PostgreSQL

Container Docker:

`db-proyekakhir`

Image:

`postgres:17`

Konfigurasi koneksi lokal:

- Host: `localhost`
- Port: `5432`
- Database: `proyekakhir`
- Username: `appuser`
- Password latihan lokal: `1234`

Container sudah berjalan dan saya pernah berhasil masuk ke database menggunakan:

`docker exec -it db-proyekakhir psql -U appuser -d proyekakhir`

Password lokal berhasil diubah menggunakan perintah SQL `ALTER USER`, dengan hasil `ALTER ROLE`.

Jangan membuat ulang container atau menghapus volume database tanpa alasan yang jelas dan persetujuan saya.

Password `1234` hanya untuk pengembangan lokal. Jangan gunakan password ini untuk deployment produksi. Jangan menampilkan rahasia dalam log atau mengirimkannya ke layanan eksternal.

## 5. Konfigurasi project yang sudah dibuat

Paket provider PostgreSQL sudah dipasang dengan perintah:

`dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL`

Versi yang terpasang saat terakhir diperiksa adalah `10.0.3` (memakai EF Core `10.0.4`).

`Microsoft.EntityFrameworkCore.Design` `10.0.4` terpasang di project, dan alat global `dotnet-ef` `10.0.4` terpasang (`dotnet ef --version` berfungsi).

File `Program.cs` sudah diubah untuk mendaftarkan `ApplicationDbContext` dan menggunakan `UseNpgsql()`.

Connection string `DefaultConnection` disimpan di **`dotnet user-secrets`**, bukan di `appsettings.json`. Di `appsettings.json` nilainya sengaja kosong (`""`). Jangan menulis password ke file yang ikut git.

File `Data/ApplicationDbContext.cs` sudah dibuat dengan namespace `ProyekAkhir.Data` dan turunan `DbContext`.

Helper `Helpers/Format.cs` (tampilan id-ID, waktu Asia/Jakarta) dan `Helpers/Roles.cs` sudah dibuat.

Project sudah memakai git (branch `master`).

Repository GitHub (private):

- Aplikasi: https://github.com/ibrahim23si/ProyekAkhir
- Unit test: https://github.com/ibrahim23si/ProyekAkhir.Tests (folder `~/Developer/CSharp/ProyekAkhir.Tests`, repo git sendiri, di luar folder aplikasi sesuai spesifikasi bagian 7)

Setiap tugas selesai, berikan blok perintah `git add` / `git commit -m "..."` / `git push` yang sudah terisi lengkap untuk saya tempel sendiri. Jangan memakai pesan contoh seperti "Tugas X.Y: ...".

Migration: `InitialSchemaTahap2` (Fase 1), `TambahNopolProduksiRaw` (Tugas 4.8), `TambahUrutanNomorTiket` (Tugas 12.5, sequence nomor tiket otomatis), `TambahGrossTaraProduksi` (Tugas 12.6, kolom gross/tara Produksi Raw & Tanah), `TambahGrossTaraDetail` (Tugas 12.7, gross/tara per baris Terima Raw & Pembentukan Base), dan `HapusMaterialBatuKotor` (Tugas 12.8, hapus material BTK, batal bila masih ada tiket BTK). `TambahLockoutDanActivityLog` (Tugas 13.3, kolom lockout `users` + tabel `activity_logs`; 19 tabel). Migration diterapkan manual dengan `dotnet ef database update` (tidak otomatis saat aplikasi start).

Akun aplikasi lokal: `superadmin@gmail.com` (Super Admin), `admin.uji@contoh.com` (Admin Operasional), `kasir.uji@contoh.com` (Kasir). Password lokalnya tidak ditulis di file yang ikut git.

Data demo sidang (Tugas 10.3, `Data/DemoData.cs`), bisa diisi dan dihapus tanpa menyentuh data lain:

- `dotnet run -- demo isi` mengisi data 1 Sep – 25 Okt 2026
- `dotnet run -- demo hapus` menghapus data demo saja

## 6. Status terakhir yang terkonfirmasi

Per 2026-11-17 (Fase 15, bahan Bab 4 draf 35): flow graph whitebox, 45 tangkapan layar, Black Box T001–T085 otomatis (84 Berhasil, 1 Gagal T025 — Expected di laporan diubah), pesan validasi kini berbahasa Indonesia (`wwwroot/js/validasi-id.js`, `ModelBindingMessageProvider`). Bahan untuk Claude penulis laporan: `docs/PESAN_BAHAN_BAB4.md`. Kuesioner UAT (15.4) siap di `docs/uat/` (per 2026-12-03, data responden belum ada). Sisa Fase 15: isi rekap UAT dari responden, pesan akhir (15.5).

Per 2026-11-17: **Fase 14 – Security Testing selesai** (pengujian keempat, arahan dosen; pesan `docs/PESAN_SECURITY_TESTING.md`). ZAP baseline sesudah (port 5215, dijalankan Copilot): 0 FAIL, 4 WARN Informational, 64 PASS (sebelum 0/9/59, Medium dan Low hilang). Isi: header keamanan satu middleware (`Helpers/HeaderKeamanan.cs`, CSP tanpa `'unsafe-inline'`), tidak ada lagi skrip/gaya inline di view, integration test ST-01 s.d. ST-12 lulus. `dotnet test`: **265 test lulus** (per 2026-11-17, +1 test jalur J7 flow graph) (integration test butuh container `db-proyekakhir` menyala; unit saja: `--filter "Kategori!=Integrasi"`). Progres untuk laporan: `docs/PESAN_PROGRES_SECURITY.md`. Uji manual keamanan di panduan bagian H (ST-xx, label sementara).

Per 2026-11-02: sumber kebenaran sekarang **Laporan Akhir PA draf 31** (Iterasi 5 RAD Tahap 2, pesan di `docs/PESAN_ITERASI_5.md`). **Fase 13 – Iterasi 5 selesai**: tombol tampilkan password, logo PT ITB (navbar hanya ikon, permintaan Baim), penguncian akun 5 kali gagal / 15 menit, CAPTCHA buatan sendiri, Activity Log khusus Super Admin (termasuk saldo awal stok). `dotnet test`: 195 test lulus. Progres dan keputusan untuk laporan: `docs/PESAN_PROGRES_ITERASI_5.md` (berikan ke Claude penulis laporan). Database utama sudah memakai migration `TambahLockoutDanActivityLog` (dicek 2026-11-02). Login kini wajib CAPTCHA; uji manual Iterasi 5 di panduan bagian G (IT5-xx, label sementara).


Per 2026-10-29:

- Fase 0 s.d. 9, Fase 11 (penyesuaian draf 23: data master hanya Super Admin, kartu saldo di dashboard; bagian Batu Kotor `non_stok` dibatalkan Tugas 12.8), dan Fase 12 (perbaikan hasil uji manual: titik ribuan rupiah, petunjuk Terima Raw, kolom cari, ekspor Excel, nomor tiket otomatis, gross/tara Produksi, Terima Raw, dan Pembentukan Base; **Batu Kotor = Raw**, material BTK dihapus) selesai. Laporan draf 23 masih memuat BR-34/T085 dan perlu direvisi Baim (lihat `docs/PESAN_REVISI_LAPORAN_BATU_KOTOR.md`). Fase 10: 10.2 dan 10.3 selesai, 10.1 (uji manual) masih berjalan dengan panduan `docs/PANDUAN_UJI_MANUAL.md`.
- `dotnet build` sukses tanpa warning; `dotnet test` di `ProyekAkhir.Tests`: 195 test lulus (per 2026-11-02), termasuk whitebox WB-01 s.d. WB-09.
- Saat menguji lewat HTTP, agent memakai salinan aplikasi di port 5299 (bukan 5215 milik saya) dan mematikannya lagi; uji yang mengubah data massal memakai salinan database, bukan database utama.
- Setiap keputusan baru agent dilaporkan di bagian "Keputusan baru untuk laporan" agar laporan bisa disesuaikan.
- Aplikasi terhubung ke PostgreSQL dan diuji lewat HTTP di setiap tugas (rincian di `tasks/todo.md`).
- Dokumen untuk laporan: `docs/PENGUJIAN_WHITEBOX.md` dan `docs/hasil-whitebox.txt`.

## 7. Pekerjaan berikutnya

- Rincian tugas per fase (kriteria terima, verifikasi, urutan) ada di `tasks/todo.md`; ringkasan, risiko, dan keputusan di `tasks/plan.md`. Centang tugas di sana setelah selesai.
- Fase 14 – Security Testing: perubahan lanjutan dicatat juga di `docs/PESAN_PROGRES_SECURITY.md` (untuk Claude penulis laporan). Pemeriksaan browser memakai Playwright + Chromium headless di scratchpad (tidak ikut git).
- Fase 13 – Iterasi 5 (draf 31) selesai 2026-11-02. Jika ada perubahan lanjutan Iterasi 5, perbarui juga `docs/PESAN_PROGRES_ITERASI_5.md` (tabel progres + keputusan baru) agar Claude penulis laporan tahu.
- Belum dicek di browser asli: tombol mata dan "Ganti kode" (diuji jsdom), tampilan Activity Log dan Login (dicek lewat render Quick Look).
- Sisa: tindak lanjut hasil uji manual 10.1 dari saya (tangkapan layar / nomor langkah yang tidak sesuai), lalu tutup Fase 10.
- Belum dicek di browser/Excel: JavaScript (baris dinamis, netto, total, isian yang muncul/tersembunyi, titik ribuan rupiah), grafik dashboard, dan file ekspor Excel .xlsx (menggantikan CSV sejak Tugas 12.4).
- Model latihan `Pegawai` **tidak dipakai** karena tidak termasuk ruang lingkup. Jangan membuatnya.
- Setiap fase selesai: centang checklist dan isi bagian 10 (Log progres) di file spesifikasi.

## 8. Cara memulai setiap sesi

1. Baca `docs/SPESIFIKASI_SISTEM.md` (bagian 0 dan fase yang sedang berjalan).
2. Periksa struktur folder dan file yang relevan.
3. Ringkas kondisi saat ini secara singkat.
4. Kerjakan tugas fase berjalan satu per satu, lalu jalankan `dotnet build` setelah setiap tugas.
5. Tunggu konfirmasi saya sebelum pindah ke fase berikutnya.

Jangan membangun ulang project dari nol. Pertahankan kode dan konfigurasi yang sudah benar.
