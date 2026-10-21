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

`10.0.401`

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

## 6. Status terakhir yang terkonfirmasi

Perintah berikut berhasil:

`dotnet build`

Hasil terakhir:

`Build succeeded`

Project berhasil dikompilasi dan menghasilkan `bin/Debug/net10.0/ProyekAkhir.dll`.

Namun, keberhasilan build belum membuktikan bahwa aplikasi berhasil terhubung ke PostgreSQL.

## 7. Pekerjaan berikutnya

- Ikuti rencana kerja di `docs/SPESIFIKASI_SISTEM.md` bagian 8, mulai dari fase yang belum dicentang.
- Rincian tugas per fase (kriteria terima, verifikasi, urutan) ada di `tasks/todo.md`; ringkasan, risiko, dan pertanyaan terbuka di `tasks/plan.md`. Centang tugas di sana setelah selesai.
- Fase 0 selesai (2026-10-21). Berikutnya Fase 1.
- Model latihan `Pegawai` **tidak dipakai** karena tidak termasuk ruang lingkup. Jangan membuatnya.
- Migration belum pernah dibuat. Migration pertama bernama `InitialSchemaTahap2` (Fase 1).
- Setiap fase selesai: centang checklist dan isi bagian 10 (Log progres) di file spesifikasi.

## 8. Cara memulai setiap sesi

1. Baca `docs/SPESIFIKASI_SISTEM.md` (bagian 0 dan fase yang sedang berjalan).
2. Periksa struktur folder dan file yang relevan.
3. Ringkas kondisi saat ini secara singkat.
4. Kerjakan tugas fase berjalan satu per satu, lalu jalankan `dotnet build` setelah setiap tugas.
5. Tunggu konfirmasi saya sebelum pindah ke fase berikutnya.

Jangan membangun ulang project dari nol. Pertahankan kode dan konfigurasi yang sudah benar.
