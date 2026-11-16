# Pengujian Whitebox

Sistem Informasi Operasional Produksi dan Penjualan Batu Andesit Berbasis Website
(Studi Kasus PT. Inti Teknosarana Bangun)

Bukti keluaran asli `dotnet test` tersimpan di [`hasil-whitebox.txt`](hasil-whitebox.txt).

---

## 1. Tujuan dan ruang lingkup

Pengujian whitebox dilakukan untuk memastikan setiap jalur logika pada aturan bisnis yang paling kritis berjalan sesuai rancangan. Aturan tersebut adalah aturan yang menentukan benar atau tidaknya saldo stok. Jalur yang diuji berjumlah sembilan (WB-01 s.d. WB-09) dan mencakup tiga proses:

| Proses | Aturan bisnis | Jalur |
|---|---|---|
| Terima Raw dan hasil olahan | BR-06, BR-07 | WB-01, WB-02, WB-03, WB-06, WB-07 |
| Timbangan (nomor tiket unik) | BR-13 | WB-04, WB-05 |
| Pembentukan Base | BR-08 s.d. BR-10 | WB-08, WB-09 |

Agar dapat diuji tanpa database, logika tersebut ditulis sebagai **kelas murni** (tidak bergantung pada database maupun antarmuka). Service yang menyimpan data hanya memanggil kelas-kelas ini, sehingga logika yang diuji sama persis dengan logika yang dijalankan aplikasi.

| Kelas dan method yang diuji | Fungsi | File |
|---|---|---|
| `TerimaRawValidator.Validasi(tonaseRaw, details)` | Memeriksa hasil olahan Terima Raw, termasuk kesamaan jumlah tonase (BR-06, BR-07) | `Services/TerimaRawValidator.cs` |
| `TiketValidator.BolehDipakai(nomorTiket, tiketTerpakai)` | Memeriksa nomor tiket Timbangan belum pernah dipakai, setelah dinormalisasi (BR-13) | `Services/TiketValidator.cs` |
| `MutasiBuilder.UntukTerimaRaw(...)` | Menyusun mutasi stok Terima Raw: Raw keluar, hasil olahan masuk; kosong jika tidak valid | `Services/MutasiBuilder.cs` |
| `MutasiBuilder.UntukPembentukanBase(...)` | Menyusun mutasi stok Pembentukan Base: bahan keluar, Base masuk; kosong jika tidak valid | `Services/MutasiBuilder.cs` |

## 2. Lingkungan pengujian

| Komponen | Keterangan |
|---|---|
| Kerangka uji | xUnit 2.9.3, Microsoft.NET.Test.Sdk 17.14.1; integration test keamanan: Microsoft.AspNetCore.Mvc.Testing 10.0.4 (`WebApplicationFactory`) |
| Project uji | `ProyekAkhir.Tests`, terpisah dari project aplikasi dan mereferensikan `ProyekAkhir.csproj` |
| Platform | .NET SDK 10.0.402, target `net10.0` |
| Sistem operasi | macOS 27.0.1, Apple Silicon (arm64) |
| Versi aplikasi yang diuji | commit `7414d8b` + perubahan Fase 14 (Security Testing: header keamanan, CSP tanpa skrip/gaya inline) |
| Database integration test | PostgreSQL 17 (container `db-proyekakhir`), database sementara `proyekakhir_uji_keamanan` yang dibuat lewat migration saat test mulai dan dihapus setelah selesai; database utama tidak disentuh |
| Tanggal pengujian | 16 November 2026 (ulang setelah Fase 14; WB-01 s.d. WB-09 tidak berubah) |

## 3. Hasil pengujian jalur WB-01 s.d. WB-09

Satuan tonase adalah ton. Id material mengikuti data awal sistem: RAW = 1, TNH (Tanah) = 2, BAY (Base Ayakan) = 3, ABU (Batu Abu) = 4, SPL (Split) = 7, BSA (Base A) = 9.

| Kode | Unit yang diuji | Skenario jalur | Data uji | Hasil yang diharapkan | Hasil pengujian | Status |
|---|---|---|---|---|---|---|
| WB-01 | `TerimaRawValidator.Validasi` | Total hasil olahan sama dengan jumlah Raw | Raw 100; BAY 60, ABU 40 (total 100) | Tidak ada pesan kesalahan (valid) | Tidak ada pesan kesalahan | Lulus |
| WB-02 | `TerimaRawValidator.Validasi` | Total hasil olahan lebih kecil dari Raw | Raw 100; BAY 60, ABU 39,99 (total 99,99) | Pesan "Total hasil olahan harus sama dengan jumlah Raw yang diproses." | Pesan sesuai, hanya satu kesalahan | Lulus |
| WB-03 | `TerimaRawValidator.Validasi` | Total hasil olahan lebih besar dari Raw | Raw 100; BAY 60, ABU 40,01 (total 100,01) | Pesan "Total hasil olahan harus sama dengan jumlah Raw yang diproses." | Pesan sesuai, hanya satu kesalahan | Lulus |
| WB-04 | `TiketValidator.BolehDipakai` | Nomor tiket belum pernah dipakai | Tiket baru TK-003; tiket tersimpan TK-001, TK-002 | `true` (boleh dipakai) | `true` | Lulus |
| WB-05 | `TiketValidator.BolehDipakai` | Nomor tiket sudah pernah dipakai | Tiket baru TK-001; tiket tersimpan TK-001, TK-002 | `false` (ditolak, "Nomor tiket sudah digunakan.") | `false` | Lulus |
| WB-06 | `MutasiBuilder.UntukTerimaRaw` | Terima Raw valid memperbarui saldo | 21/10/2026, Raw 100; BAY 60, ABU 25,5, SPL 14,5 | 4 mutasi: RAW keluar 100; BAY masuk 60, ABU masuk 25,5, SPL masuk 14,5; semua bertanggal sama dan bersumber `terima_raw` | 4 mutasi sesuai harapan | Lulus |
| WB-07 | `MutasiBuilder.UntukTerimaRaw` | Terima Raw tidak valid, saldo tidak berubah | Raw 100; BAY 60, ABU 30 (total 90) | Tidak valid, pesan total tidak sama, **tidak ada mutasi** | Tidak valid, pesan sesuai, 0 mutasi | Lulus |
| WB-08 | `MutasiBuilder.UntukPembentukanBase` | Jumlah produk akhir sama dengan seluruh bahan | Base A 50; TNH 20, BAY 30 (total 50) | 3 mutasi: TNH keluar 20, BAY keluar 30, BSA masuk 50; semua bersumber `pembentukan_base` | 3 mutasi sesuai harapan | Lulus |
| WB-09 | `MutasiBuilder.UntukPembentukanBase` | Jumlah produk akhir tidak sama dengan bahan | Base A 50; TNH 20, BAY 25 (total 45) | Tidak valid, pesan "Jumlah produk akhir harus sama dengan jumlah seluruh bahan.", **tidak ada mutasi** | Tidak valid, pesan sesuai, 0 mutasi | Lulus |

Nama method test untuk setiap jalur:

| Kode | Method test (xUnit) | Kelas test |
|---|---|---|
| WB-01 | `WB01_TotalOlahanSamaDenganRaw_Valid` | `TerimaRawTests` |
| WB-02 | `WB02_TotalOlahanLebihKecilDariRaw_Ditolak` | `TerimaRawTests` |
| WB-03 | `WB03_TotalOlahanLebihBesarDariRaw_Ditolak` | `TerimaRawTests` |
| WB-04 | `WB04_NomorTiketBelumDipakai_BolehDipakai` | `TimbanganTests` |
| WB-05 | `WB05_NomorTiketSudahDipakai_Ditolak` | `TimbanganTests` |
| WB-06 | `WB06_TerimaRawValid_RawBerkurangDanOlahanBertambah` | `TerimaRawTests` |
| WB-07 | `WB07_TerimaRawTidakValid_SaldoTidakBerubah` | `TerimaRawTests` |
| WB-08 | `WB08_JumlahProdukSamaDenganBahan_BahanBerkurangBaseBertambah` | `PembentukanBaseTests` |
| WB-09 | `WB09_JumlahProdukTidakSamaDenganBahan_DitolakSaldoTidakBerubah` | `PembentukanBaseTests` |

**Ringkasan:** 9 dari 9 jalur lulus (100%), tanpa kegagalan.

## 4. Pengujian unit pendukung

Selain sembilan jalur WB, aturan bisnis lain yang dapat dipisahkan dari database juga diuji. Pengujian ini bukan bagian dari Tabel 3.27, tetapi memperkuat keyakinan bahwa aturan di bab perancangan diterapkan dengan benar.

| Kelas test | Jumlah | Aturan yang diuji |
|---|---:|---|
| `AjuKasTests` | 17 | Nominal aju kas > 0, ubah/hapus hanya status menunggu, pengembalian dana 0 < refund ≤ nominal (BR-23, BR-25) |
| `JualMaterialTests` | 14 | Harga > 0, jatuh tempo wajib untuk tempo, total = netto × harga, ubah/hapus hanya menunggu/ditolak (BR-17, BR-19) |
| `TimbanganTests` | 18 | WB-04, WB-05, normalisasi nomor tiket, nomor tiket otomatis 4 digit dan melewati nomor lama (Tugas 12.5), customer wajib untuk jual, tara ≤ gross, netto (BR-11 s.d. BR-13) |
| `TimbanganMutasiTests` | 3 | Tiket Timbangan membuat mutasi keluar sebesar netto untuk material olahan dan Raw (Batu Kotor), netto 0 tetap tercatat (BR-15) |
| `ProduksiRawTests` | 11 | Tonase tidak negatif (T017, T018), jam selesai > jam mulai (T016), supplier/jam sesuai sumber, total jam dan produktivitas (BR-01 s.d. BR-03) |
| `TerimaRawTests` | 10 | WB-01 s.d. WB-03, WB-06, WB-07, material ganda, kategori olahan (BR-06, BR-07) |
| `PembentukanBaseTests` | 8 | WB-08, WB-09, produk harus Base, bahan minimal Tanah + olahan (BR-08 s.d. BR-10) |
| `PiutangTests` | 8 | Sorotan jatuh tempo ≤ 7 hari, validasi tanggal lunas (BR-22) |
| `DashboardTests` | 9 | Persentase capaian target, produktivitas periode, data grafik harian (BR-28, BR-29); urutan & penyaringan kartu saldo |
| `StokServiceTests` | 7 | Saldo = Σ masuk − Σ keluar, saldo negatif tidak memblokir, ubah transaksi menghapus lalu menulis ulang mutasi, riwayat dengan saldo berjalan (BR-30 s.d. BR-32; memakai database di memori) |
| `KasTests` | 6 | Saldo berjalan kas, baris otomatis hanya dapat dilihat (BR-26) |
| `NomorTransaksiTests` | 5 | Nomor `JM/AK-yyyyMMdd-NNNN` urut per hari (BR-18, BR-23) |
| `NopolTests` | 5 | Perapian nomor polisi kendaraan |
| `GrossTaraTests` | 7 | Gross/tara tidak negatif, tara ≤ gross, netto dua desimal, pesan per nomor baris; dipakai Timbangan, Produksi Raw/Tanah, dan baris Terima Raw/Base (BR-12, Tugas 12.6–12.7) |
| `CariTests` | 10 | Kolom cari Laporan/Stok/Approval: setiap kata harus muncul, total laporan dihitung ulang (Tugas 12.3) |
| `ExcelLaporanTests` | 5 | Ekspor Excel .xlsx (Tugas 12.4): judul/periode, header tebal, sel tanggal dan angka asli berformat, baris total, teks seperti rumus tetap teks |
| `ProduksiTanahTests` | 2 | Tonase Produksi Tanah tidak negatif (BR-05) |
| `KunciLoginTests` | 6 | Iterasi 5: akun dikunci 15 menit setelah 5 kali gagal, login gagal saat terkunci tidak memperpanjang kunci, hitungan mulai lagi setelah kunci habis, pesan jam buka kunci WIB (BR-35, BR-36) |
| `CaptchaTests` | 14 | Iterasi 5: kode 5 angka acak, pencocokan jawaban (spasi diabaikan), gambar SVG tanpa teks kode, koordinat bertitik desimal (BR-37) |
| `ActivityLogBuilderTests` | 16 | Iterasi 5: isi log tambah/ubah/hapus, hanya kolom berubah saat ubah, password tidak pernah dicatat (hanya "(diubah)"), kolom audit/lockout diabaikan, `mutasi_stok` hanya saldo awal (BR-38) |
| `ActivityLogTampilanTests` | 14 | Iterasi 5: tabel nilai sebelum/sesudah, 50 baris per halaman, batas hari WIB untuk filter tanggal (BR-39) |
| `HeaderKeamananTests` | 20 | Fase 14: CSP tanpa `'unsafe-inline'`/`'unsafe-eval'`, semua direktif target ada, header temuan ZAP beserta nilainya, Permissions-Policy mematikan kamera/mikrofon/lokasi |
| `Integrasi/SecurityTests` | 49 | Fase 14, integration test aplikasi lengkap + PostgreSQL: ST-01 s.d. ST-12 (penguncian akun, pesan umum, CAPTCHA, kontrol akses, sesi akun nonaktif, hash password, SQL injection, XSS, CSRF), header keamanan di semua jenis respons, password tidak dikembalikan ke form |
| **Total** | **264** | **264 lulus, 0 gagal** |

## 5. Cara menjalankan ulang

Dari folder `~/Developer/CSharp/ProyekAkhir.Tests`:

```bash
# hanya sembilan jalur WB
dotnet test --filter "FullyQualifiedName~.WB0" --logger "console;verbosity=normal"

# seluruh test (butuh container db-proyekakhir menyala untuk integration test)
dotnet test --logger "console;verbosity=normal"

# unit test saja, tanpa database
dotnet test --filter "Kategori!=Integrasi"

# integration test keamanan saja (ST-01 s.d. ST-12)
dotnet test --filter "Kategori=Integrasi" --logger "console;verbosity=normal"
```

## 6. Kesimpulan

Seluruh jalur whitebox WB-01 s.d. WB-09 lulus. Hasil ini menunjukkan bahwa:

1. Terima Raw hanya diterima jika total hasil olahan sama persis dengan jumlah Raw yang diproses (dibandingkan pada dua desimal). Selisih 0,01 ton ke bawah maupun ke atas tetap ditolak.
2. Nomor tiket Timbangan yang sudah pernah dipakai ditolak, sehingga satu tiket tidak dapat tercatat dua kali.
3. Transaksi yang valid menghasilkan mutasi stok dengan arah dan tonase yang benar. Transaksi yang tidak valid **tidak menghasilkan mutasi sama sekali**, sehingga saldo stok tidak berubah.
4. Pembentukan Base hanya diterima jika jumlah produk akhir sama dengan jumlah seluruh bahan.

Ditambah 186 unit test pendukung (termasuk perbaikan Fase 12 dan fitur Iterasi 5: penguncian akun, CAPTCHA, dan activity log), 20 unit test header keamanan, dan 49 integration test keamanan (Fase 14), seluruhnya 264 test lulus tanpa kegagalan. Test T085 (Batu Kotor tanpa stok, draf 23) dihapus karena Batu Kotor kini = Raw (keputusan 29/10/2026).
