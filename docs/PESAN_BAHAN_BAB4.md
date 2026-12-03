# Pesan untuk Claude: bahan Bab 4 Laporan Akhir PA (draf 35)

Halo Claude. Saya Baim. Pesan ini disusun oleh Claude yang mengerjakan kode aplikasi. Isinya bahan untuk bagian Bab 4 draf 35 yang masih placeholder. File ini diperbarui setiap kali satu tugas selesai; pakai versi terbaru.

Aturan kerja:
- Jangan mengarang nomor subbab, tabel, gambar, atau kasus uji. Cari bagian yang dimaksud di naskah. Kalau tidak ketemu atau bertentangan dengan bagian lain, tanyakan ke saya.
- Semua angka di sini berasal dari kode asli, hasil test yang benar-benar dijalankan, atau tangkapan layar asli. Bagian yang belum tersedia ditandai **belum tersedia**, jangan diisi sendiri.
- Pertahankan gaya bahasa dan format laporan. Setelah selesai, beri saya daftar bagian yang diubah.

## Status bahan

| Subbab draf 35 | Bahan | Status |
|---|---|---|
| 4.1 Hasil Implementasi Sistem | Tangkapan layar setiap modul per role | **tersedia** (bagian 2 di bawah) |
| 4.2 Hasil Pengujian Black Box | Hasil T001–T085 | **tersedia** (bagian 3 di bawah) |
| 3.4.2 / 4.3 Hasil Pengujian Whitebox / Lampiran C | Flow graph, V(G), jalur independen | **tersedia** (bagian 1 di bawah) |
| 4.5 Hasil User Acceptance Testing | Kuesioner dan rekap | formulir **tersedia** (bagian 4 di bawah); **data responden belum tersedia** |

---

## 1. Whitebox: flow graph dan cyclomatic complexity (tersedia 17 November 2026)

Mengisi placeholder di subbab Hasil Pengujian Whitebox: "[Flow graph dan nilai V(G) setiap unit sesuai subbab 3.4.2 belum disusun …]" dan kalimat di subbab 3.4.2 "[Flow graph dan nilai V(G) setiap unit diisi setelah kode program selesai dan dapat ditempatkan pada Lampiran C.]".

**Sumber lengkap:** `docs/PENGUJIAN_WHITEBOX.md` bagian 7 (potongan kode dengan nomor node, daftar edge, urutan node setiap jalur). **Gambar:** `docs/whitebox/flowgraph-1-terima-raw-validator.png`, `flowgraph-2-tiket-validator.png`, `flowgraph-3-mutasi-terima-raw.png`, `flowgraph-4-mutasi-pembentukan-base.png` (ada versi `.svg` bila perlu diperbesar).

Aturan penyusunan flow graph: satu node = satu pernyataan atau satu kondisi `if`; pemanggilan LINQ dan method lain dihitung satu pernyataan; node terakhir = titik keluar method. V(G) dihitung dua cara dan hasilnya sama: E − N + 2 dan P + 1 (P = node keputusan).

| Unit | N | E | V(G) | Jalur independen dan kasus uji |
|---|---:|---:|---:|---|
| `TerimaRawValidator.Validasi` | 15 | 20 | 7 | J1 = WB-01; J2 = WB-02 dan WB-03 (jalur sama, batas selisih 0,01 ton ke bawah dan ke atas); J3–J7 = unit test pendukung (tanpa hasil olahan, hasil bukan olahan, material ganda, Raw dan tonase olahan 0, tonase satu olahan 0) |
| `TiketValidator.BolehDipakai` | 5 | 5 | 2 | J1 = WB-04, J2 = WB-05 |
| `MutasiBuilder.UntukTerimaRaw` | 6 | 6 | 2 | J1 = WB-06, J2 = WB-07 |
| `MutasiBuilder.UntukPembentukanBase` | 6 | 6 | 2 | J1 = WB-08, J2 = WB-09 |

Jumlah jalur independen keempat unit: **13**, seluruhnya sudah diuji (9 kasus uji WB pada Tabel 3.29 + 5 unit test pendukung untuk unit pertama).

**Keputusan Baim 17 November 2026:** Tabel 3.29 **tetap 9 kasus uji WB**. Laporan cukup menjelaskan bahwa unit `TerimaRawValidator.Validasi` memiliki V(G) = 7, dua jalurnya diwakili WB-01 dan WB-02/WB-03, dan lima jalur lain diuji oleh unit test pendukung. Satu test pendukung (jalur J7: satu hasil olahan bertonase 0 sedangkan total tetap sama) baru ditambahkan pada 17 November 2026 setelah flow graph disusun, sehingga **jumlah test otomatis kini 265** (bukan 264). Mohon sesuaikan angka 264 di subbab Hasil Pengujian Whitebox.

Catatan bila diperlukan di pembahasan: jalur "hanya Raw ≤ 0" tidak mungkin terjadi, karena bila Raw ≤ 0 dan semua tonase hasil olahan > 0, totalnya pasti tidak sama dengan Raw. Karena itu jalur ketujuh dipilih J7.

Keluaran asli `dotnet test` untuk Lampiran C: `docs/hasil-whitebox.txt` (17 November 2026: 9 jalur WB lulus, 265 test lulus, 49 integration test keamanan lulus).

---

## 2. Hasil Implementasi Sistem: tangkapan layar (tersedia 17 November 2026)

Mengisi placeholder subbab Hasil Implementasi Sistem: "[Diisi setelah sistem final selesai: tampilan dan fungsi setiap modul, disertai gambar hasil implementasi.]".

**Gambar:** `docs/gambar-bab4/*.png` (45 gambar). **Daftar lengkap** dengan judul usulan, keterangan fungsi halaman, dan alamat halaman: `docs/gambar-bab4/DAFTAR_GAMBAR.md`. Nomor gambar ditentukan di laporan.

Kelompok gambar:
- Tanpa login (2): halaman Login dengan CAPTCHA, validasi CAPTCHA salah.
- Super Admin (16): dashboard, data master (material + form, customer, supplier, transporter), target, kelola pengguna + form, approval Jual Material + detail, approval aju kas, menu laporan, laporan Jual Material, Activity Log + detail.
- Admin Operasional (17): dashboard, Produksi Raw (daftar, form, validasi), Produksi Tanah, Terima Raw (daftar, form, detail), Pembentukan Base (daftar, form), Timbangan (daftar, form), saldo stok, riwayat mutasi, saldo awal, laporan Produksi Raw, akses ditolak.
- Kasir (10): dashboard, tiket jual tersedia, form + daftar + detail Jual Material, piutang, aju kas + form, laporan kas, laporan piutang.

Catatan untuk penulisan:
- Data pada gambar adalah **data demo** (1 Sep – 25 Okt 2026) di database salinan, bukan data operasional perusahaan. Sebaiknya disebut di laporan, misalnya "menggunakan data contoh".
- Kartu "Capaian target aktif" di dashboard berisi "Tidak ada target yang berlaku hari ini", karena target demo berakhir 31 Oktober 2026 sedangkan gambar diambil 17 November 2026. Ini perilaku aplikasi yang benar (kartu menampilkan target yang berlaku hari ini).
- Gambar form bertanda "contoh isian" diisi skrip untuk memperlihatkan perhitungan otomatis (netto, total, titik ribuan).

---

## 3. Hasil Pengujian Black Box T001–T085 (tersedia 17 November 2026)

Mengisi placeholder subbab Hasil Pengujian Black Box: "[Diisi dari pengujian yang benar-benar dijalankan: jumlah kasus uji berhasil dan gagal serta perbaikan yang dilakukan. Tabel kasus uji lengkap dapat ditempatkan pada Lampiran C.]".

**Sumber lengkap:** `docs/blackbox/HASIL_BLACKBOX.md` (Actual Result dan Analisis setiap kasus per Tabel 3.16–3.28, tabel kegagalan dan perbaikan), bukti `docs/blackbox/bukti/Txxx.png`, data mentah `hasil-blackbox.json` (pengujian 2) dan `hasil-blackbox-pengujian-1.json`.

**Cara pelaksanaan (perlu ditulis jujur di laporan):** keputusan Baim 17/11/2026, pengujian dijalankan otomatis lewat browser oleh asisten kode (Playwright + Chromium headless) dengan langkah seperti pengguna mengisi form, lalu hasil diperiksa di halaman dan di basis data. Status Berhasil/Gagal ditentukan dari hasil yang teramati dan **dicek ulang oleh Baim**. Basis data yang dipakai adalah salinan berisi data contoh, bukan basis data utama. Kalimat di subbab 3.4.1 ("Pengujian dilakukan oleh peneliti …") perlu disesuaikan; tanyakan ke saya bentuk kalimatnya.

**Ringkasan:**

| Putaran | Berhasil | Gagal | Keterangan |
|---|---:|---:|---|
| Pengujian 1 | 83 | 2 | Gagal T025 dan T032; T018 berhasil tetapi pesannya berbahasa Inggris |
| Pengujian 2, setelah perbaikan | 84 | 1 | Gagal T025 (Expected naskah berbeda dengan rancangan aplikasi) |

Per tabel (pengujian 2): 3.16 Login 7/7, 3.17 Hak Akses 6/6, 3.18 Produksi Raw 7/7, 3.19 Timbangan 6/7 (T025), 3.20 Terima Raw 6/6, 3.21 Jenis Pengeluaran 8/8, 3.22 Penjualan 10/10, 3.23 Approval 6/6, 3.24 Aju Kas 6/6, 3.25 Produksi Tanah 5/5, 3.26 Pembentukan Base 5/5, 3.27 Validasi Tiket 4/4, 3.28 Saldo 8/8.

**Kegagalan dan perbaikan:**
- **T032** (pengujian 1 gagal): gross/tara negatif pada baris hasil olahan Terima Raw ditolak browser **tanpa pesan yang terlihat** (sama pada baris bahan Pembentukan Base). Perbaikan: atribut batas minimum di isian baris dihapus sehingga server menampilkan pesan per baris, mis. "Baris 1: gross tidak boleh negatif.". Pengujian 2: **berhasil**.
- **T018** (pengujian 1 berhasil dengan catatan): pesan gross negatif berbahasa Inggris ("Please enter a value greater than or equal to 0."). Perbaikan: pesan bawaan validasi browser dan pesan bawaan ASP.NET diterjemahkan ke Bahasa Indonesia. Pengujian 2: pesan "Nilai tidak boleh kurang dari 0.".
- **T025** (gagal di kedua putaran): Expected draf 35 "Sistem menampilkan nomor tiket berikutnya yang dibuat otomatis dan tidak dapat diubah". Aplikasi menampilkan isian nomor tiket yang tidak dapat diubah dengan tulisan "Otomatis saat disimpan"; nomor dibuat berurutan saat tiket disimpan (0001, 0002, …) agar dua pengguna tidak mendapat nomor yang sama. **Keputusan Baim 17/11/2026: aplikasi tetap, Expected T025 di naskah diubah**, usulan: "Sistem menampilkan isian nomor tiket yang tidak dapat diubah; nomor tiket dibuat otomatis berurutan saat tiket disimpan". Terhadap Expected baru ini T025 terpenuhi (bukti `T025.png`, nomor berurutan dibuktikan T074), sehingga hasil menjadi 85 dari 85. Tolong ubah Expected T025 di Tabel 3.19 dan, bila perlu, tulis di 4.2 bahwa Expected disesuaikan dengan rancangan penomoran tiket.

**Catatan lain:**
- T040: tiket yang sudah diproses Kasir tidak bisa dihapus, dan jenis/material/gross/tara terkunci; tanggal, nopol, transporter, dan customer masih bisa diubah sesuai aturan BR-14.
- T060: nominal negatif tidak bisa diketik karena isian rupiah hanya menerima angka; yang diuji nominal 0.
- **Naskah draf 35:** sel Test Case ID T033 tertulis ganda ("T033" dua kali) sehingga isi barisnya bergeser; daftar tabel di awal naskah belum mengikuti nomor tabel di isi (mis. daftar tabel menulis Tabel 3.20 = Penjualan Material, isi naskah Tabel 3.20 = Terima Raw).

---

## 4. User Acceptance Testing: kuesioner dan lembar rekap (formulir tersedia 3 Desember 2026)

**Hasil UAT belum ada.** Yang tersedia baru formulirnya. Jangan menulis skor, persentase, atau kesimpulan UAT sebelum Baim mengirim rekap yang sudah terisi dari responden asli.

**File:** `docs/uat/Kuesioner_UAT.docx` (lembar cetak) dan `docs/uat/Rekap_UAT.xlsx` (rekap). Sumber pernyataan: Tabel 3.31 draf 39 (UAT-01 s.d. UAT-19), skala Tabel 3.32 (SS 5, S 4, CS 3, TS 2, STS 1), rumus Bab 2: Persentase = Skor Aktual ÷ Skor Ideal × 100%.

**Responden (keputusan Baim 17/11/2026):** 4 orang, yaitu 1 Super Admin, 2 Admin Operasional, dan 1 Kasir.

**Setiap responden hanya menilai pernyataan untuk role-nya** (kolom Pengguna Tabel 3.31):

| Lembar | Jumlah pernyataan | Kode |
|---|---:|---|
| Super Admin | 11 | UAT-01, 05, 07, 08, 11, 13, 15–19 |
| Admin Operasional | 13 | UAT-01, 02, 03, 04, 11, 12, 13, 14, 15–19 |
| Kasir | 13 | UAT-01, 06, 08, 09, 10, 11, 13, 14, 15–19 |

Jumlah penilaian = 11 + 2 × 13 + 13 = **50**, sehingga **Skor Ideal = 50 × 5 = 250**. Ini sesuai definisi Bab 2 (skor ideal berdasarkan jumlah responden, jumlah pernyataan, dan nilai tertinggi skala). Karena tiap role menilai pernyataan yang berbeda, skor ideal dihitung dari penilaian yang benar-benar diberikan, bukan 4 × 19 × 5. Kalimat di 3.4.3 atau 4.5 sebaiknya menjelaskan hal ini.

Skor ideal per aspek: Functionality 30 penilaian (150), Interface Experience 4 (20), Efficiency 4 (20), Performance 4 (20), Security & Reliability 8 (40).

**Isi rekap Excel setelah diisi:** skor dan persentase per pernyataan, sebaran jawaban SS–STS per pernyataan, skor per responden, tabel per aspek, dan persentase keseluruhan beserta kalimat perhitungannya (mis. "… ÷ 250 × 100% = …%").

**Catatan naskah:** Bab 2 draf 39 tidak memuat tabel kategori atau interval penerimaan (mis. "Sangat Layak"), jadi rekap hanya menghasilkan persentase. Kalau Bab 4 ingin menyebut kategori, kategori itu perlu ditambahkan dulu ke Bab 2 beserta sumbernya.

