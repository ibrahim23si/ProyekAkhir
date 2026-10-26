# Panduan Uji Manual per Role (Fase 10.1)

Panduan ini untuk menguji aplikasi lewat browser sebelum sidang. Setiap langkah punya hasil yang diharapkan. Beri tanda `[x]` jika sesuai, dan catat di kolom **Catatan** jika tidak.

Bagian bertanda 🖥️ **hanya bisa dicek di browser** (JavaScript, grafik, Excel). Bagian ini belum teruji otomatis, jadi utamakan bagian ini.

## Persiapan

1. Docker Desktop menyala dan container `db-proyekakhir` berjalan.
2. Data demo terisi. Jika belum, jalankan `dotnet run -- demo isi` dari folder project.
3. Jalankan aplikasi: `dotnet run`, lalu buka http://localhost:5215.
4. Akun uji (password lokal tidak ditulis di sini karena file ini ikut git; gunakan password yang diatur Baim):

| Role | Email |
|---|---|
| Super Admin | superadmin@gmail.com |
| Admin Operasional | admin.uji@contoh.com |
| Kasir | kasir.uji@contoh.com |

> Gunakan jendela penyamaran (incognito) untuk login role kedua secara bersamaan.

---

## A. Login dan hak akses (semua role)

| No | Langkah | Hasil yang diharapkan | OK | Catatan |
|---|---|---|---|---|
| A1 | Buka http://localhost:5215 tanpa login | Diarahkan ke halaman Login | [ ] | |
| A2 | Login dengan password salah (T002) | "Email atau password tidak sesuai." | [ ] | |
| A3 | Login dengan email/password kosong (T003, T004) | Pesan wajib isi di bawah kolom | [ ] | |
| A4 | Login benar sebagai tiap role | Masuk Dashboard; nama dan badge role tampil di kanan atas | [ ] | |
| A5 | Perhatikan menu tiap role | SA: Dashboard, Stok, Laporan, Data Master, Approval, Target, Pengguna · Admin: Dashboard, Stok, Laporan, Data Master, Produksi, Timbangan · Kasir: Dashboard, Stok, Laporan, Penjualan, Kas | [ ] | |
| A6 | Sebagai Kasir, ketik alamat `/ProduksiRaw` (T011, T012) | "Anda tidak memiliki izin untuk mengakses halaman ini." | [ ] | |
| A7 | Sebagai Admin, ketik alamat `/Laporan/Keuangan?jenis=Kas` (T013) | Akses ditolak | [ ] | |
| A8 | Ketik alamat ngawur, mis. `/abc` | Halaman "Halaman tidak ditemukan" (404) berbahasa Indonesia | [ ] | |
| A9 | Klik beberapa menu | Menu halaman yang sedang dibuka tercetak tebal | [ ] | |
| A10 | Logout, lalu buka lagi alamat `/Dashboard` | Kembali ke Login (tombol Back browser mungkin menampilkan salinan lama; tekan Refresh untuk memastikan) | [ ] | |

## B. Super Admin

| No | Langkah | Hasil yang diharapkan | OK | Catatan |
|---|---|---|---|---|
| B1 | Dashboard (default bulan berjalan) | Capaian target Oktober ±88%, 6 transaksi menunggu approval, tombol "Periksa sekarang" | [ ] | |
| B2 🖥️ | Ganti filter periode 01/09/2026 – 26/10/2026 | 4 grafik terisi: Raw harian (biru/oranye), penjualan harian (garis), saldo stok (tidak ada batang merah), keluar per jenis (donat) | [ ] | |
| B3 🖥️ | Arahkan kursor ke batang/titik grafik | Tooltip berformat "… ton" atau "Rp …" | [ ] | |
| B4 | Bandingkan tabel saldo di Dashboard dengan menu Stok (T084) | Angka setiap material sama | [ ] | |
| B5 | Approval → tab Penjualan → Periksa salah satu | Data tiket tampil read-only, ada tombol Setujui dan form Tolak | [ ] | |
| B6 | Tolak tanpa catatan (T055, T056) | "Catatan penolakan wajib diisi." | [ ] | |
| B7 | Setujui transaksi cash/transfer (T053) | Pesan sukses "Kas masuk dicatat"; jumlah menunggu berkurang | [ ] | |
| B8 | Setujui transaksi tempo (jika ada) | Pesan "Piutang dibuat" | [ ] | |
| B9 | Buka lagi transaksi yang sudah diputuskan (T057) | Tombol Setujui/Tolak tidak ada | [ ] | |
| B10 | Approval → tab Aju Kas → setujui AK yang menunggu | Kas keluar dicatat | [ ] | |
| B11 | Target → tambah target 15/10/2026 – 15/11/2026 (bertumpuk dengan Oktober, BR-27) | "Rentang tanggal bertabrakan dengan target lain (01/10/2026 – 31/10/2026)." | [ ] | |
| B12 | Pengguna → tambah akun baru, lalu nonaktifkan | Akun nonaktif tidak bisa login | [ ] | |
| B13 | Laporan | Ada 6 laporan operasional dan 4 laporan keuangan | [ ] | |

## C. Admin Operasional

| No | Langkah | Hasil yang diharapkan | OK | Catatan |
|---|---|---|---|---|
| C1 🖥️ | Produksi → Produksi Raw → Tambah, pilih sumber Tambang lalu Supplier | Isian jam tampil untuk Tambang, isian supplier tampil untuk Supplier | [ ] | |
| C2 | Simpan Tambang dengan jam selesai sebelum jam mulai (T016) | "Jam selesai harus lebih besar dari jam mulai." | [ ] | |
| C3 | Simpan Tambang 400 ton, 07:00–16:00, nopol "bm 1234 ab" (T014) | Tersimpan; total jam 9,00; produktivitas 44,44 ton/jam; nopol jadi "BM 1234 AB" | [ ] | |
| C4 | Tonase negatif (T018) / tonase 0 (T017) | Negatif ditolak, 0 diterima | [ ] | |
| C5 | Cek menu Stok setelah C3 | Saldo RAW bertambah 400 | [ ] | |
| C6 🖥️ | Produksi → Terima Raw → Tambah; isi Raw 100, tambah baris BAY 60 dan ABU 30 | Total berjalan 90,00 dengan badge "Selisih" | [ ] | |
| C7 | Simpan C6 apa adanya (T029/T030) | "Total hasil olahan harus sama dengan jumlah Raw yang diproses." | [ ] | |
| C8 🖥️ | Ubah ABU jadi 40 lalu simpan (T028) | Badge "Sesuai", tersimpan; Stok: RAW −100, BAY +60, ABU +40 | [ ] | |
| C9 🖥️ | Tombol Hapus baris di form Terima Raw | Baris hilang, nomor baris dan total diperbarui | [ ] | |
| C10 | Pembentukan Base: BSA 50 = TNH 20 + BAY 25 (T071) | "Jumlah produk akhir harus sama dengan jumlah seluruh bahan." | [ ] | |
| C11 | Pembentukan Base tanpa Tanah (T072) | Ditolak: minimal satu Tanah dan satu olahan | [ ] | |
| C12 | Pembentukan Base BSA 50 = TNH 20 + BAY 30 (T069) | Tersimpan; TNH −20, BAY −30, BSA +50 | [ ] | |
| C13 🖥️ | Timbangan → Tambah Tiket, isi gross 30,5 dan tara 10,25 | Kolom Netto langsung 20,25 | [ ] | |
| C14 | Tara lebih besar dari gross (T023) | "Tara tidak boleh lebih besar dari gross." | [ ] | |
| C15 | Simpan tiket jual tanpa customer | "Customer wajib dipilih untuk tiket jual." | [ ] | |
| C16 | Simpan tiket jual valid, lalu buat lagi nomor tiket sama huruf kecil (T025, T074–T077) | "Nomor tiket sudah digunakan." | [ ] | |
| C17 | Tab Jual / Keluar / UTM di daftar Timbangan | Daftar tersaring sesuai jenis | [ ] | |
| C18 | Buka tiket demo yang sudah diproses Kasir (badge "Sudah diproses Kasir") → Ubah (BR-14) | Material, gross, tara, jenis terkunci; tombol Hapus tidak ada | [ ] | |
| C19 🖥️ | Laporan → Produksi Raw → Ekspor CSV, buka di Excel | Kolom terpisah rapi, huruf "–" tidak rusak. **Jika semua isi menumpuk di satu kolom, laporkan** (perlu ganti pemisah ke titik koma) | [ ] | |

## D. Kasir

| No | Langkah | Hasil yang diharapkan | OK | Catatan |
|---|---|---|---|---|
| D1 | Penjualan → Tiket Tersedia | Hanya tiket jual yang belum diproses (termasuk tiket dari C16) | [ ] | |
| D2 | Proses tiket: data tiket tampil read-only (T045) | Tidak ada isian nopol/gross/netto; hanya harga, metode, jatuh tempo | [ ] | |
| D3 🖥️ | Ketik harga satuan | Total harga langsung tampil (netto × harga) | [ ] | |
| D4 🖥️ | Pilih metode Tempo lalu Cash | Isian jatuh tempo muncul hanya untuk Tempo | [ ] | |
| D5 | Harga 0 (T043) / Tempo tanpa jatuh tempo (T044) | Ditolak dengan pesan jelas | [ ] | |
| D6 | Ajukan valid (T042) | Nomor JM-yyyyMMdd-NNNN, status Menunggu approval | [ ] | |
| D7 | Buka transaksi yang Disetujui → coba Ubah/Hapus (T049–T051) | Tidak ada tombol; alamat Edit dialihkan dengan pesan | [ ] | |
| D8 | Buka transaksi Ditolak → Ajukan ulang | Catatan penolakan tampil; setelah simpan status kembali Menunggu | [ ] | |
| D9 | Penjualan → Piutang | Baris merah "Lewat … hari" untuk piutang yang lewat jatuh tempo (data demo berisi 8) | [ ] | |
| D9a | Buat Jual Material tempo dengan jatuh tempo 3 hari lagi, minta Super Admin menyetujui, lalu buka Piutang | Baris kuning "Segera, 3 hari lagi" (data demo belum punya piutang ≤ 7 hari) | [ ] | |
| D10 | Tandai Lunas dengan tanggal besok | Ditolak; dengan tanggal hari ini berhasil; Laporan Kas **tidak** bertambah | [ ] | |
| D11 | Kas → Aju Kas → nominal 0 (T060) | "Nominal harus lebih dari 0." | [ ] | |
| D12 | Ajukan aju kas valid (T058), ubah lalu hapus selagi menunggu (T061–T063) | Berhasil | [ ] | |
| D13 | Aju kas Disetujui → Catat pengembalian dana lebih besar dari nominal | Ditolak; nominal yang benar tersimpan, kas tidak bertambah | [ ] | |
| D14 | Kas → Laporan Kas, periode September–Oktober | Saldo awal, saldo berjalan tiap baris, saldo akhir | [ ] | |
| D15 | Tambah transaksi kas manual, lalu coba Ubah baris dari penjualan | Manual bisa diubah/hapus; baris penjualan/aju kas tidak punya tombol | [ ] | |
| D16 🖥️ | Laporan → Kas → Ekspor CSV, buka di Excel | Saldo awal di baris pertama, total di baris terakhir | [ ] | |

## E. Alur lengkap lintas role (untuk demo sidang)

| No | Langkah | Role | OK |
|---|---|---|---|
| E1 | Catat Produksi Raw tambang | Admin | [ ] |
| E2 | Terima Raw → hasil olahan | Admin | [ ] |
| E3 | Tiket Timbangan jual untuk material olahan | Admin | [ ] |
| E4 | Proses tiket menjadi Jual Material (tempo) | Kasir | [ ] |
| E5 | Setujui penjualan → piutang terbentuk | Super Admin | [ ] |
| E6 | Lihat piutang, tandai lunas | Kasir | [ ] |
| E7 | Cek Dashboard: produksi, penjualan, stok berubah sesuai | Super Admin | [ ] |

## Setelah pengujian

- Data yang dibuat saat pengujian tetap tersimpan. Untuk kembali ke data demo yang bersih: `dotnet run -- demo hapus` lalu `dotnet run -- demo isi`. Data uji lama di luar data demo **tidak** ikut terhapus.
- Kirim nomor langkah yang tidak sesuai beserta tangkapan layar agar bisa diperbaiki.
