# SPESIFIKASI SISTEM – Panduan Kerja Agent

Sistem Informasi Operasional Produksi dan Penjualan Batu Andesit – PT. Inti Teknosarana Bangun (RAD Tahap 2)

Sumber kebenaran: **Laporan Akhir PA draf 31** (diperbarui dari draf 23 pada 2026-11-02; Iterasi 5 RAD Tahap 2, Tabel 3.15 Test dan Masukan Pengguna Iterasi 5), terutama subbab 3.1.5 (proses To-Be), 3.2.4 (Penyesuaian Rancangan RAD Tahap 2), Lampiran A (use case scenario), Lampiran B (kamus data), dan subbab 3.4 (rancangan pengujian). Jika file ini bertentangan dengan laporan, **berhenti dan tanyakan ke Baim**. Jangan memilih sendiri.

---

## 0. Aturan kerja untuk agent (wajib dibaca setiap sesi)

1. Kerjakan **satu fase dalam satu waktu**, sesuai urutan di bagian 8. Jangan melompat ke fase berikutnya sebelum fase saat ini lulus kriteria selesai dan Baim mengonfirmasi.
2. Setiap selesai satu tugas, jalankan `dotnet build`. Error harus diperbaiki sebelum lanjut.
3. **Jangan mengubah skema** (nama tabel, kolom, tipe, relasi) di luar bagian 5 tanpa persetujuan Baim, karena skema ini sudah tercantum di laporan (Lampiran B).
4. Jangan menghapus database, volume Docker, container, atau migration yang sudah diterapkan. Jangan menjalankan `dotnet ef database drop` tanpa izin.
5. Jangan mengisi hasil pengujian Black Box atau UAT. Hasil pengujian dijalankan dan dicatat sendiri oleh Baim.
6. Semua teks antarmuka, pesan validasi, dan komentar penting menggunakan **Bahasa Indonesia**.
7. Jangan menambah fitur di luar ruang lingkup bagian 2.3.
8. Setelah setiap fase, centang checklist fase tersebut di file ini dan tulis ringkasan singkat di bagian 10 (Log Progres).
9. Jelaskan perubahan dengan bahasa sederhana, karena Baim masih pemula di C#.

---

## 1. Ringkasan sistem

- **Tujuan:** mencatat, menghubungkan, memvalidasi, menghitung, dan menyajikan data produksi, persediaan (Main Stok dan Sub Stok), Timbangan, material keluar, penjualan, kas, dan piutang dalam satu sistem web.
- **Bukan** aplikasi Point of Sale. Tidak ada pemesanan mandiri pelanggan, keranjang, maupun checkout. Sistem juga tidak menolak pengeluaran material berdasarkan saldo stok.
- **Pengguna (3 role):**
  - `super_admin`: pimpinan. Melakukan monitoring, approval, pengelolaan pengguna, dan penetapan target produksi.
  - `admin_operasional`: di lokasi tambang. Mencatat produksi, pengolahan, Timbangan, dan material keluar.
  - `kasir`: di kantor. Mencatat Jual Material, kas, piutang, dan aju kas.
- **Timbangan adalah proses, bukan role.**

### 1.1 Konsep material

- **Main Stok:** Raw dan Tanah.
  - Raw berasal dari tambang perusahaan atau dari supplier. Keduanya dicatat sebagai Produksi Raw.
  - Tanah adalah lapisan tanah di atas batuan dari pembukaan area tambang, dicatat sebagai Produksi Tanah.
- **Sub Stok:**
  - Material olahan hasil Stone Crusher: Base Ayakan, Batu Abu, Bronjong, Kelas S, Split, Raw Halus.
  - Base A dan Base B: material olahan **yang selalu** dicampur dengan Tanah.
- **Terima Raw:** Raw dari Main Stok yang masuk ke Stone Crusher. Ini **bukan** penerimaan dari supplier.
- **Material keluar** selalu melalui tiket Timbangan. Jenisnya ada tiga:
  - `jual`: Jual Material
  - `keluar`: Keluar Material untuk kebutuhan nonpenjualan
  - `utm`: Keluar Material UTM, pengiriman ke PT UTM
  - Tujuan spesifik setiap pengeluaran dicatat di kolom `keterangan` tiket.
- **Batu Kotor = Raw** *(keputusan Baim 2026-10-29, Tugas 12.8; menggantikan aturan draf 23 — laporan perlu direvisi)*:
  - "Raw" adalah istilah untuk Batu Kotor. Tidak ada material Batu Kotor tersendiri; material `RAW` bernama tampil **"Raw (Batu Kotor)"**.
  - Batu Kotor masuk lewat **Produksi Raw** (Main Stok RAW) dan dijual/keluar langsung lewat tiket Timbangan bermaterial `RAW`, yang **mengurangi Main Stok RAW** seperti material lain (BR-15).
  - Wajib ditimbang dan harganya per ton. Pembeli perorangan memakai customer **"Umum"** dari data master.
  - *(Riwayat: draf 23 / Fase 11 memakai material BTK berkelompok `non_stok` tanpa stok, BR-34, T085. Dihapus 2026-10-29.)*
- **Harga satuan Jual Material ditetapkan pimpinan.** Kasir hanya mencatat harga tersebut, lalu Super Admin memeriksanya saat approval (tidak ada perubahan kode, BR-17 dan BR-20 tetap).

---

## 2. Teknologi dan konvensi

### 2.1 Stack (sudah terpasang, jangan diganti)

- .NET SDK 10.0.401, `net10.0`, ASP.NET Core MVC, C# dengan Nullable enable
- Entity Framework Core 10 + `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.3
- PostgreSQL 17 di Docker, container `db-proyekakhir`, database `proyekakhir`, user `appuser`
- Bootstrap 5 dan jQuery validation (sudah ada di `wwwroot/lib`)
- Chart.js untuk grafik dashboard, dengan versi dipatok (misalnya 4.4.x)
- macOS (Apple Silicon), VS Code

### 2.2 Konvensi kode

- **Struktur folder:**
  - `Models/Entities/` berisi entity EF
  - `Models/Enums/` berisi enum
  - `ViewModels/` berisi model form dan halaman
  - `Services/` berisi logika bisnis (stok, nomor transaksi, validasi)
  - `Controllers/`
  - `Views/<Controller>/`
- **Nama tabel dan kolom di database snake_case**, persis seperti bagian 5. Gunakan `[Table("nama_tabel")]` pada setiap entity. Konversi nama properti ke snake_case dilakukan di `OnModelCreating` dengan satu fungsi `ToSnakeCase`.
- **Enum disimpan sebagai `varchar(20)`** berisi teks snake_case huruf kecil, misalnya `admin_operasional` atau `belum_lunas`. Buat satu `ValueConverter` generik dan terapkan ke semua properti enum.
- **Tipe C#:**

  | Tipe di database | Tipe C# |
  |---|---|
  | `BIGINT` | `long` |
  | `NUMERIC(12,2)` (tonase) | `decimal` dengan `HasPrecision(12,2)` |
  | `NUMERIC(15,2)` (uang) | `decimal` dengan `HasPrecision(15,2)` |
  | `NUMERIC(5,2)` dan `(10,2)` | `decimal` dengan presisi yang sama |
  | `DATE` | `DateOnly` |
  | `TIME` | `TimeOnly` |
  | `TIMESTAMPTZ` | `DateTime` dengan Kind UTC |
  | `BOOLEAN` | `bool` |

- **Waktu:** simpan dalam UTC. Untuk tampilan, konversi ke zona waktu `Asia/Jakarta`. Tanggal transaksi yang diinput pengguna (`DateOnly`) tidak dikonversi.
- **Angka dan tanggal:**
  - Tampilan memakai format Indonesia (`1.234,56`, `dd/MM/yyyy`) melalui helper `Format.cs` dengan `CultureInfo("id-ID")`.
  - **Jangan** mengubah culture model binding ke id-ID, karena input `type="number"` mengirim titik desimal.
- **Audit (F-19, NF-04):** entity yang punya `created_at`, `updated_at`, `created_by`, atau `updated_by` diisi otomatis lewat override `SaveChangesAsync`. Id pengguna diambil dari `IHttpContextAccessor` (claim `NameIdentifier`).
- **Konsistensi (NF-03):** setiap transaksi yang mengubah stok atau kas dibungkus `await using var trx = await db.Database.BeginTransactionAsync();`.
- **Pesan:** gunakan `TempData["Sukses"]` atau `TempData["Error"]` dan tampilkan di `_Layout`.
- **Hapus data** selalu memakai konfirmasi form POST di halaman. **Jangan memakai `alert()` atau `confirm()` JavaScript.**

### 2.3 Ruang lingkup

**Masuk ruang lingkup:**
- Login dan role
- Data master: material, customer, supplier, transporter
- Target produksi
- Produksi Raw, Produksi Tanah
- Terima Raw dan hasil olahan
- Pembentukan Base
- Saldo awal stok, saldo stok dan mutasi
- Timbangan dan material keluar (termasuk Raw/Batu Kotor yang dijual langsung)
- Jual Material dan approval
- Piutang (status saja), laporan kas, aju kas dan approval
- Dashboard, laporan dan ekspor
- Pengelolaan pengguna

**Tidak masuk ruang lingkup:** hutang, upah lembur, data karyawan, impor Excel, akuntansi lengkap, pemesanan pelanggan, registrasi mandiri, reset password lewat email.

---

## 3. Role dan hak akses (Tabel 3.12 laporan)

| Fitur | super_admin | admin_operasional | kasir |
|---|:-:|:-:|:-:|
| Login, dashboard monitoring | ✓ | ✓ | ✓ |
| Saldo Main Stok dan Sub Stok (lihat) | ✓ | ✓ | ✓ |
| Saldo awal stok (kelola) | | ✓ | |
| Data master (kelola) | ✓ | | |
| Target produksi (kelola) | ✓ | | |
| Pengguna (kelola) | ✓ | | |
| Produksi Raw, Produksi Tanah, Terima Raw, Pembentukan Base | | ✓ | |
| Timbangan dan material keluar | | ✓ | |
| Jual Material (proses dan ajukan) | | | ✓ |
| Approval Jual Material, approval aju kas | ✓ | | |
| Laporan kas, piutang, aju kas | | | ✓ |
| Laporan (lihat dan ekspor, sesuai kelompok) | ✓ semua | ✓ operasional | ✓ penjualan dan keuangan |
| Activity log (lihat saja) | ✓ | | |

- **Data master hanya Super Admin** *(draf 23: F-02, Tabel 3.12, Lampiran A, UAT-05; keputusan Baim 2026-10-27)*. Sebelumnya admin_operasional juga boleh.
- **Activity log hanya Super Admin dan hanya bisa dilihat** *(draf 31, Iterasi 5; use case Melihat Activity Log)*. Tidak ada ubah atau hapus untuk role mana pun.
- Gunakan konstanta `Roles.SuperAdmin = "super_admin"` dan seterusnya, lalu `[Authorize(Roles = ...)]` di controller atau action.
- Akses tanpa izin diarahkan ke halaman `/Akun/AksesDitolak` yang berisi pesan **"Anda tidak memiliki izin untuk mengakses halaman ini."** (T011, T012).
- Menu di `_Layout` hanya menampilkan item sesuai role.

---

## 4. Aturan bisnis (wajib diterapkan di Services, bukan di View)

### Produksi Raw (F-03)

- **BR-01:**
  - Tanggal, sumber, nopol truk, gross, dan tara wajib diisi. Nopol wajib untuk sumber tambang maupun supplier, maksimal 20 karakter, dirapikan (trim, spasi tunggal, huruf besar). *(Keputusan Baim 2026-10-25.)*
  - *(keputusan Baim 2026-10-27, Tugas 12.6)* Berat diinput sebagai **gross** (truk bermuatan) dan **tara** (truk kosong) dengan aturan BR-12: tidak negatif dan tara ≤ gross. `tonase` = netto = gross − tara, dihitung server (2 desimal); netto inilah yang masuk Main Stok Raw dan dipakai menghitung produktivitas.
  - Tonase (netto) tidak boleh negatif. Nilai 0 diterima (T017, T018).
- **BR-02:** jika sumber = `supplier`, maka `supplier_id` wajib diisi, jam boleh kosong, dan produktivitas tidak dihitung (null).
- **BR-03:** jika sumber = `tambang`:
  - `jam_mulai` dan `jam_selesai` wajib diisi.
  - `jam_selesai` harus lebih besar dari `jam_mulai` (T016).
  - `total_jam` = selisih dalam jam, dibulatkan 2 desimal.
  - `produktivitas_per_jam` = tonase ÷ total_jam, dibulatkan 2 desimal.
- **BR-04:** simpan, ubah, atau hapus Produksi Raw selalu menyesuaikan mutasi stok (BR-30).

### Produksi Tanah (F-04)

- **BR-05:** tanggal, gross, dan tara wajib diisi. Aturan gross/tara sama dengan BR-12; `tonase` = netto = gross − tara dihitung server dan tidak boleh negatif (T064–T068). *(Gross/tara: keputusan Baim 2026-10-27, Tugas 12.6.)*

### Terima Raw (F-05, F-06)

- **BR-06:**
  - `tonase_raw` lebih dari 0.
  - Minimal satu baris detail.
  - Setiap detail memakai material berkategori `olahan`, tanpa material ganda, dengan tonase lebih dari 0.
  - *(keputusan Baim 2026-10-29, Tugas 12.7)* Setiap detail diinput sebagai **gross** dan **tara** (aturan BR-12); `tonase` detail = netto = gross − tara. `tonase_raw` **tidak diketik**, dihitung server dari total netto detail.
- **BR-07:** jumlah tonase detail **harus sama persis** dengan `tonase_raw` (dibandingkan pada 2 desimal). Jika tidak sama, tampilkan pesan **"Total hasil olahan harus sama dengan jumlah Raw yang diproses."** dan data tidak disimpan (T028–T030, WB-01 s.d. WB-03). Sejak Tugas 12.7 `tonase_raw` = total netto sehingga lewat form selalu sama; aturan tetap diperiksa `TerimaRawValidator` (WB-01 s.d. WB-03 tetap berlaku).

### Pembentukan Base (F-07)

- **BR-08:** `material_base_id` wajib material berkategori `base` (Base A atau Base B).
- **BR-09:**
  - Detail bahan minimal memuat **satu material Tanah dan satu material olahan**.
  - Tidak boleh ada material ganda.
  - Tonase setiap bahan lebih dari 0.
  - *(keputusan Baim 2026-10-29, Tugas 12.7)* Setiap bahan diinput sebagai **gross** dan **tara** (aturan BR-12); `tonase` bahan = netto. `tonase_hasil` **tidak diketik**, dihitung server dari total netto bahan.
- **BR-10:** jumlah tonase bahan **harus sama** dengan `tonase_hasil`. Jika tidak, tampilkan pesan **"Jumlah produk akhir harus sama dengan jumlah seluruh bahan."** (T069–T073, WB-08, WB-09). Sejak Tugas 12.7 `tonase_hasil` = total netto bahan sehingga lewat form selalu sama; aturan tetap diperiksa `PembentukanBaseValidator`.

### Timbangan dan material keluar (F-09, F-10, F-11)

- **BR-11:**
  - Wajib diisi: tanggal, nopol, material, gross, tara, dan jenis keluar. Nomor tiket diisi sistem (BR-13).
  - `customer_id` wajib jika jenis = `jual`.
- **BR-12:**
  - Gross dan tara tidak boleh negatif.
  - Tara tidak boleh lebih besar dari gross (T023).
  - Netto = gross − tara, dihitung di server. Netto 0 diterima (T024).
- **BR-13:**
  - *(keputusan Baim 2026-10-27, Tugas 12.5)* `nomor_tiket` **dibuat sistem** saat tiket disimpan: angka urut 4 digit (`0001`, `0002`, …) dari sequence PostgreSQL `nomor_tiket_seq`. Admin tidak mengetik dan tidak dapat mengubah nomor tiket; saat ubah tiket nomornya tetap.
  - Angka yang sudah diambil tidak dipakai ulang, termasuk setelah tiketnya dihapus. Nomor otomatis yang sama dengan tiket lama (diketik manual sebelum perubahan ini) dilewati.
  - `nomor_tiket` tetap harus unik di seluruh tabel `timbangan` (dinormalisasi trim dan huruf besar). Nomor yang sudah dipakai tidak boleh digunakan (**"Nomor tiket sudah digunakan."**, WB-04, WB-05: `TiketValidator.BolehDipakai` dipakai saat memilih nomor otomatis).
  - Dijaga di service **dan** dengan unique index. T025 dan T074–T075 (input nomor ganda) tidak dapat terjadi lagi lewat form karena nomor tidak diinput pengguna.
- **BR-14:** Timbangan yang sudah memiliki data `jual_material` (status apa pun) **tidak dapat dihapus**, data fisiknya (material, gross, tara, jenis) tidak dapat diubah, dan jenisnya tidak dapat diganti dari `jual`.
- **BR-15:** simpan Timbangan membuat mutasi **keluar** sebesar netto pada `material_id` (T082). Hal ini berlaku untuk ketiga jenis keluar dan semua material, termasuk RAW (Batu Kotor) yang dijual langsung.

### Batu Kotor (dihapus 2026-10-29)

- **BR-34:** *dihapus (keputusan Baim 2026-10-29, Tugas 12.8).* Batu Kotor = Raw, sehingga tidak ada lagi material `non_stok`; tiket Batu Kotor adalah tiket material RAW dan mengikuti BR-11 s.d. BR-15. Kasus uji T085 tidak berlaku lagi.

### Jual Material dan approval (F-12, F-13, F-14)

- **BR-16:** Kasir hanya bisa memproses tiket berjenis `jual` yang belum memiliki `jual_material`.
  - Data fisik (tanggal, nopol, customer, material, gross, tara, netto) ditampilkan dari tiket dan **tidak dapat diinput ulang** (T045).
- **BR-17:**
  - `harga_satuan` lebih dari 0.
  - `total_harga` = netto × harga_satuan, dibulatkan 2 desimal, dihitung di server.
  - `metode_bayar` wajib diisi.
  - Jika `tempo`, `tanggal_jatuh_tempo` wajib diisi.
  - Jika bukan tempo, `tanggal_jatuh_tempo` dikosongkan.
- **BR-18:**
  - Transaksi baru berstatus `pending`.
  - Nomor transaksi `JM-yyyyMMdd-NNNN` (urut per hari).
- **BR-19:**
  - Kasir dapat mengubah atau menghapus transaksi berstatus `pending` atau `rejected`.
  - Transaksi `approved` tidak dapat diubah atau dihapus (T049–T051).
  - Mengubah transaksi `rejected` lalu mengajukan ulang mengembalikan status ke `pending` dan mengosongkan `catatan_reject`.
- **BR-20:** Approval hanya untuk status `pending` (T057). Saat disetujui:
  - Status diubah ke `approved`, lalu `approved_by` dan `approved_at` diisi.
  - Jika metode `cash`, `transfer`, atau `deposito`, buat `lap_kas` jenis `debit`:
    - nominal = total_harga
    - tanggal = tanggal approval (Asia/Jakarta)
    - keterangan "Penjualan {nomor_transaksi}"
    - `jual_material_id` diisi
  - Jika metode `tempo`, buat `piutang`:
    - nominal = total_harga
    - `tanggal_jatuh_tempo` disalin
    - status `belum_lunas`
- **BR-21:**
  - Penolakan **wajib** mengisi `catatan_reject` (T055, T056).
  - Penolakan **tidak** mengubah Timbangan dan **tidak** mengubah mutasi stok (T083).

### Piutang (status saja)

- **BR-22:** piutang hanya dibuat otomatis oleh BR-20. Kasir hanya bisa menandai `lunas` dengan mengisi `tanggal_lunas`. Tidak ada pencatatan kas otomatis saat pelunasan.

### Aju kas dan laporan kas (F-15)

- **BR-23:**
  - Nominal lebih dari 0 (T060).
  - Nomor `AK-yyyyMMdd-NNNN`.
  - Ubah atau hapus hanya untuk status `pending` (T061–T063).
- **BR-24:**
  - Saat aju kas disetujui, status diubah ke `approved` dan dibuat `lap_kas` jenis `kredit` sebesar nominal dengan `aju_kas_id` diisi.
  - Penolakan wajib mengisi catatan.
- **BR-25:** pengembalian dana hanya untuk aju kas yang `approved`. `nominal_refund` lebih dari 0 dan tidak lebih besar dari nominal. Data ini hanya dicatat, tanpa membuat `lap_kas` baru.
- **BR-26:**
  - Kasir dapat menambah, mengubah, dan menghapus transaksi `lap_kas` **manual** (kedua FK kosong).
  - Baris yang berasal dari Jual Material atau aju kas hanya bisa dilihat.
  - Saldo kas = Σ debit − Σ kredit, ditampilkan sebagai saldo berjalan per tanggal.

### Target dan dashboard (F-16)

- **BR-27:** target produksi berisi tonase dan rentang tanggal. Rentang target tidak boleh tumpang tindih dengan target lain.
- **BR-28:** realisasi produksi = jumlah tonase Produksi Raw **sumber tambang** dalam rentang target. Raw dari supplier ditampilkan terpisah sebagai informasi. *(Dikonfirmasi Baim 2026-10-25.)*
- **BR-29:** produktivitas periode = Σ tonase Raw tambang ÷ Σ total_jam Raw tambang pada periode filter.

### Stok (inti sistem)

- **BR-30: Tabel `mutasi_stok` adalah satu-satunya sumber saldo.**

  | Sumber | Mutasi |
  |---|---|
  | `produksi_raw` | masuk, material Raw |
  | `produksi_tanah` | masuk, material Tanah |
  | `terima_raw` | keluar Raw sebesar tonase_raw, dan masuk setiap material olahan sesuai detail |
  | `pembentukan_base` | keluar setiap bahan sesuai detail, dan masuk material Base sebesar tonase_hasil |
  | `timbangan` | keluar material sebesar netto |
  | `saldo_awal` | masuk, `sumber_id` null. Diinput Admin Operasional saat sistem mulai dipakai |

- **BR-31:**
  - Saat transaksi **diubah**, hapus semua mutasi dengan `sumber_tipe` + `sumber_id` transaksi itu, lalu buat ulang.
  - Saat transaksi **dihapus**, mutasinya ikut dihapus.
  - Semua langkah ini berada dalam satu database transaction.
- **BR-32:**
  - Saldo per material = Σ masuk − Σ keluar. Semua material (berkelompok `main` dan `sub`) dihitung dan ditampilkan.
  - Saldo negatif **tetap disimpan dan ditampilkan** dengan badge peringatan **"Saldo negatif – periksa kembali data"**.
  - **Tidak pernah memblokir penyimpanan.**
- **BR-33:** saldo pada dashboard harus sama dengan saldo hasil perhitungan dari mutasi (T084).

### Login dan activity log (Iterasi 5, draf 31, 2026-11-02)

- **BR-35 (penguncian akun):** dihitung per akun. Setiap login gagal karena password salah menambah `failed_login_count`. Pada kegagalan ke-**5** berturut-turut, akun dikunci **15 menit** (`lockout_end` = waktu sekarang + 15 menit). Login berhasil mereset hitungan ke 0. Selama terkunci, percobaan tidak menambah hitungan dan tidak memperpanjang kunci. Setelah kunci habis, hitungan mulai dari 0.
- **BR-36 (pesan login tetap umum):** email tidak terdaftar dan password salah tetap menampilkan "Email atau password tidak sesuai." (T002), termasuk saat akun terkunci. Pesan kunci *(disetujui Baim 2026-11-02)* hanya muncul bila password yang diketik **benar**, sehingga keberadaan email tidak bocor ke penebak password.
- **BR-37 (CAPTCHA):** form login memuat CAPTCHA buatan sendiri di server (tanpa internet dan tanpa akun Google): gambar kode angka acak, jawabannya disimpan di session dan hanya berlaku satu kali. CAPTCHA diperiksa sebelum password; CAPTCHA salah tidak dihitung sebagai login gagal.
- **BR-38 (activity log otomatis):** aktivitas **tambah, ubah, hapus, approve, tolak** oleh pengguna yang login dicatat di `activity_logs` dalam transaksi database yang sama dengan perubahan datanya. Isi: pengguna, role saat itu (teks), modul (nama tabel), id data, nilai sebelum dan sesudah (`jsonb`), waktu.
  - `password_hash`, `failed_login_count`, dan `lockout_end` **tidak pernah** dicatat; perubahan password hanya ditandai `"password": "(diubah)"`.
  - `mutasi_stok` tidak dicatat terpisah (dibuat sistem dari transaksi sumber, yang sudah tercatat), **kecuali saldo awal stok** (`sumber_tipe = saldo_awal`) yang diinput langsung Admin Operasional *(Tugas 13.8)*.
  - Perubahan tanpa pengguna login (seed, data demo, proses login) tidak dicatat.
- **BR-39 (activity log hanya dibaca):** hanya Super Admin yang bisa melihat, dengan filter tanggal, pengguna, modul, dan aksi. Tidak ada halaman atau aksi ubah/hapus.

---

## 5. Model data (sama dengan Lampiran B – jangan diubah)

Semua `id` bertipe `BIGINT` identity. Kolom bertanda `?` boleh null. Unique index ditulis dengan **UQ**.

### Tabel `users`

| Kolom | Tipe |
|---|---|
| `id` | |
| `name` | VARCHAR(100) |
| `email` | VARCHAR(150), UQ |
| `password_hash` | VARCHAR(255) |
| `role` | VARCHAR(20), nilai `super_admin` \| `admin_operasional` \| `kasir` |
| `is_active` | BOOLEAN, default true |
| `failed_login_count` | INT, default 0 *(Iterasi 5, BR-35)* |
| `lockout_end` | TIMESTAMPTZ? *(Iterasi 5, BR-35; null = tidak terkunci)* |
| `created_at` | TIMESTAMPTZ |
| `updated_at` | TIMESTAMPTZ? |

### Tabel `activity_logs` *(Iterasi 5, draf 31; disetujui Baim 2026-11-02)*

Relasi **users 1 — N activity_logs**. Hanya ditambah, tidak pernah diubah atau dihapus oleh aplikasi.

| Kolom | Tipe |
|---|---|
| `id` | |
| `user_id` | FK → users |
| `role` | VARCHAR(20), role saat aktivitas (teks, bukan FK) |
| `aksi` | VARCHAR(20), nilai `tambah` \| `ubah` \| `hapus` \| `approve` \| `tolak` |
| `modul` | VARCHAR(50), nama tabel, mis. `produksi_raw` |
| `data_id` | BIGINT, id baris yang diubah |
| `nilai_sebelum` | JSONB? (null untuk tambah) |
| `nilai_sesudah` | JSONB? (null untuk hapus) |
| `created_at` | TIMESTAMPTZ |

### Tabel `materials`

| Kolom | Tipe |
|---|---|
| `id` | |
| `kode` | VARCHAR(20), UQ |
| `nama` | VARCHAR(100) |
| `kelompok` | VARCHAR(20), nilai `main` \| `sub` *(non_stok draf 23 dihapus 2026-10-29)* |
| `kategori` | VARCHAR(20), nilai `raw` \| `tanah` \| `olahan` \| `base` *(batu_kotor draf 23 dihapus 2026-10-29)* |
| `is_active` | BOOLEAN |

### Tabel `customers` dan `suppliers`

| Kolom | Tipe |
|---|---|
| `id` | |
| `nama` | VARCHAR(150) |
| `telepon` | VARCHAR(20)? |
| `alamat` | TEXT? |
| `is_active` | BOOLEAN |

### Tabel `transporters`

| Kolom | Tipe |
|---|---|
| `id` | |
| `nama` | VARCHAR(150) |
| `telepon` | VARCHAR(20)? |
| `is_active` | BOOLEAN |

### Tabel `targets`

| Kolom | Tipe |
|---|---|
| `id` | |
| `tonase_target` | NUMERIC(12,2) |
| `tanggal_mulai` | DATE |
| `tanggal_selesai` | DATE |
| `keterangan` | TEXT? |
| `created_by` | FK users |
| `updated_by` | FK users? |
| `created_at` | TIMESTAMPTZ |
| `updated_at` | TIMESTAMPTZ? |

### Tabel `produksi_raw`

| Kolom | Tipe |
|---|---|
| `id` | |
| `tanggal` | DATE |
| `sumber` | VARCHAR(20), nilai `tambang` \| `supplier` |
| `supplier_id` | FK? |
| `nopol` | VARCHAR(20) *(ditambah 2026-10-25, migration `TambahNopolProduksiRaw`)* |
| `gross` | NUMERIC(12,2) *(ditambah 2026-10-28, migration `TambahGrossTaraProduksi`)* |
| `tara` | NUMERIC(12,2) *(ditambah 2026-10-28)* |
| `tonase` | NUMERIC(12,2) — netto = gross − tara |
| `jam_mulai` | TIME? |
| `jam_selesai` | TIME? |
| `total_jam` | NUMERIC(5,2)? |
| `produktivitas_per_jam` | NUMERIC(10,2)? |
| `keterangan` | TEXT? |
| `created_by`, `updated_by`?, `created_at`, `updated_at`? | audit |

### Tabel `produksi_tanah`

| Kolom | Tipe |
|---|---|
| `id` | |
| `tanggal` | DATE |
| `gross` | NUMERIC(12,2) *(ditambah 2026-10-28, migration `TambahGrossTaraProduksi`)* |
| `tara` | NUMERIC(12,2) *(ditambah 2026-10-28)* |
| `tonase` | NUMERIC(12,2) — netto = gross − tara |
| `keterangan` | TEXT? |
| `created_by`, `updated_by`?, `created_at`, `updated_at`? | audit |

### Tabel `terima_raw`

| Kolom | Tipe |
|---|---|
| `id` | |
| `tanggal` | DATE |
| `tonase_raw` | NUMERIC(12,2) |
| `keterangan` | TEXT? |
| `created_by`, `updated_by`?, `created_at`, `updated_at`? | audit |

### Tabel `terima_raw_detail`

UQ(`terima_raw_id`, `material_id`). Hapus berantai (cascade) dari `terima_raw`.

| Kolom | Tipe |
|---|---|
| `id` | |
| `terima_raw_id` | FK |
| `material_id` | FK |
| `gross` | NUMERIC(12,2) *(ditambah 2026-10-29, migration `TambahGrossTaraDetail`)* |
| `tara` | NUMERIC(12,2) *(ditambah 2026-10-29)* |
| `tonase` | NUMERIC(12,2) — netto = gross − tara |

### Tabel `pembentukan_base`

| Kolom | Tipe |
|---|---|
| `id` | |
| `tanggal` | DATE |
| `material_base_id` | FK materials |
| `tonase_hasil` | NUMERIC(12,2) |
| `keterangan` | TEXT? |
| `created_by`, `updated_by`?, `created_at`, `updated_at`? | audit |

### Tabel `pembentukan_base_detail`

UQ(`pembentukan_base_id`, `material_id`). Hapus berantai (cascade).

| Kolom | Tipe |
|---|---|
| `id` | |
| `pembentukan_base_id` | FK |
| `material_id` | FK |
| `gross` | NUMERIC(12,2) *(ditambah 2026-10-29, migration `TambahGrossTaraDetail`)* |
| `tara` | NUMERIC(12,2) *(ditambah 2026-10-29)* |
| `tonase` | NUMERIC(12,2) — netto = gross − tara |

### Tabel `mutasi_stok`

Index (`material_id`, `tanggal`) dan (`sumber_tipe`, `sumber_id`).

| Kolom | Tipe |
|---|---|
| `id` | |
| `tanggal` | DATE |
| `material_id` | FK |
| `arah` | VARCHAR(20), nilai `masuk` \| `keluar` |
| `tonase` | NUMERIC(12,2) |
| `sumber_tipe` | VARCHAR(20), nilai `saldo_awal` \| `produksi_raw` \| `produksi_tanah` \| `terima_raw` \| `pembentukan_base` \| `timbangan` |
| `sumber_id` | BIGINT?, **tanpa FK** (relasi logis) |
| `created_at` | TIMESTAMPTZ |

### Tabel `timbangan`

| Kolom | Tipe |
|---|---|
| `id` | |
| `nomor_tiket` | VARCHAR(50), UQ — diisi dari sequence `nomor_tiket_seq` (migration `TambahUrutanNomorTiket`, Tugas 12.5) |
| `tanggal` | DATE |
| `nopol` | VARCHAR(20) |
| `transporter_id` | FK? |
| `customer_id` | FK? |
| `material_id` | FK |
| `gross` | NUMERIC(12,2) |
| `tara` | NUMERIC(12,2) |
| `netto` | NUMERIC(12,2) |
| `jenis_keluar` | VARCHAR(20), nilai `jual` \| `keluar` \| `utm` |
| `keterangan` | TEXT? |
| `created_by`, `updated_by`?, `created_at`, `updated_at`? | audit |

### Tabel `jual_material`

| Kolom | Tipe |
|---|---|
| `id` | |
| `nomor_transaksi` | VARCHAR(30), UQ |
| `timbangan_id` | FK, UQ |
| `harga_satuan` | NUMERIC(15,2) |
| `total_harga` | NUMERIC(15,2) |
| `metode_bayar` | VARCHAR(20), nilai `cash` \| `transfer` \| `deposito` \| `tempo` |
| `tanggal_jatuh_tempo` | DATE? |
| `status` | VARCHAR(20), nilai `pending` \| `approved` \| `rejected`, default `pending` |
| `catatan_reject` | TEXT? |
| `created_by` | FK |
| `approved_by` | FK? |
| `approved_at` | TIMESTAMPTZ? |
| `created_at` | TIMESTAMPTZ |
| `updated_at` | TIMESTAMPTZ? |

### Tabel `piutang`

| Kolom | Tipe |
|---|---|
| `id` | |
| `jual_material_id` | FK, UQ |
| `nominal` | NUMERIC(15,2) |
| `tanggal_jatuh_tempo` | DATE |
| `status` | VARCHAR(20), nilai `belum_lunas` \| `lunas` |
| `tanggal_lunas` | DATE? |
| `updated_by` | FK? |
| `created_at` | TIMESTAMPTZ |
| `updated_at` | TIMESTAMPTZ? |

### Tabel `aju_kas`

| Kolom | Tipe |
|---|---|
| `id` | |
| `nomor_pengajuan` | VARCHAR(30), UQ |
| `tanggal` | DATE |
| `keterangan` | TEXT |
| `nominal` | NUMERIC(15,2) |
| `status` | VARCHAR(20), nilai `pending` \| `approved` \| `rejected` |
| `catatan_reject` | TEXT? |
| `tanggal_refund` | DATE? |
| `nominal_refund` | NUMERIC(15,2)? |
| `created_by` | FK |
| `approved_by` | FK? |
| `approved_at` | TIMESTAMPTZ? |
| `created_at` | TIMESTAMPTZ |
| `updated_at` | TIMESTAMPTZ? |

### Tabel `lap_kas`

| Kolom | Tipe |
|---|---|
| `id` | |
| `tanggal` | DATE |
| `jenis` | VARCHAR(20), nilai `debit` \| `kredit` |
| `nominal` | NUMERIC(15,2) |
| `keterangan` | TEXT |
| `jual_material_id` | FK?, UQ |
| `aju_kas_id` | FK?, UQ |
| `created_by` | FK |
| `created_at` | TIMESTAMPTZ |

### Aturan FK

- Semua FK memakai `DeleteBehavior.Restrict`, kecuali detail ke header yang memakai `Cascade`.
- Data master yang sudah dipakai transaksi tidak dihapus, cukup dinonaktifkan (`is_active = false`).

### Seed data (lewat `HasData` atau seeder saat startup)

**Material:**

| Kode | Nama | Kelompok | Kategori |
|---|---|---|---|
| RAW | Raw (Batu Kotor) | main | raw |
| TNH | Tanah | main | tanah |
| BAY | Base Ayakan | sub | olahan |
| ABU | Batu Abu | sub | olahan |
| BRJ | Bronjong | sub | olahan |
| KLS | Kelas S | sub | olahan |
| SPL | Split | sub | olahan |
| RHL | Raw Halus | sub | olahan |
| BSA | Base A | sub | base |
| BSB | Base B | sub | base |

RAW dan TNH dikunci: kategori dan kelompok tidak bisa diubah, dan tidak bisa dinonaktifkan. Material BTK (draf 23) dihapus oleh migration `HapusMaterialBatuKotor` (2026-10-29); migration ini dibatalkan bila masih ada tiket bermaterial BTK, dan nama RAW diubah menjadi "Raw (Batu Kotor)".

**Super Admin awal:**
- Email dan password diambil dari konfigurasi `Seed:SuperAdminEmail` dan `Seed:SuperAdminPassword` (simpan dengan `dotnet user-secrets`, **jangan ditulis di kode**).
- Password di-hash dengan `PasswordHasher<User>`.

---

## 6. Halaman per modul (ringkas, rinci di Lampiran A)

| Controller | Halaman dan aksi |
|---|---|
| `AkunController` | Login (email, password dengan tombol tampilkan/sembunyikan, CAPTCHA), Logout, AksesDitolak |
| `PenggunaController` | Index, Create, Edit (password opsional saat edit), Nonaktifkan |
| `ActivityLogController` | Index (filter tanggal WIB, pengguna, modul, aksi; 50 per halaman), Detail (nilai sebelum/sesudah). Hanya GET, khusus Super Admin |
| `MaterialController`, `CustomerController`, `SupplierController`, `TransporterController` | Index (cari), Create, Edit, Nonaktifkan/Aktifkan |
| `TargetController` | Index, Create, Edit, Delete |
| `ProduksiRawController` | Index (filter tanggal dan sumber), Create, Edit, Delete. Field supplier dan jam tampil atau tersembunyi sesuai sumber, dengan validasi server tetap berlaku |
| `ProduksiTanahController` | Index, Create, Edit, Delete |
| `TerimaRawController` | Index, Create, Edit, Delete, Detail. Form memakai baris dinamis (tambah atau hapus baris material olahan) dengan total berjalan yang dihitung JS. **Validasi final tetap di server** |
| `PembentukanBaseController` | sama seperti Terima Raw. Bahan bisa material olahan atau Tanah |
| `TimbanganController` | Index (filter jenis keluar dan tanggal; tab Jual / Keluar / UTM), Create, Edit, Delete, Detail. Netto tampil otomatis via JS dan dihitung ulang di server |
| `StokController` | Index (saldo material Main/Sub, dengan badge negatif), Mutasi (riwayat per material dan periode), SaldoAwal (kelola, khusus admin_operasional) |
| `JualMaterialController` | Index (status), TiketTersedia, Create(timbanganId), Edit, Delete, Detail |
| `ApprovalController` | Penjualan (daftar pending, detail, setujui/tolak dengan catatan), AjuKas (sama) |
| `KasController` | Index (saldo berjalan, filter periode), Create/Edit/Delete untuk baris manual |
| `PiutangController` | Index (filter status, sorot yang jatuh tempo ≤ 7 hari), TandaiLunas |
| `AjuKasController` | Index, Create, Edit, Delete, Refund |
| `DashboardController` | Index dengan filter periode (default bulan berjalan) |
| `LaporanController` | daftar laporan sesuai role, tampilan tabel read-only, dan tombol **Ekspor Excel** (.xlsx: judul, perusahaan, periode, header tebal, angka `#,##0.00`, tanggal `dd/mm/yyyy`, total tebal; *keputusan Baim 2026-10-27, menggantikan CSV*), dan kolom **Cari** yang ikut menyaring hasil ekspor (Tugas 12.3) |

### Isi dashboard (F-16)

**Kartu:**
- Capaian target aktif (realisasi ÷ target, dalam %)
- Produksi Raw tambang
- Raw dari supplier
- Produksi Tanah
- Produktivitas (ton/jam)
- Tonase keluar per jenis
- Penjualan approved (ton dan rupiah) *(rincian material stok / Batu Kotor draf 23 dihapus 2026-10-29)*
- **Kartu saldo per material** *(keputusan Baim 2026-10-27)*: satu kartu untuk setiap material main/sub (Raw, Tanah, setiap olahan, Base A, Base B), dikelompokkan Main Stok dan Sub Stok, berisi saldo (ton) dan badge negatif. Kartu dibentuk dari data `materials`, sehingga material baru yang ditambahkan Super Admin otomatis mendapat kartu tanpa ubah kode. Material nonaktif yang saldonya 0 tidak ditampilkan; yang saldonya bukan 0 tetap ditampilkan agar selisih tidak tersembunyi. Angka sama dengan halaman Stok (BR-33)
- Penerimaan kas
- Piutang belum lunas (jumlah dan nominal)
- Transaksi menunggu approval

**Grafik (Chart.js):**
- Produksi Raw harian
- Saldo stok per material (bar, warna berbeda untuk negatif)
- Penjualan harian
- Material keluar per jenis
- *(Grafik Batu Kotor harian dari Fase 11 dihapus 2026-10-29: Batu Kotor = RAW sehingga sudah tampil di kartu/grafik saldo RAW dan grafik keluar per jenis.)*

### Laporan

| Kelompok | Laporan |
|---|---|
| Operasional | Produksi Raw, Produksi Tanah, Terima Raw (dengan detail), Pembentukan Base (dengan detail), Timbangan / material keluar per jenis, Mutasi stok |
| Penjualan dan keuangan | Jual Material (filter status), Kas, Piutang, Aju kas |

---

## 7. Pengujian

- **Whitebox (WB-01 s.d. WB-09, Tabel 3.27):** buat project xUnit **di luar folder project utama**, yaitu `~/Developer/CSharp/ProyekAkhir.Tests`, yang mereferensikan `../ProyekAkhir/ProyekAkhir.csproj`. Jangan membuat folder test di dalam `ProyekAkhir/`, karena file `.cs`-nya akan ikut terkompilasi ke project utama.
- Agar dapat diuji tanpa database, logika berikut dibuat sebagai **kelas murni**:

  | Kelas | Fungsi | Unit uji |
  |---|---|---|
  | `TerimaRawValidator.Validasi(tonaseRaw, details)` | | WB-01 s.d. WB-03 |
  | `TiketValidator.BolehDipakai(nomorTiket, IEnumerable<string> tiketTerpakai)` | | WB-04, WB-05 |
  | `MutasiBuilder.UntukTerimaRaw(...)` | mengembalikan daftar mutasi atau error | WB-06, WB-07 |
  | `MutasiBuilder.UntukPembentukanBase(...)` | | WB-08, WB-09 |

  Service EF hanya memanggil kelas-kelas tersebut.
- Satu method test untuk setiap jalur WB, dengan nama yang jelas, misalnya `WB01_TotalOlahanSamaDenganRaw_Valid`.
- **Black Box (T001–T084)** dan **UAT** dijalankan manual oleh Baim. Agent hanya memastikan perilaku sesuai bagian 4.
- **Kasus uji draf 23** (T085 tidak berlaku lagi sejak 2026-10-29):

  | Kasus uji | Aturan |
  |---|---|
  | T034–T037 (jenis keluar dipilih di form Timbangan, tiket jual tampil di daftar Kasir, jenis wajib) | BR-11, BR-15, BR-16 |
  | T038–T041 (ubah jenis/gross/tara sebelum diproses, kunci setelah diproses, hapus mengembalikan stok) | BR-14, BR-31 |
  | T046–T048, T053–T054 (metode `tempo` menggantikan invoice) | BR-17, BR-20 |
  | T060 (nominal 0 atau negatif ditolak) | BR-23 |
  | T074–T075 (nomor tiket unik) | BR-13 |
  | T076–T077 (tiket sudah diproses atau non-jual tidak bisa diproses Kasir) | BR-16 |
  | ~~T085~~ (tiket Batu Kotor tanpa mengubah saldo) | ~~BR-34~~ dihapus 2026-10-29: tiket Batu Kotor = tiket RAW, mengurangi saldo RAW (BR-15) |
- **Security Testing (pengujian keempat, Fase 14, arahan dosen 2026-11-16):** dua bagian.
  1. **OWASP ZAP baseline scan** sebelum dan sesudah perbaikan header keamanan (`docs/security/zap-baseline-sebelum.*` dan `zap-baseline-sesudah.*`). ZAP hanya menjangkau halaman tanpa login (Login, CAPTCHA, file statis) karena login wajib CAPTCHA.
  2. **Kasus uji keamanan fungsional ST-01 s.d. ST-13** (label sementara, nomor final ditentukan Baim; aspek OWASP Top 10 2021): autentikasi (BR-35 s.d. BR-37), kontrol akses, kriptografi password, SQL injection, XSS, CSRF, konfigurasi. ST-01 s.d. ST-12 dibuat sebagai integration test (`WebApplicationFactory`) di `ProyekAkhir.Tests` dengan database uji terpisah, ST-13 adalah perbandingan hasil ZAP.
  - Hasil uji keamanan **hanya ditulis setelah benar-benar dijalankan**, termasuk yang gagal beserta perbaikannya.

---

## 8. Rencana kerja bertahap

Centang `[x]` setelah selesai dan dibuild. Satu fase = satu sesi agent.

### Fase 0 – Persiapan

- [x] `git init`, `dotnet new gitignore`, commit awal ("kondisi awal").
- [x] Pastikan container `db-proyekakhir` berjalan (`docker ps`).
- [x] Pasang `Microsoft.EntityFrameworkCore.Design` dengan versi mayor 10 yang sama dengan EF Core dari Npgsql.
- [x] Pastikan `dotnet ef --version` berfungsi. Jika belum ada, pasang dengan `dotnet tool install --global dotnet-ef` versi 10.x.
- [x] Pindahkan connection string ke `dotnet user-secrets`. `appsettings.json` hanya berisi placeholder.
- [x] Tambahkan `Format.cs` (helper angka dan tanggal id-ID) dan konstanta `Roles`.

**Selesai jika:** build sukses dan commit tersimpan.

### Fase 1 – Model, DbContext, migration

- [x] Buat enum di `Models/Enums` beserta converter snake_case.
- [x] Buat 18 entity sesuai bagian 5 (terverifikasi dengan Lampiran B draf 21: 18 tabel database; angka 19 adalah jumlah tabel Word termasuk tabel daftar isi), lengkap dengan `[Table]`, navigasi, dan presisi decimal.
- [x] `ApplicationDbContext`:
  - `DbSet` untuk semua entity
  - konversi snake_case
  - unique index
  - `DeleteBehavior`
  - audit di `SaveChangesAsync`
- [x] Seed material dan Super Admin.
- [x] `dotnet ef migrations add InitialSchemaTahap2` lalu `dotnet ef database update`.
- [x] Verifikasi lewat `docker exec -it db-proyekakhir psql -U appuser -d proyekakhir -c "\dt"`. Hasilnya harus 18 tabel + `__EFMigrationsHistory`.

**Selesai jika:** nama tabel dan kolom di psql sama dengan bagian 5.

### Fase 2 – Autentikasi dan pengguna

- [x] Cookie authentication dan `UseAuthentication()` sebelum `UseAuthorization()` di `Program.cs`.
- [x] `AkunController`: Login, Logout, AksesDitolak. Akun nonaktif tidak bisa login.
- [x] `_Layout` dengan menu per role dan nama pengguna. Halaman awal setelah login adalah Dashboard (sementara boleh kosong).
- [x] `PenggunaController` (super_admin).
- [x] Global filter: semua halaman wajib login kecuali Login.

**Selesai jika:** perilaku T001–T013 tercapai. *(Catatan 2026-10-21: T001–T007 dan mekanisme T011/T012 terbukti di Fase 2. T008–T013 menguji halaman Approval, Produksi Raw, Jual Material, dan Laporan, sehingga diuji lengkap saat halamannya dibuat di Fase 4–8.)*

### Fase 3 – Data master dan target

- [x] CRUD Material, Customer, Supplier, Transporter dengan aktif/nonaktif.
- [x] CRUD Target produksi dengan validasi BR-27.

### Fase 4 – Inti stok

- [x] `StokService`:
  - `TulisMutasi`
  - `HapusMutasi(sumberTipe, sumberId)`
  - `HitungSaldo(materialId?)`
  - `RiwayatMutasi(...)`
- [x] `MutasiBuilder` dan validator murni (bagian 7).
- [x] Modul Produksi Raw (BR-01 s.d. BR-04), Produksi Tanah (BR-05), Terima Raw (BR-06, BR-07), Pembentukan Base (BR-08 s.d. BR-10). Semua menulis mutasi (BR-30, BR-31).
- [x] Halaman Stok: saldo, mutasi, dan saldo awal (BR-32).

**Selesai jika:** perilaku T014–T020, T028–T032, T064–T073, T078–T081 tercapai. Saldo di halaman Stok sesuai perhitungan manual dari beberapa transaksi contoh.

### Fase 5 – Timbangan dan material keluar

- [x] Modul Timbangan (BR-11 s.d. BR-15) dengan tab jenis keluar.

**Selesai jika:** perilaku T021–T027 dan T074–T077, T082 tercapai. Tiket berstatus jual muncul di daftar tiket tersedia Kasir.

### Fase 6 – Jual Material, approval, piutang

- [x] Modul Jual Material (BR-16 s.d. BR-19) dan nomor transaksi otomatis.
- [x] Approval penjualan (BR-20, BR-21) dalam satu database transaction.
- [x] Piutang (BR-22).

**Selesai jika:** perilaku T042–T045, T049–T057, T083 tercapai, serta versi tempo dari T046–T048 dan T053–T054.

### Fase 7 – Kas dan aju kas

- [x] Aju kas, approval, refund (BR-23 s.d. BR-25).
- [x] Laporan kas dan saldo berjalan (BR-26).

**Selesai jika:** perilaku T058–T063 tercapai.

### Fase 8 – Dashboard dan laporan

- [x] Dashboard (BR-28, BR-29, bagian 6), dengan saldo yang sama dengan halaman Stok (BR-33, T084).
- [x] Laporan read-only dan ekspor CSV sesuai role (T013).

### Fase 9 – Whitebox testing

- [x] Project `ProyekAkhir.Tests` (xUnit) dan test WB-01 s.d. WB-09.
- [x] `dotnet test` lulus.
- [x] Simpan output test ke `docs/hasil-whitebox.txt` sebagai bukti untuk Bab 4. Baim yang menyalin ke laporan.

### Fase 10 – Perapihan

- [ ] Uji manual alur lengkap per role. Panduan: `docs/PANDUAN_UJI_MANUAL.md` (dijalankan Baim).
- [x] Rapikan tampilan (sisi kode: menu aktif, halaman template dihapus, halaman Error & 404/400 berbahasa Indonesia).
- [x] Buat data contoh untuk demo sidang (seed terpisah, bisa dihapus). `dotnet run -- demo isi` / `dotnet run -- demo hapus` (`Data/DemoData.cs`).

### Fase 11 – Penyesuaian draf 23 (2026-10-27)

> Catatan 2026-10-29: bagian Batu Kotor `non_stok` (BR-34, T085, grafik dan rincian Batu Kotor) **dibatalkan** oleh Tugas 12.8 — Batu Kotor = Raw. Centang di bawah adalah riwayat.

- [x] Data master hanya Super Admin: `[Authorize]` empat controller master, menu Data Master di `_Layout`.
- [x] Enum `KelompokMaterial.NonStok` dan `KategoriMaterial.BatuKotor` (tanpa ubah kolom; cek migration kosong/tidak perlu), seed material BTK, kunci BTK di `MaterialController`.
- [x] Timbangan Batu Kotor tanpa mutasi (BR-15, BR-34), termasuk ubah material stok ↔ non_stok.
- [x] Larang `non_stok` di Terima Raw, Pembentukan Base, saldo awal; sembunyikan dari halaman Stok, grafik saldo, dan laporan Mutasi (BR-32).
- [x] Dashboard: penjualan approved dipisah material stok dan Batu Kotor; laporan Jual Material filter kelompok.
- [x] Unit test BR-34/T085 dan regresi WB-01 s.d. WB-09; perbarui `docs/hasil-whitebox.txt` bila jumlah test berubah.
- [x] Perbarui `docs/PANDUAN_UJI_MANUAL.md` (langkah admin tidak lagi bisa membuka Data Master; langkah Batu Kotor) dan data demo bila perlu.
- [x] Dashboard: kartu saldo per material (otomatis untuk material baru) menggantikan tabel saldo.
- [x] Dashboard: grafik Batu Kotor harian per jenis keluar.

**Selesai jika:** perilaku T085 tercapai, admin_operasional → AksesDitolak di halaman master, saldo dashboard tetap sama dengan halaman Stok (T084), semua unit test lulus.

### Fase 12 – Perbaikan hasil uji manual Baim (2026-10-27)

- [x] Titik ribuan pada isian rupiah (harga per ton, nominal kas, aju kas, pengembalian).
- [x] Petunjuk dan status total yang jelas di Terima Raw ("Belum dibagi / Kelebihan / Sudah sesuai") dan Pembentukan Base.
- [x] Kolom cari di Laporan (ekspor ikut tersaring), Stok, dan Approval.
- [x] Ekspor laporan ke Excel .xlsx (ClosedXML) menggantikan CSV.
- [x] Nomor tiket Timbangan otomatis 4 digit dari sequence, tidak bisa diubah (BR-13 diubah, migration `TambahUrutanNomorTiket`).
- [x] Gross, tara, netto di Produksi Raw dan Produksi Tanah (BR-01/BR-05 diubah, migration `TambahGrossTaraProduksi`).
- [x] Gross, tara, netto per baris detail Terima Raw dan Pembentukan Base; jumlah Raw / produk akhir otomatis dari total netto (BR-06/BR-09 diubah, migration `TambahGrossTaraDetail`).
- [x] Batu Kotor = Raw: material BTK/`non_stok` dihapus, tiket Batu Kotor memakai RAW dan mengurangi stok; BR-34/T085 dihapus; grafik dan rincian Batu Kotor di dashboard serta filter kelompok laporan dihapus (migration `HapusMaterialBatuKotor`).

**Selesai jika:** semua unit test lulus, WB-01 s.d. WB-09 tetap lulus, data lama dan data demo tidak berubah nettonya.

### Fase 13 – Iterasi 5 (draf 31, 2026-11-02)

Masukan pimpinan PT ITB pada pertemuan 2 November 2026 (Tabel 3.15). Keputusan Baim 2026-11-02: kunci setelah **5** kali gagal selama **15 menit**; CAPTCHA **buatan sendiri** di server; logo dari Baim. Rincian tugas di `tasks/todo.md`. Progres dan keputusan untuk laporan dicatat di `docs/PESAN_PROGRES_ITERASI_5.md` (diperbarui setiap tugas selesai, untuk Claude yang menulis laporan).

- [x] Tombol tampilkan/sembunyikan password (ikon mata) di halaman Login.
- [x] Nama dan logo PT Inti Teknosarana Bangun menggantikan "SI Batu Andesit".
- [x] Migration: kolom `failed_login_count`, `lockout_end` di `users` dan tabel `activity_logs`.
- [x] Penguncian akun sementara (BR-35, BR-36).
- [x] CAPTCHA di form login (BR-37).
- [x] Activity log otomatis untuk tambah/ubah/hapus, serta approve/tolak yang memakai update bersyarat (BR-38).
- [x] Halaman Activity Log Super Admin dengan filter, tanpa ubah/hapus (BR-39).
- [x] Unit test, panduan uji manual, dokumen whitebox, log progres.

**Selesai jika:** semua unit test lulus (WB-01 s.d. WB-09 tetap), migration diuji di salinan database, akun terkunci setelah 5 kali gagal dan terbuka setelah 15 menit, aktivitas tiap role tercatat dan hanya terlihat oleh Super Admin.

### Fase 14 – Security Testing (pengujian keempat, 2026-11-16)

Atas arahan dosen, laporan menambah **Security Testing** sebagai pengujian keempat (Blackbox, Whitebox, UAT, Security). Pesan lengkap dari Claude penulis laporan: `docs/PESAN_SECURITY_TESTING.md`. ZAP baseline pertama (16 November 2026, `docs/security/zap-baseline-sebelum.*`): **0 FAIL, 9 WARN, 59 PASS**, dua peringatan Medium (CSP, anti-clickjacking). Rincian tugas di `tasks/todo.md`. Progres dan keputusan untuk laporan dicatat di `docs/PESAN_PROGRES_SECURITY.md`.

- [x] Skrip inline (`JualMaterial/Form`, `Dashboard/Index`, `ProduksiRaw/Form`, `Timbangan/Form`, dan `importmap` kosong di `_Layout`) dipindah ke `wwwroot/js/`; data grafik dashboard lewat blok `<script type="application/json">`.
- [x] Atribut `style="..."` di view diganti class CSS; lebar progress bar dashboard diatur skrip dari atribut `data-*`.
- [x] Satu middleware header keamanan untuk semua respons: CSP tanpa `'unsafe-inline'`, `X-Frame-Options`, `X-Content-Type-Options`, `Permissions-Policy`, COOP, CORP, COEP, `Referrer-Policy`.
- [x] Nilai password tidak pernah dikembalikan ke atribut `value` saat login gagal.
- [x] Semua halaman diperiksa tanpa pelanggaran CSP (baris dinamis, netto, titik ribuan, grafik, tombol mata, CAPTCHA).
- [x] Integration test ST-01 s.d. ST-12 di database uji terpisah (database utama tidak disentuh).
- [x] ZAP baseline ulang ("sesudah") dan perbandingan sebelum/sesudah (ST-13).
- [x] `docs/PESAN_PROGRES_SECURITY.md`, panduan uji manual bagian H, dokumen whitebox, log progres.

**Selesai jika:** `dotnet build` 0 warning, semua test lulus (WB-01 s.d. WB-09 tetap), tidak ada `'unsafe-inline'` di CSP, tidak ada error CSP di console browser, ZAP sesudah tanpa peringatan Medium, dan hasil ST-xx tercatat apa adanya.

### Fase 15 – Bahan Bab 4 Laporan (draf 35, 2026-11-17)

Permintaan Baim 2026-11-17: bahan untuk bagian Bab 4 draf 35 yang masih placeholder, dikerjakan berurutan sesuai Bab 4: 4.1 Hasil Implementasi (gambar), 4.2 Hasil Black Box, flow graph dan V(G) untuk 4.3 Whitebox (dan subbab 3.4.2 / Lampiran C), 4.5 Hasil UAT. Rincian di `tasks/todo.md`. Bahan diserahkan ke Claude penulis laporan lewat `docs/PESAN_BAHAN_BAB4.md`. **Tidak mengubah kode aplikasi.** Hasil uji dan jawaban responden tidak dikarang (bagian 0 aturan 5).

- [x] Flow graph, V(G), dan jalur independen 4 unit whitebox (Tabel 3.29) dari kode asli.
- [x] Tangkapan layar setiap modul per role dari salinan database berisi data demo.
- [x] Formulir dan bukti Black Box T001–T085 (cara pelaksanaan sesuai keputusan Baim).
- [x] Kuesioner UAT-01 s.d. UAT-19 (Tabel 3.31, skala Tabel 3.32) dan lembar rekap dengan rumus persentase Bab 2 (`docs/uat/`, 2026-12-03; data responden belum ada).
- [ ] `docs/PESAN_BAHAN_BAB4.md`, log progres.

**Selesai jika:** setiap bahan merujuk sumber asli (kode, tangkapan layar asli, hasil uji yang dijalankan), V(G) dihitung dari flow graph, dan semua yang belum dijalankan ditandai jelas.

---

## 9. Hal yang harus ditanyakan dulu ke Baim (jangan diputuskan sendiri)

- Perubahan skema atau penambahan tabel.
- Format ekspor selain Excel .xlsx (CSV sudah diganti .xlsx atas keputusan Baim 2026-10-27).
- Aturan bisnis yang tidak tercakup di bagian 4.
- Apa pun yang menyentuh data di database Docker selain melalui migration.

---

## 10. Log progres (diisi agent setelah setiap fase)

| Tanggal | Fase | Ringkasan | Catatan / masalah |
|---|---|---|---|
| 2026-10-21 | 0 – Persiapan | Docker OK, EF Design + dotnet-ef 10.0.4, connection string ke user-secrets, git init, `Helpers/Format.cs` + `Helpers/Roles.cs` | `appsettings.json` hanya placeholder; koneksi dari aplikasi dibuktikan di Fase 1 |
| 2026-10-21 | 1 – Model, DbContext, migration | 11 enum + converter snake_case, 18 entity, ApplicationDbContext (UQ, Restrict/Cascade, default Lampiran B), audit otomatis, seeder material + Super Admin, migration `InitialSchemaTahap2` diterapkan | Material di-seed saat startup, bukan `HasData` (sequence identity). Default kolom memakai `ValueGeneratedNever` agar `IsActive = false` tersimpan (diuji dengan rollback) |
| 2026-10-21 | 2 – Autentikasi dan pengguna | Cookie auth + filter login global, Login/Logout/AksesDitolak, `_Layout` per role + Dashboard sementara, Kelola Pengguna (tambah, ubah, nonaktif/aktifkan) | Sesi divalidasi tiap request: akun nonaktif atau role berubah langsung keluar. Super Admin tidak bisa menonaktifkan/mengubah role dirinya. Akun uji admin.uji dan kasir.uji dibuat atas izin Baim |
| 2026-10-21 | 3 – Data master dan target | CRUD Material, Customer, Supplier, Transporter (nonaktif/aktifkan, tanpa hapus), CRUD Target + BR-27 (`TargetService`, hapus via halaman konfirmasi) | Keputusan Baim: master tanpa hapus (Lampiran A skenario 4 perlu direvisi), Raw/Tanah dikunci. Bug culture en-ID ("5000.50" → 500050) diperbaiki dengan RequestLocalization InvariantCulture. Data uji master dibiarkan aktif: SP12, CV Uji Bangun, PT Uji Batu Supplier, CV Uji Angkut |
| 2026-10-25 | 4 – Inti stok | `StokService` (mutasi, saldo, riwayat), validator murni + `MutasiBuilder`, halaman Stok (saldo Main/Sub, riwayat mutasi, saldo awal), Produksi Raw, Produksi Tanah, Terima Raw dan Pembentukan Base dengan baris dinamis; semua menulis mutasi dalam satu DB transaction | Checkpoint: 6 transaksi contoh (saldo awal, 2 Produksi Raw, Produksi Tanah, Terima Raw, Pembentukan Base) → saldo halaman Stok cocok dengan hitungan manual (RAW 1.050,50; TNH 250,25; BAY 150; ABU 200; SPL 100; BSA 250). Keputusan Baim: maks. satu saldo awal per material. Password 3 akun lokal di-reset atas izin Baim (2026-10-25). JS baris dinamis belum diuji otomatis |
| 2026-10-25 | 5 – Timbangan dan material keluar | `TiketValidator` (normalisasi + `BolehDipakai`, BR-11/BR-12, netto) + `TimbanganService` (tiket ganda di service dan unique index, master aktif, kunci BR-14, mutasi keluar netto BR-15), halaman Timbangan dengan tab Semua/Jual/Keluar/UTM, filter tanggal, netto via JS, Detail, hapus via konfirmasi | 56 unit test lulus (WB-04, WB-05). Tambahan 4.8: nopol wajib di Produksi Raw (migration `TambahNopolProduksiRaw`, keputusan Baim). BR-14 baru teruji penuh setelah Jual Material (Fase 6); "tiket jual di daftar tiket tersedia Kasir" dibuktikan di 6.2 |
| 2026-10-25 | 6 – Jual Material, approval, piutang | Nomor transaksi `JM/AK-yyyyMMdd-NNNN` (kelas murni + service), Tiket Tersedia + proses Jual Material (data fisik read-only, total di server, jatuh tempo hanya tempo), ubah/hapus/ajukan ulang (BR-19), Approval Super Admin (lap_kas debit atau piutang dalam satu transaction, tolak wajib catatan), Piutang (tab status, sorot ≤ 7 hari & lewat, Tandai Lunas tanpa kas) | 83 unit test lulus. Keputusan & pengaman: keputusan approval dan pelunasan memakai update bersyarat (tidak bisa ganda, T057); nomor bentrok diulang otomatis; nomor yang dihapus tidak dipakai ulang; tanggal lunas tidak boleh melewati hari ini (tambahan, bukan dari spesifikasi). BR-14 terbukti dengan jual_material nyata. Data uji: 6 JM, 2 lap_kas, 3 piutang (1 lunas) |
| 2026-10-25 | 7 – Kas dan aju kas | Aju Kas Kasir (nomor AK, ubah/hapus hanya pending), approval aju kas di halaman Approval (navigasi Penjualan / Aju Kas + jumlah menunggu, lap_kas kredit dalam satu transaction), pengembalian dana tanpa lap_kas, Laporan Kas (`KasController`: filter periode, saldo awal, saldo berjalan, ringkasan debit/kredit, baris otomatis read-only + tautan sumber, CRUD baris manual) | 106 unit test lulus. Aju kas rejected tidak bisa diajukan ulang (BR-23 hanya pending). Tambahan (bukan spesifikasi): tanggal refund tidak melewati hari ini, refund boleh dikoreksi. Data uji kas: 2 debit penjualan + 1 kredit aju kas, saldo Rp 1.987.500 |
| 2026-10-26 | 8 – Dashboard dan laporan | Dashboard semua role: kartu bagian 6 (capaian target aktif BR-28, Raw tambang/supplier, Tanah, produktivitas BR-29, keluar per jenis, penjualan approved, kas masuk, piutang, menunggu approval) + saldo stok dari `StokService` (BR-33, T084) + 4 grafik Chart.js 4.4.9 lokal; Laporan read-only `TabelLaporan` (satu model untuk tabel & CSV): 6 operasional (SA + admin) dan 4 penjualan & keuangan (SA + kasir), filter periode/jenis/material/status, ekspor CSV UTF-8 BOM | 119 unit test lulus. Keputusan: penjualan masuk periode menurut tanggal tiket; piutang di laporan menurut jatuh tempo; capaian target memakai rentang target yang mencakup hari ini. CSV pemisah koma — ganti `CsvLaporan.Pemisah` ke ";" bila Excel Baim berbahasa Indonesia. Grafik & CSV belum dicek visual di browser/Excel |
| 2026-10-27 | Spesifikasi | Diselaraskan dengan draf 23: data master hanya Super Admin, Batu Kotor (`non_stok`, BR-34, T085), pemetaan kasus uji baru di bagian 7, Fase 11 ditambahkan | Diperbarui oleh Claude atas permintaan Baim; kode belum diubah. Laporan masih perlu: kolom `nopol` di Lampiran B `produksi_raw`, skenario 4 Kelola Data Master menjadi nonaktifkan |
| 2026-10-27 | 11 – Penyesuaian draf 23 | Data master hanya Super Admin; material BTK Batu Kotor (`non_stok`/`batu_kotor`, seed, dikunci, tanpa migration); Timbangan BTK tanpa mutasi (`MutasiBuilder.UntukTimbangan`, BR-34, T085) termasuk ganti material stok ↔ BTK; BTK dilarang di Terima Raw/Base/saldo awal dan disembunyikan dari Stok, saldo dashboard, Riwayat & laporan Mutasi; kartu penjualan dipisah material stok / Batu Kotor; laporan Jual Material filter + kolom Kelompok; kartu saldo per material (otomatis untuk material baru); grafik Batu Kotor keluar per hari; data demo + 21 tiket BTK & customer "Umum" | 126 unit test lulus (WB-01 s.d. WB-09 tetap). Keputusan baru (dilaporkan ke Baim): label kelompok "Non-stok"; BTK juga disembunyikan dari pilihan Riwayat Mutasi; pesan saldo awal BTK; kartu penjualan = total + rincian; kolom "Kelompok" di laporan Jual Material; grafik penjualan harian tetap total; harga demo BTK Rp 60.000/ton. Uji HTTP memakai salinan di port 5299 dan uji data demo di salinan database agar data Baim tidak tersentuh. Sisa uji: material UJK nonaktif, tiket UJI-BTK-J + JM-20261027-0001 |
| 2026-10-28 | 12 – Perbaikan hasil uji manual | Titik ribuan isian rupiah (`data-rupiah`); status Terima Raw/Base yang jelas; kolom cari Laporan/Stok/Approval (`Helpers/Cari.cs`, `SaringLaporan`); ekspor Excel .xlsx (`ExcelLaporan`, ClosedXML 0.105.1) menggantikan CSV; nomor tiket otomatis `0001…` dari sequence `nomor_tiket_seq` (migration `TambahUrutanNomorTiket`); gross/tara/netto di Produksi Raw & Tanah (migration `TambahGrossTaraProduksi`, data lama gross = tonase, tara = 0; aturan bersama `GrossTara`) | 147 unit test lulus (WB-01 s.d. WB-09 tetap). Keputusan Baim 27/10: Excel, nomor tiket otomatis tidak bisa diubah, gross/tara di Raw dan Tanah. Keputusan baru (dilaporkan): angka tidak ikut dicari; total kolom bukan-jumlah dikosongkan saat mencari; nomor tiket mulai 0001 dan melewati nomor lama, tidak dipakai ulang; T025/T074–T075 tidak bisa diuji lewat form; demo gross/tara = rit 25 t × tara 9,5 t. Migration diuji di salinan database; data demo & saldo identik sebelum/sesudah |
| 2026-10-29 | 12 – Perbaikan hasil uji manual (12.7) | Gross/tara/netto per baris detail Terima Raw dan Pembentukan Base (migration `TambahGrossTaraDetail`, data lama gross = tonase, tara = 0); jumlah Raw diproses / produk akhir dihitung dari total netto, tidak diketik; daftar detail & laporan Terima Raw/Base menampilkan Gross/Tara/Netto | 148 unit test lulus (WB-01 s.d. WB-09 tetap). Keputusan Baim 29/10: gross/tara di setiap baris detail. Keputusan baru (dilaporkan): angka utama otomatis sehingga pesan BR-07/BR-10 tidak muncul lewat form (T028–T030, T071 tetap diuji whitebox); data demo detail tara = ⌈netto ÷ 25⌉ × 9,5 t |
| 2026-10-29 | 12 – Perbaikan hasil uji manual (12.8) | Batu Kotor = Raw (keputusan Baim): enum `non_stok`/`batu_kotor` dihapus, seed BTK dihapus, RAW bernama "Raw (Batu Kotor)"; `MutasiBuilder.UntukTimbangan` tanpa pengecualian; Stok, saldo awal, laporan Mutasi tanpa penyaring non-stok; dashboard tanpa grafik/rincian Batu Kotor; laporan Jual Material tanpa filter & kolom Kelompok; demo: 21 tiket Raw (Batu Kotor) mengurangi stok RAW; migration `HapusMaterialBatuKotor` (hapus BTK, batal bila masih ada tiket BTK; ganti nama RAW) | 145 unit test lulus (WB-01 s.d. WB-09 tetap; −T085, −saldo non-stok, −grafik Batu Kotor). **Bertentangan dengan laporan draf 23 — laporan direvisi Baim** (BR-34, T085, Lampiran B, proses To-Be, dashboard). Keputusan baru (dilaporkan): migration menolak berjalan bila masih ada tiket BTK |
| 2026-11-02 | Spesifikasi | Diselaraskan dengan draf 31 (Iterasi 5): hak akses activity log, BR-35 s.d. BR-39, kolom lockout `users`, tabel `activity_logs`, Fase 13 | Diperbarui atas permintaan Baim; kode belum diubah. Kasus uji Black Box Iterasi 5 belum bernomor T di laporan, panduan memakai label sementara |
| 2026-11-02 | 13 – Iterasi 5 (draf 31) | Tombol tampilkan/sembunyikan password; logo PT ITB (Login: logo lengkap, navbar: ikon saja); penguncian akun 5×/15 menit (`KunciLogin`, update bersyarat); CAPTCHA 5 angka buatan sendiri (`Captcha`, session, sekali pakai); migration `TambahLockoutDanActivityLog` (`users.failed_login_count`, `users.lockout_end`, tabel `activity_logs`, 19 tabel); activity log otomatis di `SaveChanges` satu transaksi (`ActivityLogBuilder`) + approve/tolak/tandai lunas lewat `CatatAktivitas`; halaman Activity Log Super Admin (filter, 50 per halaman, rincian sebelum/sesudah, hanya GET); panduan uji bagian G (IT5-01 s.d. IT5-23) | 195 unit test lulus (WB-01 s.d. WB-09 tetap). Semua diuji lewat HTTP di salinan `proyekakhir_uji` (dihapus di Checkpoint 13). Keputusan Baim 2/11: 5×/15 menit, CAPTCHA buatan sendiri, pesan kunci hanya bila password benar, nama kolom lockout, navbar hanya ikon logo. Keputusan baru (dilaporkan di `docs/PESAN_PROGRES_ITERASI_5.md` bagian 6–7): saldo awal stok ikut dicatat, tolak/tandai lunas kini satu transaksi, CAPTCHA salah tidak dihitung gagal. Database utama sudah dimigrasi Baim (7 migration, dicek 2/11) |
| 2026-10-26 | 9 – Whitebox testing | WB-01 s.d. WB-09 lulus (9/9), seluruh unit test 119/119; bukti `docs/hasil-whitebox.txt`; dokumen siap laporan `docs/PENGUJIAN_WHITEBOX.md` | Project test dibuat sejak 4.1 dan bertambah tiap fase. Project test berada di luar folder aplikasi dan punya repo private sendiri: github.com/ibrahim23si/ProyekAkhir.Tests (2026-10-26). Uraian jalur perlu dicocokkan Baim dengan Tabel 3.27 di laporan |
| 2026-11-16 | Spesifikasi | Fase 14 – Security Testing ditambahkan (bagian 7 dan 8, `tasks/plan.md`, `tasks/todo.md`) dari `docs/PESAN_SECURITY_TESTING.md` | Kode belum diubah, menunggu konfirmasi Baim atas rencana dan pertanyaan terbuka 8–11 di `tasks/plan.md` |
| 2026-11-16 | 14 – Security Testing (14.1–14.6, 14.8) | Skrip inline 4 view → `wwwroot/js/` (data grafik lewat `<script type="application/json">`), 12 atribut `style` → class CSS, `importmap` kosong dihapus; middleware `Helpers/HeaderKeamanan.cs` (CSP tanpa `'unsafe-inline'`, X-Frame-Options, nosniff, Permissions-Policy, COOP/CORP/COEP, Referrer-Policy); `PembuatKodeCaptcha` (service DI); integration test `WebApplicationFactory` + database sementara `proyekakhir_uji_keamanan`: ST-01 s.d. ST-12 lulus; panduan bagian H; `docs/PESAN_PROGRES_SECURITY.md` | 264 test lulus (WB-01 s.d. WB-09 tetap; +20 unit header, +49 integrasi). Playwright/Chromium di salinan: 105 halaman, 0 pelanggaran CSP, uji kontrol membuktikan CSP memblokir skrip sisipan. ZAP pratinjau (salinan 5298): 0 FAIL, 4 WARN (Info), 64 PASS. **Scan resmi port 5215 (14.7) belum dijalankan.** Keputusan Baim 16/11: database uji boleh, CAPTCHA tetap di test, agent menjalankan ZAP, Playwright di scratchpad. Ditemukan: `superadmin@gmail.com` nonaktif di database utama (tidak diubah) |
| 2026-11-17 | 14 – Security Testing (14.7, Checkpoint 14) | ZAP baseline resmi "sesudah" di port 5215 (dijalankan Copilot atas arahan Claude lokal, perintah dan konfigurasi sama): 33 URL, 0 FAIL, 4 WARN, 64 PASS (sebelum 0/9/59); Medium 2 → 0, Low 5 → 0, Informational tetap 6. Perbandingan di `docs/PESAN_PROGRES_SECURITY.md` bagian 4; ST-13 lulus | Fase 14 selesai. 264 test lulus. Salinan `proyekakhir_uji` (pemeriksaan browser) dihapus. Database utama tidak diubah selama Fase 14 |
| 2026-11-17 | Spesifikasi | Fase 15 – Bahan Bab 4 Laporan ditambahkan (bagian 8, `tasks/plan.md`, `tasks/todo.md`) atas permintaan Baim | Belum dikerjakan, menunggu konfirmasi Baim atas rencana dan pertanyaan 12–14 di `tasks/plan.md` |
| 2026-11-17 | 15 – Bahan Bab 4 (15.1–15.3, 15.6) | 15.1 flow graph + V(G) 4 unit (13 jalur, +1 test J7, 265 test); 15.2 45 tangkapan layar dari salinan data demo; 15.3 Black Box T001–T085 otomatis (keputusan Baim: agent menjalankan dan menentukan status, Baim mengecek): pengujian 1 83/2, pengujian 2 84/1; 15.6 **perubahan aplikasi** atas temuan Black Box: pesan validasi browser dan model binding dalam Bahasa Indonesia (`wwwroot/js/validasi-id.js`, `Program.cs`), `min="0"` dihapus dari isian baris Terima Raw/Pembentukan Base agar pesan server per baris tampil (T032) | T025 tetap gagal terhadap Expected draf 35; keputusan Baim: Expected di laporan diubah. Database utama tidak disentuh; salinan dihapus. Ditemukan: data uji Baim di database utama (saldo RAW/TNH ±10 juta ton), `superadmin@gmail.com` nonaktif; naskah: sel T033 ganda, daftar tabel tidak sesuai isi |
| 2026-12-03 | 15 – Bahan Bab 4 (15.4) | Kuesioner UAT cetak `docs/uat/Kuesioner_UAT.docx` (3 lembar per role: SA 11, AO 13, Kasir 13 pernyataan dari Tabel 3.31 draf 39) dan rekap `docs/uat/Rekap_UAT.xlsx` (4 responden, skor ideal 250, persentase per pernyataan/aspek/responden/keseluruhan, rumus Bab 2) | Rumus diverifikasi di salinan uji yang dihitung Excel; tidak ada jawaban contoh. Bab 2 tanpa tabel kategori penerimaan. Menunggu kuesioner terisi dari responden |
