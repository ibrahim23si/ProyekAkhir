# Hasil Pengujian Black Box T001–T085 (draf 35, Tabel 3.16–3.28)

Dijalankan 17 November 2026 oleh agent kode atas keputusan Baim (Fase 15, pilihan b): setiap kasus uji dijalankan otomatis lewat browser (Playwright + Chromium headless) seperti pengguna mengisi form, lalu hasilnya diperiksa di halaman dan di database. **Status Berhasil/Gagal ditentukan agent dari hasil yang teramati; Baim mengecek ulang secara mandiri.**

Lingkungan: aplikasi di salinan (port 5299); database **salinan** `proyekakhir_uji` yang dibuat kosong dari migration lalu diisi seed dan data demo (1 Sep – 25 Okt 2026), dengan akun Super Admin, Admin Operasional, dan Kasir (`@contoh.com`). Database utama tidak disentuh dan salinannya dihapus setelah pengujian. Data yang dibuat pengujian diberi keterangan `UJI-BB Txxx`.

## Ringkasan

| Putaran | Versi aplikasi | Berhasil | Gagal | Keterangan |
|---|---|---:|---:|---|
| Pengujian 1 | commit `dce2477` | 83 | 2 | Gagal: T025, T032. Catatan: T018 berpesan bahasa Inggris |
| Pengujian 2 (setelah perbaikan Tugas 15.6) | `dce2477` + Tugas 15.6 | 84 | 1 | Gagal: T025 (Expected draf 35 berbeda dengan rancangan; Expected diusulkan diubah) |

**Hasil akhir: 84 Berhasil, 1 Gagal dari 85 kasus uji (98.8%)** terhadap Expected Result draf 35. Bila Expected T025 diubah menjadi "Sistem menampilkan isian nomor tiket yang tidak dapat diubah; nomor tiket dibuat otomatis berurutan saat tiket disimpan", T025 memenuhi Expected baru (Actual di bawah), sehingga menjadi 85 dari 85.

| Tabel | Jumlah | Berhasil | Gagal |
|---|---:|---:|---:|
| Tabel 3.16 Fitur Login | 7 | 7 | 0 |
| Tabel 3.17 Pengujian Hak Akses Pengguna | 6 | 6 | 0 |
| Tabel 3.18 Pengujian Produksi Raw | 7 | 7 | 0 |
| Tabel 3.19 Pengujian Timbangan | 7 | 6 | 1 |
| Tabel 3.20 Pengujian Terima Raw | 6 | 6 | 0 |
| Tabel 3.21 Pengujian Jenis Pengeluaran Material | 8 | 8 | 0 |
| Tabel 3.22 Pengujian Penjualan Material | 10 | 10 | 0 |
| Tabel 3.23 Pengujian Approval Penjualan | 6 | 6 | 0 |
| Tabel 3.24 Pengujian Aju Kas | 6 | 6 | 0 |
| Tabel 3.25 Pengujian Produksi Tanah | 5 | 5 | 0 |
| Tabel 3.26 Pengujian Pembentukan Base A dan Base B | 5 | 5 | 0 |
| Tabel 3.27 Pengujian Validasi Tiket Timbangan | 4 | 4 | 0 |
| Tabel 3.28 Pengujian Saldo Main Stok dan Sub Stok | 8 | 8 | 0 |
| **Total** | **85** | **84** | **1** |

## Kegagalan dan perbaikan

| ID | Pengujian 1 | Penyebab | Perbaikan (Tugas 15.6) | Pengujian 2 |
|---|---|---|---|---|
| T032 | **Gagal** – Gross -10: data tersimpan: 0; form tidak terkirim (isian gross ditandai tidak valid oleh validasi browser: ya), tetapi pesan validasi yang terlihat: tidak ada | Atribut `min="0"` pada isian gross/tara baris hasil olahan membuat validasi browser menahan form, tetapi baris dinamis tidak punya tempat menampilkan pesan | Atribut `min` dihapus dari isian baris Terima Raw dan Pembentukan Base, sehingga server menampilkan pesan per baris (aturan yang sudah ada) | **Berhasil** – Gross -10: pesan validasi yang terlihat: "Baris 1: gross tidak boleh negatif. / Baris 1: tara tidak boleh lebih besar dari gross."; data tersimpan: 0 |
| T018 | Berhasil dengan catatan – Gross -5: pesan "Please enter a value greater than or equal to 0.", data tersimpan: 0 (catatan: pesan berbahasa Inggris dari validasi browser) | Pesan bawaan jQuery Validation untuk atribut `min` berbahasa Inggris | Pesan bawaan validasi browser dan pesan model binding ASP.NET diterjemahkan ke Bahasa Indonesia (`wwwroot/js/validasi-id.js`, `Program.cs`) | **Berhasil** – Gross -5: pesan "Nilai tidak boleh kurang dari 0.", data tersimpan: 0 |
| T025 | **Gagal** | Expected draf 35 meminta nomor tiket berikutnya tampil di form tambah; aplikasi membuat nomor dari sequence saat tiket disimpan agar dua pengguna tidak mendapat nomor yang sama (Tugas 12.5) | Aplikasi tidak diubah (keputusan Baim 17/11/2026); Expected diusulkan: "Sistem menampilkan isian nomor tiket yang tidak dapat diubah; nomor tiket dibuat otomatis berurutan saat tiket disimpan" | **Gagal** terhadap Expected draf 35; memenuhi Expected usulan |

Bukti tangkapan layar pengujian 2: `docs/blackbox/bukti/Txxx.png` (T001 memakai bukti T007). Data mentah: `hasil-blackbox.json` (pengujian 2) dan `hasil-blackbox-pengujian-1.json`.


## Tabel 3.16 Fitur Login

| ID | Input | Expected Result | Actual Result | Teknik | Analisis | Bukti |
|---|---|---|---|---|---|---|
| T001 | Email dan password benar | Sistem menampilkan halaman dashboard sesuai role pengguna | Email dan password benar untuk tiga role (lihat T005–T007): masing-masing masuk ke dashboard sesuai role | EP | **Berhasil** | `T007.png` |
| T002 | Email benar dan password salah | Sistem menampilkan pesan gagal login | Tetap di halaman Login, pesan: "Email atau password tidak sesuai." | EP | **Berhasil** | `T002.png` |
| T003 | Email dan password kosong | Sistem menampilkan pesan validasi pada form login | Pesan email: "Email wajib diisi.", pesan password: "Password wajib diisi." | EP | **Berhasil** | `T003.png` |
| T004 | Format email tidak sesuai | Sistem menampilkan pesan validasi email | Pesan email: "Format email tidak valid." | EP | **Berhasil** | `T004.png` |
| T005 | Akun admin berhasil login | Sistem menampilkan dashboard admin | Masuk ke /, judul "Dashboard Admin Operasional" | EP | **Berhasil** | `T005.png` |
| T006 | Akun kasir berhasil login | Sistem menampilkan dashboard kasir | Masuk ke /, judul "Dashboard Kasir" | EP | **Berhasil** | `T006.png` |
| T007 | Akun super admin berhasil login | Sistem menampilkan dashboard super admin | Masuk ke /, judul "Dashboard Super Admin" | EP | **Berhasil** | `T007.png` |

## Tabel 3.17 Pengujian Hak Akses Pengguna

| ID | Input | Expected Result | Actual Result | Teknik | Analisis | Bukti |
|---|---|---|---|---|---|---|
| T008 | Super Admin mengakses halaman approval transaksi | Sistem menampilkan halaman approval transaksi | Halaman "Approval Penjualan" tampil | EP | **Berhasil** | `T008.png` |
| T009 | Admin mengakses halaman produksi raw | Sistem menampilkan halaman pengelolaan produksi raw | Halaman "Produksi Raw" tampil dengan tombol tambah | EP | **Berhasil** | `T009.png` |
| T010 | Kasir mengakses halaman penjualan material | Sistem menampilkan halaman pengelolaan penjualan material | Halaman "Jual Material" tampil | EP | **Berhasil** | `T010.png` |
| T011 | Admin mencoba mengakses halaman approval transaksi | Sistem menolak akses dan menampilkan halaman tidak memiliki izin | Diarahkan ke /Akun/AksesDitolak?ReturnUrl=%2FApproval, pesan "Anda tidak memiliki izin untuk mengakses halaman ini." | EP | **Berhasil** | `T011.png` |
| T012 | Kasir mencoba mengakses halaman produksi raw | Sistem menolak akses dan menampilkan halaman tidak memiliki izin | Diarahkan ke /Akun/AksesDitolak?ReturnUrl=%2FProduksiRaw, pesan "Anda tidak memiliki izin untuk mengakses halaman ini." | EP | **Berhasil** | `T012.png` |
| T013 | Pengguna mengakses menu laporan | Sistem menampilkan data laporan dalam mode lihat tanpa tambah, ubah, dan hapus data | Laporan Produksi Raw tampil (28 baris); tombol tambah/ubah/hapus: tidak ada | EP | **Berhasil** | `T013.png` |

## Tabel 3.18 Pengujian Produksi Raw

| ID | Input | Expected Result | Actual Result | Teknik | Analisis | Bukti |
|---|---|---|---|---|---|---|
| T014 | Admin mengisi data produksi raw dengan tanggal, gross, tara, jam mulai, dan jam selesai yang valid | Sistem menghitung netto, menyimpan data produksi raw, dan menghitung produktivitas per jam | Tersimpan: netto 21.00 ton, total jam 2.00, produktivitas 10.50 ton/jam; Produksi Raw 17/11/2026 sebesar 21,00 ton berhasil disimpan. | EP | **Berhasil** | `T014.png` |
| T015 | Admin mengosongkan salah satu field wajib pada form produksi raw | Sistem menampilkan pesan validasi pada field yang kosong | Gross dikosongkan: pesan "Gross wajib diisi.", data tersimpan: 0 | EP | **Berhasil** | `T015.png` |
| T016 | Admin mengisi jam selesai lebih awal dari jam mulai | Sistem menolak data dan menampilkan pesan validasi waktu | Jam selesai 08:00 < jam mulai 10:00: pesan "Jam selesai harus lebih besar dari jam mulai.", data tersimpan: 0 | BVA | **Berhasil** | `T016.png` |
| T017 | Admin mengisi gross dan tara dengan nilai yang sama | Sistem menerima data dengan netto 0 | Gross = tara = 20: tersimpan dengan netto 0.00 | BVA | **Berhasil** | `T017.png` |
| T018 | Admin mengisi gross atau tara dengan nilai negatif | Sistem menolak data dan menampilkan pesan validasi | Gross -5: pesan "Nilai tidak boleh kurang dari 0.", data tersimpan: 0 | BVA | **Berhasil** | `T018.png` |
| T019 | Admin mengubah data produksi raw dengan data yang valid | Sistem memperbarui data produksi raw serta menghitung ulang netto dan produktivitas | Gross diubah 30,5 → 32,5: netto 23.00 ton, produktivitas 11.50 ton/jam | EP | **Berhasil** | `T019.png` |
| T020 | Admin menghapus data produksi raw | Sistem menghapus data produksi raw dari daftar data | Data T017 dihapus; masih ada di database: 0; Produksi Raw 17/11/2026 sebesar 0,00 ton berhasil dihapus. | EP | **Berhasil** | `T020.png` |

## Tabel 3.19 Pengujian Timbangan

| ID | Input | Expected Result | Actual Result | Teknik | Analisis | Bukti |
|---|---|---|---|---|---|---|
| T021 | Admin mengisi data timbangan dengan gross dan tara yang valid | Sistem menyimpan data timbangan dan menghitung netto secara otomatis | Netto di form "20,00"; tersimpan tiket 0001 netto 20.00 | EP | **Berhasil** | `T021.png` |
| T022 | Admin mengosongkan field wajib pada form timbangan | Sistem menampilkan pesan validasi pada field yang kosong | Material tidak dipilih: pesan "Material wajib dipilih.", data tersimpan: 0 | EP | **Berhasil** | `T022.png` |
| T023 | Admin mengisi tara lebih besar dari gross | Sistem menolak data dan menampilkan pesan validasi | Tara 25 > gross 20: pesan "Tara tidak boleh lebih besar dari gross.", data tersimpan: 0 | BVA | **Berhasil** | `T023.png` |
| T024 | Admin mengisi gross dan tara dengan nilai yang sama | Sistem menyimpan data dengan nilai netto 0 | Gross = tara = 15: tersimpan dengan netto 0.00 | BVA | **Berhasil** | `T024.png` |
| T025 | Admin membuka form tambah Timbangan | Sistem menampilkan nomor tiket berikutnya yang dibuat otomatis dan tidak dapat diubah | Isian nomor tiket: nilai "Otomatis saat disimpan", placeholder "", tidak dapat diubah: ya. Nomor tiket berikutnya tidak ditampilkan sebelum disimpan; nomor dibuat otomatis saat disimpan | EP | **Gagal** | `T025.png` |
| T026 | Admin mengubah data timbangan dengan data yang valid | Sistem memperbarui data dan menghitung ulang netto | Gross 30 → 32: netto tersimpan 22.00 | EP | **Berhasil** | `T026.png` |
| T027 | Admin menghapus data timbangan | Sistem menghapus data timbangan dari daftar data | Tiket T024 dihapus; masih ada di database: 0; Tiket 0004 berhasil dihapus. | EP | **Berhasil** | `T027.png` |

## Tabel 3.20 Pengujian Terima Raw

| ID | Input | Expected Result | Actual Result | Teknik | Analisis | Bukti |
|---|---|---|---|---|---|---|
| T028 | Admin mencatat Terima Raw dengan gross dan tara setiap hasil olahan yang valid | Sistem menghitung netto setiap hasil olahan dan jumlah Raw yang diproses, menyimpan data, mengurangi Main Stok Raw, dan menambah Sub Stok sesuai jenis material hasil olahan | Netto baris 30,5 dan 15,5; jumlah Raw diproses terisi otomatis "46,00"; tersimpan tonase Raw 46.00 | EP | **Berhasil** | `T028.png` |
| T029 | Admin mengisi tara lebih besar dari gross pada salah satu hasil olahan | Sistem menolak data dan menampilkan pesan validasi | Tara 25 > gross 20: pesan "Baris 1: tara tidak boleh lebih besar dari gross.", data tersimpan: 0 | BVA | **Berhasil** | `T029.png` |
| T030 | Admin menyimpan Terima Raw tanpa baris hasil olahan | Sistem menolak data dan menampilkan pesan bahwa minimal satu hasil olahan wajib diisi | Tanpa baris hasil olahan: pesan "Minimal satu hasil olahan harus diisi. \| Jumlah Raw yang diproses harus lebih dari 0.", data tersimpan: 0 | EP | **Berhasil** | `T030.png` |
| T031 | Admin mengosongkan field wajib pada form Terima Raw | Sistem menampilkan pesan validasi pada field yang kosong | Tanggal dikosongkan: pesan "Tanggal wajib diisi.", data tersimpan: 0 | EP | **Berhasil** | `T031.png` |
| T032 | Admin mengisi gross atau tara hasil olahan dengan nilai negatif | Sistem menolak data dan menampilkan pesan validasi | Gross -10: pesan validasi yang terlihat: "Baris 1: gross tidak boleh negatif. / Baris 1: tara tidak boleh lebih besar dari gross."; data tersimpan: 0 | BVA | **Berhasil** | `T032.png` |
| T033 | Admin mengubah gross dan tara hasil olahan pada data Terima Raw | Sistem menghitung ulang jumlah Raw yang diproses serta menyesuaikan Main Stok Raw dan Sub Stok | Gross ABU 40 → 45: jumlah Raw diproses 51.00 ton; saldo Raw berubah -5,00, ABU berubah +5,00 | EP | **Berhasil** | `T033.png` |

## Tabel 3.21 Pengujian Jenis Pengeluaran Material

| ID | Input | Expected Result | Actual Result | Teknik | Analisis | Bukti |
|---|---|---|---|---|---|---|
| T034 | Admin mencatat tiket Timbangan dengan jenis pengeluaran Keluar Material | Sistem menyimpan tiket, mengurangi stok sesuai netto, dan tiket tidak tampil pada daftar tiket Jual Material milik Kasir | Tiket Keluar Material 0001 tersimpan, SPL berkurang 20 ton (T082); tampil di daftar tiket Jual Material Kasir: tidak | EP | **Berhasil** | `T034.png` |
| T035 | Admin mencatat tiket Timbangan dengan jenis pengeluaran Keluar Material UTM | Sistem menyimpan tiket sebagai pengiriman material kepada PT UTM, mengurangi stok sesuai netto, dan tiket tidak tampil pada daftar tiket Jual Material | Tersimpan tiket 0002 jenis "utm" netto 18.00; SPL 4.152,30 → 4.134,30; tampil di daftar Kasir: tidak | EP | **Berhasil** | `T035.png` |
| T036 | Admin mencatat tiket Timbangan dengan jenis pengeluaran Jual Material | Sistem menyimpan tiket, mengurangi stok sesuai netto, dan tiket tampil pada daftar tiket Jual Material yang belum diproses Kasir | Tersimpan tiket 0003 jenis "jual" netto 22.20; SPL 4.134,30 → 4.112,10; tampil di daftar tiket Jual Material Kasir: ya | EP | **Berhasil** | `T036.png` |
| T037 | Admin menyimpan tiket Timbangan tanpa memilih jenis pengeluaran | Sistem menolak data dan menampilkan pesan bahwa jenis pengeluaran wajib dipilih | Jenis pengeluaran tidak dipilih: pesan "Jenis keluar wajib dipilih.", data tersimpan: 0 | EP | **Berhasil** | `T037.png` |
| T038 | Admin mengubah jenis pengeluaran tiket yang belum diproses sebagai Jual Material | Sistem memperbarui jenis pengeluaran tiket | Jenis tiket T035 diubah Keluar Material UTM → Keluar Material: tersimpan "keluar" | DT | **Berhasil** | `T038.png` |
| T039 | Admin mengubah gross atau tara pada tiket yang belum diproses sebagai Jual Material | Sistem menghitung ulang netto dan menyesuaikan saldo stok sesuai netto yang baru | Tiket T021 (belum diproses) gross 30 → 32, netto 20 → 22; saldo SPL 4.112,10 → 4.110,10 (disesuaikan -2,00) | EP | **Berhasil** | `T039.png` |
| T040 | Admin mencoba mengubah atau menghapus tiket yang sudah diproses sebagai Jual Material | Sistem menolak perubahan atau penghapusan tiket | Tiket sudah diproses Jual Material: form ubah menampilkan "Tiket ini sudah diproses Kasir. Material, gross, tara, dan jenis keluar tidak dapat diubah.", isian jenis/material/gross/tara terkunci: ya (tanggal, nopol, transporter, customer tetap bisa diubah sesuai BR-14); halaman hapus tanpa tombol hapus dengan pesan "Tiket ini sudah diproses Kasir sehingga tidak dapat dihapus.", tiket masih ada: 1, data tidak berubah: ya | DT | **Berhasil** | `T040.png` |
| T041 | Admin menghapus tiket Keluar Material atau Keluar Material UTM | Sistem menghapus tiket dan mengembalikan saldo stok sesuai netto tiket tersebut | Tiket Keluar Material netto 22.00 dihapus (masih ada: 0); saldo SPL 4.110,10 → 4.132,10 | EP | **Berhasil** | `T041.png` |

## Tabel 3.22 Pengujian Penjualan Material

| ID | Input | Expected Result | Actual Result | Teknik | Analisis | Bukti |
|---|---|---|---|---|---|---|
| T042 | Kasir mengisi data penjualan material dengan data valid | Sistem menyimpan transaksi penjualan dengan status pending | Tersimpan metode cash, total 2775000.00, status pending; Jual Material JM-20261117-0001 sebesar Rp 2.775.000,00 diajukan untuk approval. | EP | **Berhasil** | `T042.png` |
| T043 | Kasir mengosongkan field wajib pada form penjualan | Sistem menampilkan pesan validasi pada field yang kosong | Harga satuan dikosongkan: pesan "Harga satuan wajib diisi.", transaksi tersimpan: tidak | EP | **Berhasil** | `T043.png` |
| T044 | Kasir menyimpan transaksi penjualan tanpa memilih tiket Timbangan | Sistem menolak data dan menampilkan pesan bahwa tiket Timbangan wajib dipilih | Form Jual Material dibuka tanpa tiket Timbangan: diarahkan ke /JualMaterial/TiketTersedia, pesan "Tiket tidak tersedia: sudah diproses atau bukan tiket jual." | EP | **Berhasil** | `T044.png` |
| T045 | Kasir memilih tiket Timbangan berstatus jual dan mengisi harga satuan | Sistem menampilkan data material, tonase netto, dan kendaraan dari tiket tanpa input ulang, serta menghitung total harga secara otomatis | Data tiket tampil tanpa input ulang (nopol BM 3601 TS: ya, material SPL: ya, netto 22,20 ton: ya); total otomatis "Rp 2.775.000,00" | EP | **Berhasil** | `T045.png` |
| T046 | Kasir memilih metode bayar cash, transfer, atau deposito | Sistem menyimpan transaksi tanpa meminta tanggal jatuh tempo | Transaksi metode cash tersimpan tanpa tanggal jatuh tempo (jatuh tempo: kosong); isian jatuh tempo tersembunyi untuk metode selain tempo | DT | **Berhasil** | `T046.png` |
| T047 | Kasir memilih metode bayar tempo tetapi tanggal jatuh tempo kosong | Sistem menolak data dan menampilkan pesan bahwa tanggal jatuh tempo wajib diisi | Tempo tanpa tanggal jatuh tempo: pesan "Tanggal jatuh tempo wajib diisi untuk pembayaran tempo.", transaksi tersimpan: tidak | DT | **Berhasil** | `T047.png` |
| T048 | Kasir memilih metode bayar tempo dan mengisi tanggal jatuh tempo | Sistem menyimpan transaksi tempo dengan status pending | Tersimpan metode tempo, jatuh tempo 2026-12-17, status pending | DT | **Berhasil** | `T048.png` |
| T049 | Kasir mengubah transaksi penjualan yang masih pending | Sistem memperbarui data transaksi penjualan | Transaksi pending diubah harga 100.000 → 105.000: tersimpan harga 105000.00, total 2100000.00, status pending | EP | **Berhasil** | `T049.png` |
| T050 | Kasir mencoba mengubah transaksi yang sudah approved | Sistem menolak perubahan data transaksi | Membuka ubah transaksi approved: diarahkan ke /JualMaterial/Detail/1, pesan "Transaksi yang sudah disetujui tidak dapat diubah atau dihapus.", data tidak berubah: ya | DT | **Berhasil** | `T050.png` |
| T051 | Kasir menghapus transaksi penjualan yang masih pending | Sistem menghapus transaksi dari daftar data | Transaksi pending dihapus; masih ada di database: 0; Jual Material JM-20261117-0004 berhasil dihapus. Tiketnya kembali tersedia untuk diproses. | EP | **Berhasil** | `T051.png` |

## Tabel 3.23 Pengujian Approval Penjualan

| ID | Input | Expected Result | Actual Result | Teknik | Analisis | Bukti |
|---|---|---|---|---|---|---|
| T052 | Super Admin membuka halaman approval penjualan | Sistem menampilkan daftar transaksi penjualan dengan status pending | Daftar approval menampilkan 10 transaksi; jumlah pending di database 10; semua berstatus menunggu: ya | EP | **Berhasil** | `T052.png` |
| T053 | Super Admin menyetujui transaksi penjualan dengan metode bayar cash, transfer, atau deposito | Sistem mengubah status menjadi approved dan membuat data laporan kas sebagai debet | Transaksi cash disetujui: status approved; laporan kas: debit 2775000.00 | DT | **Berhasil** | `T053.png` |
| T054 | Super Admin menyetujui transaksi penjualan dengan metode bayar tempo | Sistem mengubah status menjadi approved dan membuat data piutang | Transaksi tempo disetujui: status approved; piutang: belum_lunas 2200000.00 2026-12-17 | DT | **Berhasil** | `T054.png` |
| T055 | Super Admin menolak transaksi penjualan dengan mengisi catatan penolakan | Sistem mengubah status menjadi rejected dan menyimpan catatan penolakan | Ditolak dengan catatan: status rejected, catatan "Harga tidak sesuai kesepakatan" | DT | **Berhasil** | `T055.png` |
| T056 | Super Admin menolak transaksi penjualan tanpa catatan penolakan | Sistem menolak proses reject dan menampilkan pesan validasi | Tolak tanpa catatan: pesan "Catatan penolakan wajib diisi.", status tetap pending | EP | **Berhasil** | `T056.png` |
| T057 | Super Admin mencoba melakukan approval ulang pada transaksi yang sudah approved | Sistem menolak proses approval ulang | Transaksi sudah approved: tombol Setujui tampil: tidak; kiriman approval ulang langsung (POST) → HTTP 200; baris kas tetap 1, waktu approval tidak berubah: ya | DT | **Berhasil** | `T057.png` |

## Tabel 3.24 Pengujian Aju Kas

| ID | Input | Expected Result | Actual Result | Teknik | Analisis | Bukti |
|---|---|---|---|---|---|---|
| T058 | Kasir mengisi pengajuan kas dengan tanggal, keterangan, dan nominal yang valid | Sistem menyimpan pengajuan kas dengan status pending | Tersimpan nominal 1500000.00, status pending; Aju kas AK-20261117-0001 sebesar Rp 1.500.000,00 diajukan untuk approval. | EP | **Berhasil** | `T058.png` |
| T059 | Kasir mengosongkan field wajib pada form aju kas | Sistem menampilkan pesan validasi pada field yang kosong | Keperluan dikosongkan: pesan "Keterangan wajib diisi.", tetap di form: ya | EP | **Berhasil** | `T059.png` |
| T060 | Kasir mengisi nominal 0 atau bernilai negatif | Sistem menolak data dan menampilkan pesan validasi nominal | Nominal 0: pesan "Nominal harus lebih dari 0.", data tersimpan: 0. (Nominal negatif tidak bisa diketik: isian rupiah hanya menerima angka.) | BVA | **Berhasil** | `T060.png` |
| T061 | Kasir mengubah pengajuan kas yang masih pending | Sistem memperbarui data pengajuan kas | Aju kas pending diubah 1.500.000 → 1.750.000: tersimpan 1750000.00 | EP | **Berhasil** | `T061.png` |
| T062 | Kasir mencoba mengubah pengajuan kas yang sudah approved | Sistem menolak perubahan data pengajuan kas | Membuka ubah aju kas approved: diarahkan ke /AjuKas/Detail/1, pesan "Aju kas yang sudah diputuskan tidak dapat diubah atau dihapus." | DT | **Berhasil** | `T062.png` |
| T063 | Kasir menghapus pengajuan kas yang masih pending | Sistem menghapus data pengajuan kas dari daftar data | Aju kas pending dihapus; masih ada di database: 0; Aju kas AK-20261117-0002 berhasil dihapus. | EP | **Berhasil** | `T063.png` |

## Tabel 3.25 Pengujian Produksi Tanah

| ID | Input | Expected Result | Actual Result | Teknik | Analisis | Bukti |
|---|---|---|---|---|---|---|
| T064 | Admin mengisi data Produksi Tanah dengan tanggal, gross, dan tara yang valid | Sistem menghitung netto, menyimpan data, dan menambah Main Stok Tanah sebesar netto | Tersimpan netto 80.00 ton; saldo Main Stok Tanah 1.759,83 → 1.839,83 | EP | **Berhasil** | `T064.png` |
| T065 | Admin mengosongkan field wajib pada form Produksi Tanah | Sistem menampilkan pesan validasi pada field yang kosong | Gross dikosongkan: pesan "Gross wajib diisi.", data tersimpan: 0 | EP | **Berhasil** | `T065.png` |
| T066 | Admin mengisi tara lebih besar dari gross pada form Produksi Tanah | Sistem menolak data dan menampilkan pesan validasi | Tara 50 > gross 40: pesan "Tara tidak boleh lebih besar dari gross.", data tersimpan: 0 | BVA | **Berhasil** | `T066.png` |
| T067 | Admin mengubah data Produksi Tanah dengan jumlah yang valid | Sistem memperbarui data dan menyesuaikan Main Stok Tanah | Gross 120 → 130: netto 90.00 ton; saldo Main Stok Tanah 1.839,83 → 1.849,83 | EP | **Berhasil** | `T067.png` |
| T068 | Admin menghapus data Produksi Tanah | Sistem menghapus data dan mengurangi Main Stok Tanah sesuai netto data tersebut | Data dihapus (masih ada: 0); saldo Main Stok Tanah 1.849,83 → 1.759,83 | EP | **Berhasil** | `T068.png` |

## Tabel 3.26 Pengujian Pembentukan Base A dan Base B

| ID | Input | Expected Result | Actual Result | Teknik | Analisis | Bukti |
|---|---|---|---|---|---|---|
| T069 | Admin mencatat gross dan tara material olahan dan Tanah untuk Base A | Sistem menghitung jumlah Base A dari total netto bahan, mengurangi Sub Stok material olahan dan Main Stok Tanah, serta menambah Sub Stok Base A | Jumlah Base A otomatis "70,00", tersimpan 70.00 ton; saldo Base A +70,00, Tanah -40,00, BAY -30,00 | EP | **Berhasil** | `T069.png` |
| T070 | Admin mencatat gross dan tara material olahan dan Tanah untuk Base B | Sistem menghitung jumlah Base B dari total netto bahan, mengurangi Sub Stok material olahan dan Main Stok Tanah, serta menambah Sub Stok Base B | Jumlah Base B otomatis "70,00", tersimpan 70.00 ton; saldo Base B +70,00, Tanah -40,00, BAY -30,00 | EP | **Berhasil** | `T070.png` |
| T071 | Admin mengisi tara lebih besar dari gross pada salah satu bahan | Sistem menolak data dan menampilkan pesan validasi | Tara 60 > gross 50 pada Tanah: pesan "Baris 1: tara tidak boleh lebih besar dari gross.", data tersimpan: 0 | BVA | **Berhasil** | `T071.png` |
| T072 | Admin mencatat bahan pembentukan Base tanpa material Tanah | Sistem menolak data dan menampilkan pesan bahwa bahan harus memuat material olahan dan Tanah | Bahan ABU + BAY tanpa Tanah: pesan "Bahan minimal terdiri atas satu material Tanah dan satu material olahan.", data tersimpan: 0 | EP | **Berhasil** | `T072.png` |
| T073 | Admin mengosongkan field wajib pada form pembentukan Base | Sistem menampilkan pesan validasi pada field yang kosong | Produk akhir tidak dipilih: pesan "Produk akhir wajib dipilih.", data tersimpan: 0 | EP | **Berhasil** | `T073.png` |

## Tabel 3.27 Pengujian Validasi Tiket Timbangan

| ID | Input | Expected Result | Actual Result | Teknik | Analisis | Bukti |
|---|---|---|---|---|---|---|
| T074 | Admin menyimpan dua tiket Timbangan secara berurutan | Nomor tiket kedua merupakan nomor berikutnya dan berbeda dari nomor tiket pertama | Dua tiket disimpan berurutan (T035, T036): nomor 0002 lalu 0003 | EP | **Berhasil** | `T074.png` |
| T075 | Admin membuka form ubah tiket Timbangan | Nomor tiket ditampilkan tanpa dapat diubah | Form ubah tiket 0001: nomor tiket "0001", tidak dapat diubah: ya | EP | **Berhasil** | `T075.png` |
| T076 | Kasir memproses tiket Timbangan yang sudah diproses sebagai Jual Material | Tiket tidak tersedia pada daftar tiket dan sistem menolak pemrosesan ulang | Tiket 0003 (sudah diproses) tampil di daftar: tidak; dibuka langsung → diarahkan ke /JualMaterial/TiketTersedia, pesan "Tiket tidak tersedia: sudah diproses atau bukan tiket jual." | DT | **Berhasil** | `T076.png` |
| T077 | Kasir memproses tiket Timbangan berjenis Keluar Material atau Keluar Material UTM | Tiket tidak tersedia pada daftar tiket Jual Material dan sistem menolak pemrosesan | Tiket 0002 (Keluar Material) tampil di daftar: tidak; dibuka langsung → diarahkan ke /JualMaterial/TiketTersedia, pesan "Tiket tidak tersedia: sudah diproses atau bukan tiket jual." | DT | **Berhasil** | `T077.png` |

## Tabel 3.28 Pengujian Saldo Main Stok dan Sub Stok

| ID | Input | Expected Result | Actual Result | Teknik | Analisis | Bukti |
|---|---|---|---|---|---|---|
| T078 | Admin menyimpan Produksi Raw yang berasal dari kegiatan pertambangan perusahaan | Main Stok Raw bertambah sebesar netto yang dicatat | Saldo Main Stok Raw 4.769,02 → 4.790,02 (bertambah 21,00 ton = netto T014) | EP | **Berhasil** | `T078.png` |
| T079 | Admin menyimpan Produksi Raw yang berasal dari supplier | Main Stok Raw bertambah sebesar netto yang dicatat dan data tetap tercatat sebagai Produksi Raw | Tercatat sebagai Produksi Raw sumber "supplier" netto 16.00 ton; saldo Main Stok Raw 4.792,02 → 4.808,02 | EP | **Berhasil** | `T079.png` |
| T080 | Admin menyimpan Terima Raw dengan hasil olahan yang valid | Main Stok Raw berkurang dan Sub Stok bertambah sesuai jenis material, dengan total tambahan sama dengan jumlah Raw yang diproses | Perubahan saldo: Raw -46,00, ABU +30,50, BAY +15,50 (total tambahan 46,00 = Raw diproses 46) | DT | **Berhasil** | `T080.png` |
| T081 | Admin menyimpan pembentukan Base A atau Base B | Sub Stok material olahan dan Main Stok Tanah berkurang, sedangkan Sub Stok Base A atau Base B bertambah sesuai jumlah bahan yang digunakan | Base A: +70,00, Tanah -40,00, BAY -30,00; Base B: +70,00, Tanah -40,00, BAY -30,00 (lihat T069, T070) | DT | **Berhasil** | `T081.png` |
| T082 | Admin menyimpan pengeluaran material berdasarkan tiket Timbangan | Saldo Main Stok atau Sub Stok pada jenis material terkait berkurang sebesar nilai netto pada tiket | Saldo Sub Stok SPL 4.172,30 → 4.152,30 (berkurang 20,00 ton = netto tiket T021) | DT | **Berhasil** | `T082.png` |
| T083 | Super Admin menolak transaksi Jual Material yang telah mengurangi stok | Status transaksi menjadi rejected, sedangkan tiket Timbangan tidak dibatalkan dan stok material tidak dikembalikan | Transaksi demo ditolak: status rejected; tiket Timbangan masih ada: ya; saldo material 517,86 → 517,86 (tidak dikembalikan) | DT | **Berhasil** | `T083.png` |
| T084 | Pengguna membuka dashboard monitoring setelah beberapa transaksi stok | Saldo Main Stok dan Sub Stok pada dashboard sama dengan hasil perhitungan dari seluruh transaksi yang tersimpan | 10 kartu saldo dibandingkan dengan perhitungan dari seluruh mutasi di database: semua sama (contoh RAW 4.739,52, SPL 4.052,10) | EP | **Berhasil** | `T084.png` |
| T085 | Admin menyimpan tiket Timbangan jenis Jual Material dengan material Raw (Batu Kotor) | Saldo Main Stok Raw berkurang sebesar netto, dan tiket dapat diproses Kasir lalu disetujui Super Admin | Tiket Raw 0009 netto 17.50: saldo Main Stok Raw 4.757,02 → 4.739,52; diproses Kasir (status pending) lalu disetujui Super Admin (status approved) | DT | **Berhasil** | `T085.png` |
