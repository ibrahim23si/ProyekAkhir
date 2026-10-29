# Panduan Uji Manual per Role (Fase 10.1)

Panduan ini untuk menguji aplikasi lewat browser sebelum sidang. Setiap langkah punya hasil yang diharapkan. Beri tanda `[x]` jika sesuai, dan catat di kolom **Catatan** jika tidak.

Bagian bertanda 🖥️ **hanya bisa dicek di browser** (JavaScript, grafik, Excel). Bagian ini belum teruji otomatis, jadi utamakan bagian ini.

## Persiapan

1. Docker Desktop menyala dan container `db-proyekakhir` berjalan.
2. Data demo terisi. Jika belum, jalankan `dotnet run -- demo isi` dari folder project. Data demo versi draf 23 berisi juga 21 tiket **Batu Kotor** dan customer "Umum"; jika data demo dibuat sebelum 27/10/2026, segarkan dengan `dotnet run -- demo hapus` lalu `dotnet run -- demo isi` (perubahan uji manual pada data demo ikut hilang, data lain tidak).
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
| A5 | Perhatikan menu tiap role | SA: Dashboard, Stok, Laporan, Data Master, Approval, Target, Pengguna · Admin: Dashboard, Stok, Laporan, Produksi, Timbangan (**tanpa** Data Master, draf 23) · Kasir: Dashboard, Stok, Laporan, Penjualan, Kas | [ ] | |
| A6 | Sebagai Kasir, ketik alamat `/ProduksiRaw` (T011, T012) | "Anda tidak memiliki izin untuk mengakses halaman ini." | [ ] | |
| A7 | Sebagai Admin, ketik alamat `/Laporan/Keuangan?jenis=Kas` (T013) | Akses ditolak | [ ] | |
| A7a | Sebagai Admin, ketik alamat `/Material` dan `/Customer` (draf 23: data master hanya Super Admin) | Akses ditolak | [ ] | |
| A8 | Ketik alamat ngawur, mis. `/abc` | Halaman "Halaman tidak ditemukan" (404) berbahasa Indonesia | [ ] | |
| A9 | Klik beberapa menu | Menu halaman yang sedang dibuka tercetak tebal | [ ] | |
| A10 | Logout, lalu buka lagi alamat `/Dashboard` | Kembali ke Login (tombol Back browser mungkin menampilkan salinan lama; tekan Refresh untuk memastikan) | [ ] | |

## B. Super Admin

| No | Langkah | Hasil yang diharapkan | OK | Catatan |
|---|---|---|---|---|
| B1 | Dashboard (default bulan berjalan) | Capaian target Oktober ±88%, 6 transaksi menunggu approval, tombol "Periksa sekarang" | [ ] | |
| B2 🖥️ | Ganti filter periode 01/09/2026 – 26/10/2026 | 5 grafik terisi: Raw harian (biru/oranye), penjualan harian (garis), saldo stok (tidak ada batang merah, tanpa BTK), keluar per jenis (donat), **Batu Kotor keluar per hari** (batang bertumpuk jual/keluar/UTM) | [ ] | |
| B3 🖥️ | Arahkan kursor ke batang/titik grafik | Tooltip berformat "… ton" atau "Rp …" | [ ] | |
| B4 | Bandingkan **kartu saldo** di Dashboard (kelompok Main Stok dan Sub Stok) dengan menu Stok (T084) | Angka setiap kartu sama; tidak ada kartu BTK; kartu bersaldo negatif berwarna merah dengan badge "Negatif" | [ ] | |
| B4a 🖥️ | Perkecil jendela browser | Kartu saldo tersusun 2 kolom di layar sempit, 3–4 kolom di layar lebar | [ ] | |
| B4b | Kartu "Penjualan disetujui" | Total, lalu rincian **Material stok** dan **Batu Kotor** (ton dan rupiah) | [ ] | |
| B5 | Approval → tab Penjualan → Periksa salah satu | Data tiket tampil read-only, ada tombol Setujui dan form Tolak | [ ] | |
| B6 | Tolak tanpa catatan (T055, T056) | "Catatan penolakan wajib diisi." | [ ] | |
| B7 | Setujui transaksi cash/transfer (T053) | Pesan sukses "Kas masuk dicatat"; jumlah menunggu berkurang | [ ] | |
| B8 | Setujui transaksi tempo (jika ada) | Pesan "Piutang dibuat" | [ ] | |
| B9 | Buka lagi transaksi yang sudah diputuskan (T057) | Tombol Setujui/Tolak tidak ada | [ ] | |
| B10 | Approval → tab Aju Kas → setujui AK yang menunggu | Kas keluar dicatat | [ ] | |
| B11 | Target → tambah target 15/10/2026 – 15/11/2026 (bertumpuk dengan Oktober, BR-27) | "Rentang tanggal bertabrakan dengan target lain (01/10/2026 – 31/10/2026)." | [ ] | |
| B12 | Pengguna → tambah akun baru, lalu nonaktifkan | Akun nonaktif tidak bisa login | [ ] | |
| B13 | Laporan | Ada 6 laporan operasional dan 4 laporan keuangan | [ ] | |
| B14 | Data Master → Material | BTK "Batu Kotor" berkelompok Non-stok, tanpa tombol Nonaktifkan (seperti RAW dan TNH) | [ ] | |
| B15 | Data Master → Material → tambah material olahan baru, lalu buka Dashboard | Kartu saldo material baru muncul otomatis dengan saldo 0,00 (nonaktifkan lagi setelah dicek; kartu nonaktif bersaldo 0 akan hilang) | [ ] | |
| B16 | Laporan → Timbangan, periode 01/09/2026 – 31/10/2026, isi **Cari** `btk` lalu Tampilkan | Hanya baris Batu Kotor; total gross/tara/netto dihitung ulang dari baris yang tampil | [ ] | |
| B17 | Klik ekspor pada laporan B16 | File hanya berisi baris hasil pencarian | [ ] | |
| B18 | Laporan → Terima Raw, cari `base ayakan` | Hanya baris BAY; total "Raw diolah" kosong (tidak bisa dijumlah per baris), total "Tonase hasil" terisi | [ ] | |
| B19 | Stok → cari `split` | Hanya material Split (SPL, SP12, SP21); bagian Main Stok "Tidak ada material yang cocok." | [ ] | |
| B20 | Approval → tab Disetujui → cari `umum`, lalu pindah ke tab Ditolak | Hanya penjualan ke customer Umum; kata kunci tetap terbawa saat pindah tab | [ ] | |

## C. Admin Operasional

| No | Langkah | Hasil yang diharapkan | OK | Catatan |
|---|---|---|---|---|
| C1 🖥️ | Produksi → Produksi Raw → Tambah, pilih sumber Tambang lalu Supplier | Isian jam tampil untuk Tambang, isian supplier tampil untuk Supplier | [ ] | |
| C2 | Simpan Tambang dengan jam selesai sebelum jam mulai (T016) | "Jam selesai harus lebih besar dari jam mulai." | [ ] | |
| C3 | Simpan Tambang gross 412, tara 12 (kolom Netto langsung 400,00), 07:00–16:00, nopol "bm 1234 ab" (T014, Tugas 12.6) | Tersimpan; daftar menampilkan gross 412,00, tara 12,00, netto 400,00; total jam 9,00; produktivitas 44,44 ton/jam; nopol jadi "BM 1234 AB" | [ ] | |
| C4 | Tara lebih besar dari gross / gross negatif (T018) / gross = tara (T017) | "Tara tidak boleh lebih besar dari gross." / "Gross tidak boleh negatif." / netto 0 diterima | [ ] | |
| C4a | Produksi → Produksi Tanah → Tambah gross 25,5 tara 9,5 | Netto 16,00 tersimpan; saldo TNH bertambah 16 | [ ] | |
| C5 | Cek menu Stok setelah C3 | Saldo RAW bertambah 400 | [ ] | |
| C6 🖥️ | Produksi → Terima Raw → Tambah; baris BAY gross 130 tara 10, tambah baris SPL gross 110 tara 10 | Netto per baris 120,00 dan 100,00; "Jumlah Raw yang diproses" otomatis 220,00 (tidak bisa diketik) | [ ] | |
| C7 | Tambah baris ABU gross 10 tara 12, simpan | Netto ABU merah −2,00; "Baris 3: tara tidak boleh lebih besar dari gross." | [ ] | |
| C8 🖥️ | Ubah ABU jadi gross 90 tara 10 lalu simpan (T028) | Jumlah Raw 300,00, tersimpan; Stok: RAW −300, BAY +120, SPL +100, ABU +80; halaman Detail menampilkan Gross/Tara/Netto | [ ] | |
| C9 🖥️ | Tombol Hapus baris di form Terima Raw | Baris hilang, nomor baris, total, dan jumlah Raw diperbarui | [ ] | |
| C10 | Pembentukan Base: isi tara bahan tanpa gross | "Baris n: gross wajib diisi." | [ ] | |
| C11 | Pembentukan Base tanpa Tanah (T072) | Ditolak: minimal satu Tanah dan satu olahan | [ ] | |
| C12 | Pembentukan Base BSA ← TNH gross 25 tara 5 + BAY gross 40 tara 10 (T069) | Jumlah produk akhir otomatis 50,00; tersimpan; TNH −20, BAY −30, BSA +50 | [ ] | |
| C13 🖥️ | Timbangan → Tambah Tiket, isi gross 30,5 dan tara 10,25 | Kolom Netto langsung 20,25 | [ ] | |
| C14 | Tara lebih besar dari gross (T023) | "Tara tidak boleh lebih besar dari gross." | [ ] | |
| C15 | Simpan tiket jual tanpa customer | "Customer wajib dipilih untuk tiket jual." | [ ] | |
| C16 | Timbangan → Tambah Tiket: lihat isian Nomor tiket, lalu simpan tiket jual valid dan buat satu tiket lagi (BR-13, Tugas 12.5) | Isian berisi "Otomatis saat disimpan" dan tidak bisa diketik; pesan sukses menyebut nomornya (mis. "Tiket 0001 …"), tiket kedua bernomor berikutnya (0002) | [ ] | |
| C16a | Hapus tiket terakhir dari C16, lalu buat tiket baru | Nomor tiket yang dihapus tidak dipakai lagi (mis. 0002 dihapus → tiket baru 0003) | [ ] | |
| C16b | Ubah tiket dari C16 | Nomor tiket tampil tetapi tidak bisa diubah | [ ] | |
| C17 | Tab Jual / Keluar / UTM di daftar Timbangan | Daftar tersaring sesuai jenis | [ ] | |
| C18 | Buka tiket demo yang sudah diproses Kasir (badge "Sudah diproses Kasir") → Ubah (BR-14) | Material, gross, tara, jenis terkunci; tombol Hapus tidak ada | [ ] | |
| C19 🖥️ | Laporan → Produksi Raw → **Ekspor Excel**, buka file .xlsx | Judul, nama perusahaan, dan periode di atas; header tebal dengan filter; kolom terpisah rapi; angka bertitik ribuan (1.050,50); tanggal dd/mm/yyyy; baris Total tebal | [ ] | |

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
| D16 🖥️ | Laporan → Kas → Ekspor Excel, buka file .xlsx | Saldo awal di baris pertama, total di baris terakhir | [ ] | |

## E. Batu Kotor (draf 23, T085)

| No | Langkah | Hasil yang diharapkan | OK | Catatan |
|---|---|---|---|---|
| E1 | Catat saldo beberapa material di menu Stok (mis. BAY, ABU) | Sebagai pembanding | [ ] | |
| E2 | Admin: Timbangan → tiket **Jual** material BTK, customer "Umum", gross 28,4 tara 10 | Tersimpan, netto 18,40 | [ ] | |
| E3 | Buka menu Stok | Semua saldo **sama** dengan E1; BTK **tidak** ada di halaman Stok | [ ] | |
| E4 | Admin: tiket BTK jenis **Keluar** dan **UTM** | Tersimpan; saldo Stok tetap sama | [ ] | |
| E5 | Admin: ubah material tiket Keluar dari BTK ke BAY, lalu kembalikan ke BTK | Saldo BAY turun 18,40, lalu kembali seperti semula | [ ] | |
| E6 | Admin: buka form Terima Raw, Pembentukan Base, Saldo Awal | BTK **tidak** ada di pilihan material | [ ] | |
| E7 | Kasir: Tiket Tersedia → proses tiket BTK dari E2, harga per ton (mis. 60.000) | Jual Material tersimpan, total = netto × harga | [ ] | |
| E8 | Super Admin: setujui transaksi E7 | Kas masuk tercatat; saldo Stok tetap sama | [ ] | |
| E9 | Admin: coba ubah gross atau hapus tiket E2 setelah diproses (BR-14) | Ditolak, sama seperti tiket material lain | [ ] | |
| E10 | Dashboard | Kartu penjualan Batu Kotor bertambah; grafik "Batu Kotor keluar per hari" menunjukkan batang hari ini | [ ] | |
| E11 | Laporan → Jual Material → filter Kelompok "Batu Kotor", lalu Ekspor Excel | Hanya transaksi BTK; kolom "Kelompok" berisi "Batu Kotor" | [ ] | |

## F. Alur lengkap lintas role (untuk demo sidang)

| No | Langkah | Role | OK |
|---|---|---|---|
| F1 | Catat Produksi Raw tambang | Admin | [ ] |
| F2 | Terima Raw → hasil olahan | Admin | [ ] |
| F3 | Tiket Timbangan jual untuk material olahan | Admin | [ ] |
| F4 | Proses tiket menjadi Jual Material (tempo) | Kasir | [ ] |
| F5 | Setujui penjualan → piutang terbentuk | Super Admin | [ ] |
| F6 | Lihat piutang, tandai lunas | Kasir | [ ] |
| F7 | Cek Dashboard: produksi, penjualan, stok berubah sesuai | Super Admin | [ ] |

## Setelah pengujian

- Data yang dibuat saat pengujian tetap tersimpan. Untuk kembali ke data demo yang bersih: `dotnet run -- demo hapus` lalu `dotnet run -- demo isi`. Data uji lama di luar data demo **tidak** ikut terhapus.
- Kirim nomor langkah yang tidak sesuai beserta tangkapan layar agar bisa diperbaiki.
