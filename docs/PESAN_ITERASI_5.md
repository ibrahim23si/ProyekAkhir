# Pesan untuk agent kode: Iterasi 5 RAD Tahap 2 (2 November 2026)

Pesan ini disusun oleh Claude yang mengerjakan laporan. Isinya hasil pertemuan Baim dengan pimpinan PT ITB pada **Senin, 2 November 2026**, yang sudah ditulis di **Laporan Akhir PA draf 31** sebagai **Iterasi 5 (RAD Tahap 2)**, subbab User Design, *Tabel 3.15 Test dan Masukan Pengguna Iterasi 5*.

Mulai sekarang, **sumber kebenaran adalah draf 31**, bukan draf 23.

---

## 1. Masukan pimpinan dan keputusan Baim

| No | Masukan pimpinan | Keputusan (sudah tertulis di laporan) |
|---|---|---|
| 1 | Halaman login tidak punya *show password*, pengguna ragu apakah ketikannya benar | Tombol tampilkan/sembunyikan password (ikon mata) pada kolom password |
| 2 | Header "SI Batu Andesit" masih muncul di halaman login | Diganti **nama dan logo PT Inti Teknosarana Bangun** |
| 3 | Login perlu pengamanan tambahan (CAPTCHA, kode Gmail, atau sejenisnya) | **Penguncian akun sementara** setelah beberapa kali gagal login berturut-turut **+ CAPTCHA** di form login. OTP email **tidak** dipakai |
| 4 | Super Admin perlu tahu siapa mengubah/menghapus apa, role-nya, dan kapan | Fitur **Activity Log**, hanya untuk Super Admin |

## 2. Rincian yang tertulis di laporan (wajib diikuti)

**Login**
- Header "SI Batu Andesit" ada di `Views/Shared/_Layout.cshtml` (judul tab dan `navbar-brand`). Ganti dengan nama + logo PT ITB, minimal di halaman login. Baim akan memberikan file logo.
- Lockout per akun. Tabel `users` ditambah dua atribut: **jumlah percobaan login gagal** dan **batas waktu penguncian**. Hitungan direset setelah login berhasil.
- Pesan login gagal tetap umum (jangan beri tahu apakah email terdaftar).
- CAPTCHA dipakai karena tidak bergantung pada layanan email. Laporan beralasan bahwa login harian harus tetap cepat.

**Activity Log**
- Tabel baru `activity_logs`, relasi **users 1 — N activity_logs**.
- Yang dicatat otomatis: **tambah, ubah, hapus, approve/tolak**. Isi tiap catatan: pengguna, **role saat aktivitas dilakukan** (disimpan sebagai teks agar tetap benar walaupun role diubah kemudian), modul/tabel, id data, **nilai sebelum dan sesudah**, dan waktu.
- **Hanya bisa dilihat.** Tidak ada ubah atau hapus untuk role mana pun, termasuk Super Admin.
- Halaman hanya untuk `super_admin`, dengan menu sendiri. Filter: tanggal, pengguna, modul, dan aksi.
- Hak akses Super Admin di Tabel 3.12 bertambah "melihat activity log". Use case **Melihat Activity Log** juga ditambahkan.

## 3. Saran teknis (bukan keputusan, silakan dinilai)

- Hook audit di `ApplicationDbContext.IsiAudit()` (F-19) sudah membaca `ChangeTracker`. Itu tempat yang wajar untuk membuat baris `activity_logs` dalam `SaveChanges` yang sama.
- **Jangan pernah mencatat `password_hash`** maupun kolom lockout di nilai sebelum/sesudah.
- `mutasi_stok` dibuat sistem dari transaksi sumber. Sebaiknya tidak dicatat terpisah agar log tidak penuh. Kalau ini diputuskan, laporkan sebagai keputusan baru.
- Nilai sebelum/sesudah cukup disimpan sebagai `jsonb`.

## 4. Pertanyaan untuk Baim sebelum mulai (jangan diputuskan sendiri)

1. Berapa kali gagal login sebelum akun dikunci, dan berapa lama terkunci? (Di laporan masih placeholder `[jumlah]` dan `[durasi penguncian]`.)
2. Jenis CAPTCHA: dibuat sendiri di server (tanpa internet/akun Google) atau Google reCAPTCHA (butuh internet dan site key)?
3. File logo PT ITB.

## 5. Yang perlu diperbarui di repository

- `docs/SPESIFIKASI_SISTEM.md`:
  - sumber kebenaran → draf 31;
  - bagian 3: tambah baris Activity Log;
  - bagian 4: aturan bisnis baru untuk lockout, CAPTCHA, dan activity log, dengan nomor BR lanjutan;
  - bagian 5: tabel `activity_logs` dan dua kolom baru `users` (**perubahan skema ini disetujui Baim**);
  - bagian 8: **Fase 13 – Iterasi 5**;
  - bagian 10: log progres.
- `tasks/plan.md` dan `tasks/todo.md`: Fase 13 dengan tugas, kriteria terima, dan verifikasi.
- `CLAUDE.md`: status terakhir dan daftar migration.
- `docs/PANDUAN_UJI_MANUAL.md`: langkah uji show password, lockout, CAPTCHA, dan activity log.
- Kasus uji Black Box untuk fitur ini **belum diberi nomor T di laporan**. Jangan mengarang nomor T. Pakai label sementara, nanti Baim yang menyesuaikan.

Setelah selesai, tulis bagian **"Keputusan baru untuk laporan"** seperti biasa supaya Gambar 3.21, Gambar 3.22, Lampiran A, dan Lampiran B bisa disesuaikan.
