# Panduan Uji Manual per Role (Fase 10.1)

Panduan ini untuk menguji aplikasi lewat browser sebelum sidang. Setiap langkah punya hasil yang diharapkan. Beri tanda `[x]` jika sesuai, dan catat di kolom **Catatan** jika tidak.

Bagian bertanda 🖥️ **hanya bisa dicek di browser** (JavaScript, grafik, Excel). Bagian ini belum teruji otomatis, jadi utamakan bagian ini.

## Persiapan

1. Docker Desktop menyala dan container `db-proyekakhir` berjalan.
2. Data demo terisi. Jika belum, jalankan `dotnet run -- demo isi` dari folder project. Data demo berisi juga 21 tiket **Raw (Batu Kotor)** yang dijual langsung dan customer "Umum"; jika data demo dibuat sebelum 29/10/2026, segarkan dengan `dotnet run -- demo hapus` lalu `dotnet run -- demo isi` (perubahan uji manual pada data demo ikut hilang, data lain tidak).
3. **Iterasi 5 (sekali saja):** pastikan migration terbaru sudah diterapkan dengan `dotnet ef database update` (menambah kolom penguncian akun di `users` dan tabel `activity_logs`). Jika sudah, perintah ini hanya menampilkan "No migrations were applied". Tanpa migration ini halaman Login error.
4. Jalankan aplikasi: `dotnet run`, lalu buka http://localhost:5215. Jika aplikasi sudah berjalan sebelum Iterasi 5, hentikan dulu (`Ctrl+C`) lalu jalankan ulang, dan tekan `Cmd+Shift+R` di browser.
5. Akun uji (password lokal tidak ditulis di sini karena file ini ikut git; gunakan password yang diatur Baim):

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
| A2 | Login dengan password salah, Kode CAPTCHA diisi benar (T002) | "Email atau password tidak sesuai." | [ ] | |
| A3 | Login dengan email/password kosong, Kode CAPTCHA diisi benar (T003, T004) | Pesan wajib isi di bawah kolom | [ ] | |
| A4 | Login benar (email, password, dan Kode CAPTCHA) sebagai tiap role | Masuk Dashboard; nama dan badge role tampil di kanan atas | [ ] | |
| A5 | Perhatikan menu tiap role | SA: Dashboard, Stok, Laporan, Data Master, Approval, Target, Pengguna, **Activity Log** · Admin: Dashboard, Stok, Laporan, Produksi, Timbangan (**tanpa** Data Master, draf 23) · Kasir: Dashboard, Stok, Laporan, Penjualan, Kas | [ ] | |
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
| B2 🖥️ | Ganti filter periode 01/09/2026 – 26/10/2026 | 4 grafik terisi: Raw harian (biru/oranye), penjualan harian (garis), saldo stok (tidak ada batang merah), keluar per jenis (donat). Tidak ada lagi grafik Batu Kotor terpisah | [ ] | |
| B3 🖥️ | Arahkan kursor ke batang/titik grafik | Tooltip berformat "… ton" atau "Rp …" | [ ] | |
| B4 | Bandingkan **kartu saldo** di Dashboard (kelompok Main Stok dan Sub Stok) dengan menu Stok (T084) | Angka setiap kartu sama; kartu RAW bernama "Raw (Batu Kotor)"; kartu bersaldo negatif berwarna merah dengan badge "Negatif" | [ ] | |
| B4a 🖥️ | Perkecil jendela browser | Kartu saldo tersusun 2 kolom di layar sempit, 3–4 kolom di layar lebar | [ ] | |
| B4b | Kartu "Penjualan disetujui" | Total rupiah dan ton (tanpa rincian Batu Kotor) | [ ] | |
| B5 | Approval → tab Penjualan → Periksa salah satu | Data tiket tampil read-only, ada tombol Setujui dan form Tolak | [ ] | |
| B6 | Tolak tanpa catatan (T055, T056) | "Catatan penolakan wajib diisi." | [ ] | |
| B7 | Setujui transaksi cash/transfer (T053) | Pesan sukses "Kas masuk dicatat"; jumlah menunggu berkurang | [ ] | |
| B8 | Setujui transaksi tempo (jika ada) | Pesan "Piutang dibuat" | [ ] | |
| B9 | Buka lagi transaksi yang sudah diputuskan (T057) | Tombol Setujui/Tolak tidak ada | [ ] | |
| B10 | Approval → tab Aju Kas → setujui AK yang menunggu | Kas keluar dicatat | [ ] | |
| B11 | Target → tambah target 15/10/2026 – 15/11/2026 (bertumpuk dengan Oktober, BR-27) | "Rentang tanggal bertabrakan dengan target lain (01/10/2026 – 31/10/2026)." | [ ] | |
| B12 | Pengguna → tambah akun baru, lalu nonaktifkan | Akun nonaktif tidak bisa login | [ ] | |
| B13 | Laporan | Ada 6 laporan operasional dan 4 laporan keuangan | [ ] | |
| B14 | Data Master → Material | Tidak ada BTK; RAW bernama "Raw (Batu Kotor)"; RAW dan TNH tanpa tombol Nonaktifkan | [ ] | |
| B15 | Data Master → Material → tambah material olahan baru, lalu buka Dashboard | Kartu saldo material baru muncul otomatis dengan saldo 0,00 (nonaktifkan lagi setelah dicek; kartu nonaktif bersaldo 0 akan hilang) | [ ] | |
| B16 | Laporan → Timbangan, periode 01/09/2026 – 31/10/2026, isi **Cari** `batu kotor` lalu Tampilkan | Hanya baris material RAW (Batu Kotor); total gross/tara/netto dihitung ulang dari baris yang tampil | [ ] | |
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

## E. Raw (Batu Kotor) dijual langsung (keputusan 29/10/2026)

| No | Langkah | Hasil yang diharapkan | OK | Catatan |
|---|---|---|---|---|
| E1 | Catat saldo RAW di menu Stok | Sebagai pembanding | [ ] | |
| E2 | Admin: Timbangan → tiket **Jual** material "RAW – Raw (Batu Kotor)", customer "Umum", gross 28,4 tara 10 | Tersimpan, netto 18,40 | [ ] | |
| E3 | Buka menu Stok | Saldo RAW **berkurang 18,40** dari E1 | [ ] | |
| E4 | Admin: tiket RAW jenis **Keluar** dan **UTM** | Tersimpan; saldo RAW ikut berkurang | [ ] | |
| E5 | Data Master → Material, form Timbangan, Terima Raw, Saldo Awal | Tidak ada material BTK di mana pun | [ ] | |
| E6 | Kasir: Tiket Tersedia → proses tiket dari E2, harga per ton (mis. 60.000) | Jual Material tersimpan, total = netto × harga | [ ] | |
| E7 | Super Admin: setujui transaksi E6 | Kas masuk tercatat; saldo RAW tidak berubah lagi (sudah berkurang di E2) | [ ] | |
| E8 | Admin: coba ubah gross atau hapus tiket E2 setelah diproses (BR-14) | Ditolak, sama seperti tiket material lain | [ ] | |
| E9 | Laporan → Jual Material → Ekspor Excel | Transaksi RAW ada; tidak ada filter/kolom "Kelompok" | [ ] | |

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

## G. Iterasi 5: login dan Activity Log (masukan pimpinan 2/11/2026, draf 31)

Nomor **IT5-xx** adalah label sementara; nomor kasus uji T resmi ditentukan di laporan. Mulai sekarang **setiap login wajib mengisi Kode CAPTCHA** (5 angka pada gambar). Untuk langkah penguncian, pakai akun uji (mis. `admin.uji@contoh.com`), **jangan** akun Super Admin, karena akun yang terkunci baru bisa dipakai lagi setelah 15 menit.

| No | Langkah | Hasil yang diharapkan | OK | Catatan |
|---|---|---|---|---|
| IT5-01 🖥️ | Halaman Login: ketik password, klik ikon mata di kanan kolom password, lalu klik lagi | Klik pertama: password terlihat, ikon berganti mata dicoret. Klik kedua: tersembunyi lagi. Form tidak terkirim | [ ] | |
| IT5-02 🖥️ | Perhatikan header halaman Login dan halaman lain setelah login | Tidak ada tulisan "SI Batu Andesit". Navbar hanya berisi **ikon logo ITB** (tanpa tulisan). Halaman Login menampilkan logo lengkap PT Inti Teknosarana Bangun di atas "Masuk ke Sistem". Judul tab: "… - PT Inti Teknosarana Bangun" | [ ] | |
| IT5-03 🖥️ | Halaman Login: lihat gambar CAPTCHA, ketik sesuatu di Kode CAPTCHA, lalu klik **Ganti kode** | Gambar 5 angka berganti, isian Kode CAPTCHA kosong lagi, halaman tidak dimuat ulang | [ ] | |
| IT5-04 | Login dengan email dan password benar, Kode CAPTCHA kosong | "Kode CAPTCHA wajib diisi." | [ ] | |
| IT5-05 | Login dengan email dan password benar, Kode CAPTCHA salah | "Kode CAPTCHA tidak sesuai. Ketik kode yang baru."; gambar berganti; isian CAPTCHA kosong | [ ] | |
| IT5-06 | Buka halaman Login, hentikan aplikasi (`Ctrl+C`) dan jalankan lagi, lalu kirim form dengan kode dari gambar lama | "Kode CAPTCHA kedaluwarsa. Ketik kode yang baru." | [ ] | |
| IT5-07 | Akun uji: login dengan password salah (CAPTCHA benar) sebanyak 4 kali, lalu password benar | 4× "Email atau password tidak sesuai."; percobaan ke-5 (benar) masuk Dashboard. Logout | [ ] | |
| IT5-08 | Akun uji yang sama: password salah (CAPTCHA benar) 5 kali berturut-turut | Kelima-limanya "Email atau password tidak sesuai." (hitungan dari IT5-07 sudah kembali 0 setelah login berhasil) | [ ] | |
| IT5-09 | Setelah IT5-08, login dengan password **benar** | "Akun dikunci sementara karena 5 kali gagal login berturut-turut. Coba lagi setelah pukul HH:mm WIB." (sekitar 15 menit dari IT5-08) | [ ] | |
| IT5-10 | Masih terkunci, login dengan password **salah** | Tetap "Email atau password tidak sesuai." (tidak memberi tahu bahwa akun terkunci) | [ ] | |
| IT5-11 | Login dengan email yang tidak terdaftar | "Email atau password tidak sesuai." | [ ] | |
| IT5-12 | Akun lain (mis. Kasir) tetap bisa login selama akun uji terkunci | Masuk Dashboard (penguncian per akun) | [ ] | |
| IT5-13 | Tunggu sampai jam pada IT5-09 lewat, lalu login akun uji dengan password benar | Masuk Dashboard | [ ] | |
| IT5-14 | Sebagai Admin dan Kasir: cari menu Activity Log, lalu ketik alamat `/ActivityLog` | Menu tidak ada; "Anda tidak memiliki izin untuk mengakses halaman ini." | [ ] | |
| IT5-15 | Admin: tambah satu Produksi Raw. Super Admin: buka **Activity Log** | Baris teratas: pengguna Admin, role Admin Operasional, aksi **Tambah**, modul Produksi Raw. "Lihat" → semua kolom di "Nilai sesudah", "Nilai sebelum" berisi "-" | [ ] | |
| IT5-16 | Admin: ubah gross Produksi Raw tadi. Super Admin: buka rinciannya | Aksi **Ubah**; hanya kolom yang berubah (gross, tonase, produktivitas) tampil dan disorot kuning, dengan nilai lama dan baru | [ ] | |
| IT5-17 | Admin: hapus Produksi Raw tadi. Super Admin: buka rinciannya | Aksi **Hapus**; semua kolom ada di "Nilai sebelum" | [ ] | |
| IT5-18 | Super Admin: setujui satu Jual Material dan tolak satu lainnya (dengan catatan), lalu buka Activity Log | Baris **Approve** Jual Material + Tambah Laporan Kas (atau Piutang untuk tempo); baris **Tolak** dengan catatan penolakan di nilai sesudah | [ ] | |
| IT5-19 | Kasir: tandai lunas satu piutang. Super Admin: buka Activity Log | Aksi Ubah modul Piutang, role Kasir, status belum lunas → lunas | [ ] | |
| IT5-20 | Super Admin: menu Pengguna → Ubah akun uji, isi Password **sama dengan password lamanya** (agar tetap bisa dipakai), simpan, lalu buka rincian di Activity Log | Kolom `password`: "(disembunyikan)" → "(diubah)". Tidak ada teks hash/acak password | [ ] | |
| IT5-21 | Admin: isi lalu hapus satu Saldo Awal di menu Stok. Super Admin: buka Activity Log | Dua baris modul **Saldo Awal Stok** (Tambah, Hapus). Transaksi lain tidak menambah baris mutasi stok | [ ] | |
| IT5-22 | Activity Log: coba filter Pengguna = Kasir, Modul = Piutang, Aksi = Ubah, dan rentang tanggal | Hanya baris yang sesuai filter; jumlah aktivitas berubah; tombol Sebelumnya/Berikutnya muncul bila lebih dari 50 baris | [ ] | |
| IT5-23 | Perhatikan halaman Activity Log dan rinciannya | Tidak ada tombol tambah, ubah, atau hapus di mana pun | [ ] | |

## H. Security Testing (Fase 14, 16/11/2026)

Nomor **ST-xx** adalah label sementara; nomor final ditentukan di laporan. ST-01 s.d. ST-12 **sudah dijalankan otomatis** sebagai integration test (`dotnet test --filter "Kategori=Integrasi"` di `ProyekAkhir.Tests`, hasil di `docs/hasil-whitebox.txt` bagian 3). Langkah di bawah ini untuk mengulang secara manual di browser bila diperlukan (mis. untuk tangkapan layar laporan). Pakai **akun uji**, bukan akun Super Admin, untuk ST-01. Untuk ST-11, hapus lagi data uji setelah selesai.

Cara membuka DevTools di Chrome/Edge: klik kanan → **Inspect** (atau `Cmd+Option+I`), tab **Network** untuk header, tab **Console** untuk error CSP.

| No | Langkah | Hasil yang diharapkan | OK | Catatan |
|---|---|---|---|---|
| ST-01 | Akun uji: password salah (CAPTCHA benar) 5 kali, lalu password benar | Sama dengan IT5-08 dan IT5-09: akun dikunci 15 menit (BR-35) | [ ] | |
| ST-02 | Login dengan email tidak terdaftar, lalu dengan email terdaftar + password salah | Keduanya "Email atau password tidak sesuai." (BR-36) | [ ] | |
| ST-03 | Akun uji: Kode CAPTCHA salah 3 kali (password apa saja), lalu login benar | Setiap kali "Kode CAPTCHA tidak sesuai…"; akun **tidak** terkunci, login benar berhasil (BR-37) | [ ] | |
| ST-04 | Login dengan password salah dan CAPTCHA benar. Di halaman berikutnya, ketik **kode lama** (kode dari gambar sebelumnya) | "Kode CAPTCHA tidak sesuai…" atau "kedaluwarsa"; kode hanya berlaku sekali | [ ] | |
| ST-05 🖥️ | Logout, lalu ketik alamat `/Dashboard`, `/ProduksiRaw`, `/Kas`, `/Pengguna` | Selalu diarahkan ke halaman Login | [ ] | |
| ST-06 | Login Kasir lalu Admin Operasional, ketik `/ActivityLog` dan `/Pengguna` | "Anda tidak memiliki izin untuk mengakses halaman ini." | [ ] | |
| ST-07 | Super Admin: ketik `/ActivityLog/Edit/1` dan `/ActivityLog/Delete/1` | Halaman "tidak ditemukan" (404); tidak ada tombol ubah/hapus | [ ] | |
| ST-08 🖥️ | Browser A: login akun uji. Browser B (atau jendela Incognito): Super Admin menonaktifkan akun uji. Browser A: klik menu apa saja | Browser A langsung kembali ke halaman Login | [ ] | |
| ST-09 | Terminal: `docker exec -it db-proyekakhir psql -U appuser -d proyekakhir -c "select email, left(password_hash, 20) from users"` | Kolom berisi teks acak berawalan `AQAAAA…` (hash), bukan password. Rincian Activity Log ubah pengguna hanya "(diubah)" | [ ] | |
| ST-10 | Login dengan email `' OR '1'='1` dan password `' OR '1'='1`; lalu ketik `' OR '1'='1` di kolom Cari Laporan, Stok, dan Approval | Login: "Format email tidak valid." / tidak masuk. Cari: halaman tampil normal tanpa error (hasil kosong) | [ ] | |
| ST-11 🖥️ | Admin: tambah Produksi Raw dengan Keterangan `<script>alert(1)</script>`, buka daftar Produksi Raw, lalu **hapus** data itu | Keterangan tampil sebagai teks `<script>alert(1)</script>`; **tidak** muncul kotak alert | [ ] | |
| ST-12 🖥️ | Buka form Produksi Raw, DevTools → Elements, hapus `<input name="__RequestVerificationToken">`, lalu klik Simpan | Halaman "permintaan tidak valid" (400); data tidak tersimpan | [ ] | |
| ST-13a | Bandingkan `docs/security/zap-baseline-sebelum.html` dan `zap-baseline-sesudah.html` | Peringatan Medium (CSP, anti-clickjacking) dan Low (X-Content-Type-Options, Permissions-Policy, COOP/CORP/COEP) tidak ada lagi di hasil sesudah | [ ] | |
| ST-13b 🖥️ | DevTools → Network → klik permintaan halaman Login → Headers | Ada `Content-Security-Policy`, `X-Frame-Options: DENY`, `X-Content-Type-Options: nosniff`, `Permissions-Policy`, `Cross-Origin-Opener-Policy`, `Cross-Origin-Resource-Policy`, `Cross-Origin-Embedder-Policy`, `Referrer-Policy` | [ ] | |
| ST-13c 🖥️ | DevTools → Console terbuka, lalu buka Dashboard, form Terima Raw (tambah baris, isi gross/tara), Timbangan, Jual Material (ketik harga), Aju Kas (ketik nominal) | Grafik tampil, netto/total/titik ribuan berjalan seperti biasa; **tidak ada** pesan merah "Refused to … Content Security Policy" | [ ] | |

## Setelah pengujian

- Data yang dibuat saat pengujian tetap tersimpan. Untuk kembali ke data demo yang bersih: `dotnet run -- demo hapus` lalu `dotnet run -- demo isi`. Data uji lama di luar data demo **tidak** ikut terhapus.
- Kirim nomor langkah yang tidak sesuai beserta tangkapan layar agar bisa diperbaiki.
