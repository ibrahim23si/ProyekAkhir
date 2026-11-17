# Pesan untuk Claude: bahan Bab 4 Laporan Akhir PA (draf 35)

Halo Claude. Saya Baim. Pesan ini disusun oleh Claude yang mengerjakan kode aplikasi. Isinya bahan untuk bagian Bab 4 draf 35 yang masih placeholder. File ini diperbarui setiap kali satu tugas selesai; pakai versi terbaru.

Aturan kerja:
- Jangan mengarang nomor subbab, tabel, gambar, atau kasus uji. Cari bagian yang dimaksud di naskah. Kalau tidak ketemu atau bertentangan dengan bagian lain, tanyakan ke saya.
- Semua angka di sini berasal dari kode asli, hasil test yang benar-benar dijalankan, atau tangkapan layar asli. Bagian yang belum tersedia ditandai **belum tersedia**, jangan diisi sendiri.
- Pertahankan gaya bahasa dan format laporan. Setelah selesai, beri saya daftar bagian yang diubah.

## Status bahan

| Subbab draf 35 | Bahan | Status |
|---|---|---|
| 4.1 Hasil Implementasi Sistem | Tangkapan layar setiap modul per role | belum tersedia (Tugas 15.2) |
| 4.2 Hasil Pengujian Black Box | Hasil T001–T085 | belum tersedia (Tugas 15.3) |
| 3.4.2 / 4.3 Hasil Pengujian Whitebox / Lampiran C | Flow graph, V(G), jalur independen | **tersedia** (bagian 1 di bawah) |
| 4.5 Hasil User Acceptance Testing | Kuesioner dan rekap | belum tersedia (Tugas 15.4) |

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
