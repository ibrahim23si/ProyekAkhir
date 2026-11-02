# Pesan untuk Claude: progres Iterasi 5 dan penyesuaian Laporan Akhir PA draf 31

Halo Claude. Saya Baim. Pesan ini disusun oleh Claude yang mengerjakan kode aplikasi (Sistem Informasi Operasional Produksi dan Penjualan Batu Andesit, PT. Inti Teknosarana Bangun, RAD Tahap 2). Isinya **keputusan Iterasi 5 yang sudah saya setujui** dan **progres pembuatannya di aplikasi**. File ini diperbarui setiap kali satu tugas selesai. Pakai versi terbaru setiap kali menyesuaikan laporan.

Aturan kerja:
- Jangan mengarang nomor subbab, tabel, gambar, atau kasus uji. Cari di naskah bagian yang membahas hal tersebut. Kalau tidak ketemu, atau kalau perubahan bertentangan dengan bagian lain, tanyakan ke saya.
- Kasus uji Black Box Iterasi 5 **belum bernomor T**. Di aplikasi dan panduan uji dipakai label sementara **IT5-xx**. Nomor T tetap saya yang menentukan.
- Pertahankan gaya bahasa dan format laporan yang sudah ada.
- Setelah selesai, beri saya daftar bagian yang diubah (subbab/tabel/lampiran dan ringkasan perubahannya).

---

## 1. Keputusan yang sudah disetujui Baim (2 November 2026)

Ini mengisi placeholder di draf 31 dan melengkapi Tabel 3.15 Test dan Masukan Pengguna Iterasi 5.

| No | Hal | Keputusan |
|---|---|---|
| 1 | `[jumlah]` percobaan gagal | **5 kali** gagal berturut-turut |
| 2 | `[durasi penguncian]` | **15 menit** |
| 3 | Jenis CAPTCHA | **Dibuat sendiri di server** (gambar kode angka acak). Tidak memakai Google reCAPTCHA, sehingga tidak butuh internet atau akun Google |
| 4 | Pesan saat akun terkunci | Pesan "akun dikunci sementara sampai pukul HH:mm" **hanya muncul jika password yang diketik benar**. Jika password salah, tetap muncul pesan umum "Email atau password tidak sesuai." Dengan begitu, orang yang menebak password tidak tahu email mana yang terdaftar |
| 5 | CAPTCHA salah | Ditolak dengan pesan di bawah isian CAPTCHA, **tidak dihitung** sebagai login gagal. Kode CAPTCHA hanya berlaku sekali |
| 6 | Nama kolom baru di `users` | `failed_login_count` (jumlah percobaan login gagal) dan `lockout_end` (batas waktu penguncian) |
| 7 | Yang tidak dicatat di activity log | `password_hash`, `failed_login_count`, `lockout_end` (perubahan password hanya ditandai "(diubah)"); tabel `mutasi_stok` (dibuat sistem dari transaksi sumber yang sudah tercatat); perubahan tanpa pengguna login (seed, data demo, proses login) |
| 8 | Isi nilai sebelum/sesudah | Tambah = semua kolom (sesudah); ubah = **hanya kolom yang berubah**; hapus = semua kolom (sebelum). Baris detail (mis. detail Terima Raw) dicatat per baris |
| 9 | Logo | Logo PT ITB dari Baim menggantikan tulisan "SI Batu Andesit" |

## 2. Aturan bisnis baru (nomor lanjutan setelah BR-33; BR-34 sudah dihapus)

- **BR-35 Penguncian akun:** dihitung per akun. Setiap login gagal karena password salah menambah hitungan. Pada kegagalan ke-5 berturut-turut, akun dikunci 15 menit. Login berhasil mereset hitungan ke 0. Selama terkunci, percobaan tidak menambah hitungan dan tidak memperpanjang kunci.
- **BR-36 Pesan login umum:** email tidak terdaftar dan password salah tetap "Email atau password tidak sesuai." (T002). Pesan kunci hanya untuk password benar (keputusan no. 4).
- **BR-37 CAPTCHA:** form login memuat CAPTCHA buatan sendiri, diperiksa sebelum password, sekali pakai, salah tidak dihitung gagal login.
- **BR-38 Activity log otomatis:** aktivitas tambah, ubah, hapus, approve, dan tolak oleh pengguna yang login dicatat dalam transaksi database yang sama dengan perubahan datanya (jika simpan data gagal, log ikut batal).
- **BR-39 Activity log hanya dibaca:** hanya Super Admin yang bisa melihat, dengan filter tanggal, pengguna, modul, dan aksi. Tidak ada ubah atau hapus untuk role mana pun.

## 3. Kamus data (Lampiran B) dan ERD (Gambar 3.22)

**Tabel `users`, tambah dua kolom:**

| Kolom | Tipe | Keterangan |
|---|---|---|
| `failed_login_count` | INT, default 0 | Jumlah percobaan login gagal berturut-turut |
| `lockout_end` | TIMESTAMPTZ, boleh null | Batas waktu penguncian; null = tidak terkunci |

**Tabel baru `activity_logs`** (relasi **users 1 — N activity_logs**):

| Kolom | Tipe | Keterangan |
|---|---|---|
| `id` | BIGINT, PK | |
| `user_id` | BIGINT, FK → users | Pengguna yang melakukan aktivitas |
| `role` | VARCHAR(20) | Role saat aktivitas dilakukan (teks, tetap benar walau role diubah kemudian) |
| `aksi` | VARCHAR(20) | `tambah` \| `ubah` \| `hapus` \| `approve` \| `tolak` |
| `modul` | VARCHAR(50) | Nama tabel yang diubah, mis. `produksi_raw` |
| `data_id` | BIGINT | Id baris yang diubah |
| `nilai_sebelum` | JSONB, boleh null | Null untuk tambah |
| `nilai_sesudah` | JSONB, boleh null | Null untuk hapus |
| `created_at` | TIMESTAMPTZ | Waktu aktivitas |

Jumlah tabel database bertambah dari 18 menjadi **19**.

## 4. Use case (Gambar 3.21, Lampiran A) dan hak akses (Tabel 3.12)

- Tabel 3.12: Super Admin bertambah **"Melihat activity log"** (admin operasional dan kasir tidak).
- Use case baru **Melihat Activity Log** (aktor Super Admin). Skenario normal: buka menu Activity Log → sistem menampilkan daftar aktivitas terbaru → Super Admin mengisi filter (tanggal, pengguna, modul, aksi) → sistem menampilkan hasil → Super Admin membuka detail → sistem menampilkan nilai sebelum dan sesudah. Tidak ada skenario ubah/hapus.
- Use case **Login** bertambah: tombol tampilkan/sembunyikan password, isian CAPTCHA, skenario alternatif CAPTCHA salah, dan skenario alternatif akun terkunci setelah 5 kali gagal (15 menit).

## 5. Progres di aplikasi (Fase 13)

| Tugas | Isi | Status |
|---|---|---|
| 13.1 | Tombol tampilkan/sembunyikan password | **Selesai** (2 Nov): ikon mata di kanan kolom password; klik → password terlihat dan ikon berganti mata dicoret, klik lagi → tersembunyi |
| 13.2 | Nama dan logo PT ITB | **Selesai** (2 Nov): logo dari WhatsApp; halaman Login menampilkan logo lengkap di atas form; navbar semua halaman berisi ikon ITB + "PT Inti Teknosarana Bangun"; judul tab browser "… - PT Inti Teknosarana Bangun" |
| 13.3 | Migration kolom lockout + tabel `activity_logs` | **Selesai** (2 Nov): migration `TambahLockoutDanActivityLog`; skema persis seperti bagian 3 pesan ini; akun lama otomatis hitungan 0 dan tidak terkunci |
| 13.4 | Penguncian akun (BR-35, BR-36) | **Selesai** (2 Nov): 5 kali salah → terkunci 15 menit; berhasil login → hitungan 0; pesan kunci hanya bila password benar |
| 13.5 | CAPTCHA (BR-37) | **Selesai** (2 Nov): gambar 5 angka acak + tombol "Ganti kode" di bawah isian password; diperiksa sebelum password; sekali pakai |
| 13.6 | Activity log otomatis (BR-38) | **Selesai** (2 Nov): tambah/ubah/hapus semua modul tercatat otomatis beserta role; log dan datanya satu transaksi |
| 13.7 | Activity log approve/tolak dan tandai lunas | Belum |
| 13.8 | Halaman Activity Log Super Admin (BR-39) | Belum |
| 13.9 | Panduan uji manual (IT5-xx) dan dokumen | Belum |

## 6. Keputusan baru dari pengerjaan kode

Bagian ini diisi setiap kali ada keputusan teknis kecil yang muncul saat membuat kode dan perlu tercermin di laporan.

- **13.1:** tombol mata hanya muncul jika JavaScript browser aktif; tanpa JavaScript kolom password tetap biasa (bisa ditulis di skenario Login sebagai langkah opsional: "pengguna dapat menekan ikon mata untuk melihat password yang diketik").
- **13.3:** kolom `role` di `activity_logs` berupa teks bebas VARCHAR(20) (bukan pilihan tetap seperti `users.role`), supaya catatan lama tetap terbaca walaupun daftar role berubah. Di ERD cukup ditulis `role` VARCHAR(20).
- **13.2:** tulisan "SI Batu Andesit" diganti di **semua halaman** (navbar dan judul tab), bukan hanya halaman Login. Jika laporan memuat tangkapan layar antarmuka (mis. rancangan antarmuka/hasil implementasi), header-nya kini nama + logo PT ITB.
- **13.4:** bunyi pesan akun terkunci: *"Akun dikunci sementara karena 5 kali gagal login berturut-turut. Coba lagi setelah pukul HH:mm WIB."* Bisa dipakai di skenario alternatif use case Login (Lampiran A) dan hasil yang diharapkan kasus uji. Percobaan salah yang dikirim bersamaan tetap dihitung tepat (diuji 10 percobaan sekaligus → berhenti di 5). Perubahan hitungan gagal tidak mengubah `updated_at` akun dan tidak dicatat di activity log.
- **13.5:** rincian CAPTCHA untuk use case Login dan kasus uji:
  - Form login kini berisi: Email, Password (dengan ikon mata), **Kode CAPTCHA** (gambar 5 angka + tombol "Ganti kode" + isian).
  - Pesan: *"Kode CAPTCHA wajib diisi."* (kosong), *"Kode CAPTCHA tidak sesuai. Ketik kode yang baru."* (salah), *"Kode CAPTCHA kedaluwarsa. Ketik kode yang baru."* (kode sudah dipakai atau sesi habis, mis. halaman dibiarkan > 20 menit atau server dijalankan ulang).
  - Setiap kali form dikirim (berhasil atau gagal), kode lama tidak berlaku dan gambar baru tampil.
  - CAPTCHA salah **tidak** menambah hitungan login gagal; hanya password salah (dengan CAPTCHA benar) yang dihitung.
  - Jika halaman login dibuka di dua tab, hanya kode di tab terakhir yang berlaku.
  - Keterbatasan (boleh disebut di batasan sistem bila perlu): CAPTCHA sederhana buatan sendiri masih bisa dipecahkan program yang dibuat khusus; perlindungan utama terhadap penebakan password tetap penguncian akun (BR-35).
- **13.6:** rincian isi activity log (bisa dipakai di kamus data Lampiran B dan uraian fitur):
  - Kolom `modul` berisi nama tabel database, mis. `produksi_raw`, `terima_raw_detail`, `users`, `materials`, `lap_kas`. Di halaman Activity Log (13.8) ditampilkan dengan nama yang mudah dibaca.
  - Isi `nilai_sebelum`/`nilai_sesudah` berupa pasangan *nama kolom: nilai*, contoh ubah Produksi Raw: sebelum `{"gross": 30.00, "tonase": 20.00, "produktivitas_per_jam": 10.00}`, sesudah `{"gross": 35, "tonase": 25, "produktivitas_per_jam": 12.5}`.
  - Kolom `id`, `created_at`, `created_by`, `updated_at`, `updated_by` tidak dimasukkan ke nilai sebelum/sesudah (sudah tercermin di `data_id`, pengguna, dan waktu log).
  - Perubahan password tercatat `"password": "(disembunyikan)"` → `"(diubah)"`.
  - Menyimpan tanpa mengubah apa pun tidak membuat log.
  - Transaksi berdetail (Terima Raw, Pembentukan Base) menghasilkan satu log per baris: tambah = header + setiap detail; ubah = ubah header + hapus detail lama + tambah detail baru; hapus = header + setiap detail.
  - Baris yang dibuat otomatis oleh sistem dari aksi pengguna (mis. baris `lap_kas` atau `piutang` saat approval) ikut tercatat atas nama pengguna yang melakukan aksi itu. Pengecualian: `mutasi_stok`.
  - Data demo (`dotnet run -- demo isi`) tidak membuat log, karena tidak ada pengguna login.
