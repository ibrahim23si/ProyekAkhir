# Daftar gambar Hasil Implementasi Sistem (Bab 4.1)

Diambil 17 November 2026 dengan Playwright + Chromium headless, layar desktop 1366 × 768 (gambar daftar = satu layar; dashboard, form, dan detail = satu halaman penuh).
Aplikasi: kode commit `dce2477` (sama dengan aplikasi sekarang), dijalankan di salinan pada port 5299.
Data: **database salinan yang dibuat kosong dari migration lalu diisi data demo** (`dotnet run -- demo isi`, 1 Sep – 25 Okt 2026); database utama tidak disentuh. Akun yang terlihat adalah akun salinan: Super Admin (superadmin@contoh.com), Admin Operasional (admin@contoh.com), Kasir (kasir@contoh.com).
Periode daftar dan dashboard: 1–25 Oktober 2026. Satu tiket Timbangan (0001, BM 8457 KJ) dan satu Jual Material (JM-20261117-0001) dibuat skrip pada 17/11/2026 agar form Jual Material dan Activity Log berisi contoh nyata.
Kolom 'Judul usulan' bukan nomor gambar; nomor gambar ditentukan di laporan.


## Tamu

| File | Judul usulan | Keterangan | Alamat |
|---|---|---|---|
| `01-login.png` | Halaman Login | Form login dengan email, password (tombol tampilkan password), dan kode CAPTCHA 5 angka. | `/Akun/Login` |
| `02-login-captcha-salah.png` | Validasi Login | Login ditolak karena kode CAPTCHA tidak sesuai; isian CAPTCHA dikosongkan dan gambar diganti. | `/Akun/Login` |

## Super Admin

| File | Judul usulan | Keterangan | Alamat |
|---|---|---|---|
| `10-sa-dashboard.png` | Dashboard Super Admin | Kartu capaian target (kosong karena target demo berakhir 31/10/2026 sedangkan gambar diambil 17/11/2026), produktivitas, penjualan, saldo Main Stok dan Sub Stok, serta grafik produksi Raw, penjualan, saldo, dan material keluar. | `/Dashboard?dari=2026-10-01&sampai=2026-10-25` |
| `11-sa-material.png` | Data Master Material | Daftar material beserta kategori dan kelompok (Main Stok / Sub Stok), dengan kolom cari. | `/Material` |
| `12-sa-material-form.png` | Form Tambah Material | Form tambah material baru (kategori olahan atau base). | `/Material/Create` |
| `13-sa-customer.png` | Data Master Customer | Daftar customer dengan tombol ubah dan nonaktifkan. | `/Customer` |
| `14-sa-supplier.png` | Data Master Supplier | Daftar supplier Raw. | `/Supplier` |
| `15-sa-transporter.png` | Data Master Transporter | Daftar transporter pengangkut material. | `/Transporter` |
| `16-sa-target.png` | Target Produksi | Daftar target produksi Raw per periode beserta realisasi. | `/Target` |
| `17-sa-pengguna.png` | Kelola Pengguna | Daftar akun pengguna, role, dan status aktif. | `/Pengguna` |
| `18-sa-pengguna-form.png` | Form Tambah Pengguna | Form tambah akun dengan nama, email, password, dan role. | `/Pengguna/Create` |
| `19-sa-approval-jual.png` | Approval Jual Material | Daftar transaksi Jual Material berstatus pending yang menunggu persetujuan Super Admin. | `/Approval` |
| `20-sa-approval-jual-detail.png` | Detail Approval Jual Material | Rincian transaksi beserta tombol Setujui dan Tolak (dengan catatan penolakan). | `/Approval/Detail/119` |
| `21-sa-approval-ajukas.png` | Approval Aju Kas | Daftar pengajuan kas dari Kasir beserta statusnya. | `/Approval/AjuKas?status=` |
| `22-sa-laporan.png` | Menu Laporan | Pilihan laporan operasional dan keuangan. | `/Laporan` |
| `23-sa-laporan-jual.png` | Laporan Jual Material | Laporan penjualan per periode dengan filter, kolom cari, total, dan tombol ekspor Excel. | `/Laporan/Keuangan?jenis=JualMaterial&dari=2026-10-01&sampai=2026-10-25` |

## Admin Operasional

| File | Judul usulan | Keterangan | Alamat |
|---|---|---|---|
| `30-admin-dashboard.png` | Dashboard Admin Operasional | Dashboard monitoring sesuai hak akses Admin Operasional. | `/Dashboard?dari=2026-10-01&sampai=2026-10-25` |
| `31-admin-produksi-raw.png` | Daftar Produksi Raw | Data Raw masuk dari tambang dan supplier: nopol, gross, tara, netto, jam kerja, dan produktivitas. | `/ProduksiRaw?dari=2026-10-01&sampai=2026-10-25` |
| `32-admin-produksi-raw-form.png` | Form Produksi Raw | Form Produksi Raw sumber tambang; netto dihitung otomatis dari gross − tara (contoh isian, belum disimpan). | `/ProduksiRaw/Create` |
| `33-admin-produksi-raw-validasi.png` | Validasi Form Produksi Raw | Pesan validasi saat form disimpan tanpa isian wajib. | `/ProduksiRaw/Create` |
| `34-admin-produksi-tanah.png` | Daftar Produksi Tanah | Data Produksi Tanah per hari dengan gross, tara, dan netto. | `/ProduksiTanah?dari=2026-10-01&sampai=2026-10-25` |
| `35-admin-terima-raw.png` | Daftar Terima Raw | Transaksi pengolahan Raw di Stone Crusher menjadi hasil olahan. | `/TerimaRaw?dari=2026-10-01&sampai=2026-10-25` |
| `36-admin-terima-raw-form.png` | Form Terima Raw | Hasil olahan diisi per baris (gross, tara, netto); jumlah Raw yang diproses = total netto hasil olahan (contoh isian, belum disimpan). | `/TerimaRaw/Create` |
| `37-admin-terima-raw-detail.png` | Detail Terima Raw | Rincian satu transaksi Terima Raw beserta hasil olahan. | `/TerimaRaw/Detail/47` |
| `38-admin-pembentukan-base.png` | Daftar Pembentukan Base | Transaksi pembentukan Base A dan Base B dari Tanah dan material olahan. | `/PembentukanBase?dari=2026-10-01&sampai=2026-10-25` |
| `39-admin-pembentukan-base-form.png` | Form Pembentukan Base | Form pembentukan Base dengan baris bahan dinamis. | `/PembentukanBase/Create` |
| `40-admin-timbangan.png` | Daftar Timbangan | Tiket Timbangan material keluar (jual, pemakaian internal, dan lainnya) dengan nomor tiket otomatis. | `/Timbangan?dari=2026-10-01&sampai=2026-10-25` |
| `41-admin-timbangan-form.png` | Form Timbangan | Form tiket Timbangan jenis Jual Material: nomor tiket dibuat otomatis, customer wajib untuk jual, netto dihitung otomatis dari gross − tara (contoh isian). | `/Timbangan/Create` |
| `42-admin-stok.png` | Saldo Stok | Saldo Main Stok dan Sub Stok per material yang dihitung dari mutasi. | `/Stok` |
| `43-admin-stok-mutasi.png` | Riwayat Mutasi Stok | Riwayat mutasi masuk/keluar satu material dengan saldo berjalan. | `/Stok/Mutasi?materialId=1&dari=2026-10-01&sampai=2026-10-25` |
| `44-admin-saldo-awal.png` | Saldo Awal Stok | Daftar dan pengisian saldo awal per material. | `/Stok/SaldoAwal` |
| `45-admin-laporan-produksi-raw.png` | Laporan Produksi Raw | Laporan operasional per periode dengan filter, kolom cari, total, dan tombol ekspor Excel. | `/Laporan/Operasional?jenis=ProduksiRaw&dari=2026-10-01&sampai=2026-10-25` |
| `46-admin-akses-ditolak.png` | Akses Ditolak | Admin Operasional membuka halaman khusus Super Admin dan mendapat pesan tidak memiliki izin. | `/Akun/AksesDitolak?ReturnUrl=%2FPengguna` |
| `48-admin-akses-ditolak-approval.png` | Akses Ditolak ke Approval (Admin Operasional) | Admin Operasional membuka halaman Approval yang khusus Super Admin dan mendapat pesan tidak memiliki izin (sesuai kasus uji T011). Diambil 3 Desember 2026 (database salinan, satu layar 1366 × 768). | `/Akun/AksesDitolak?ReturnUrl=%2FApproval` |

## Kasir

| File | Judul usulan | Keterangan | Alamat |
|---|---|---|---|
| `50-kasir-dashboard.png` | Dashboard Kasir | Dashboard monitoring sesuai hak akses Kasir. | `/Dashboard?dari=2026-10-01&sampai=2026-10-25` |
| `51-kasir-tiket-tersedia.png` | Tiket Jual Tersedia | Tiket Timbangan jenis jual yang belum diproses menjadi transaksi Jual Material. | `/JualMaterial/TiketTersedia` |
| `52-kasir-jual-material-form.png` | Form Jual Material | Harga satuan dengan titik ribuan, total otomatis, dan tanggal jatuh tempo untuk metode tempo (contoh isian). | `/JualMaterial/Create?timbanganId=171` |
| `53-kasir-jual-material.png` | Daftar Jual Material | Transaksi Jual Material beserta status approval (pending, approved, rejected). | `/JualMaterial` |
| `54-kasir-jual-material-detail.png` | Detail Jual Material | Rincian transaksi penjualan dan status approval. | `/JualMaterial/Detail/126` |
| `55-kasir-piutang.png` | Daftar Piutang | Piutang dari penjualan tempo, sorotan jatuh tempo, dan tombol tandai lunas. | `/Piutang?semua=true` |
| `56-kasir-aju-kas.png` | Daftar Aju Kas | Pengajuan kas oleh Kasir beserta status approval dan pengembalian dana. | `/AjuKas` |
| `57-kasir-aju-kas-form.png` | Form Aju Kas | Form pengajuan kas dengan nominal bertitik ribuan. | `/AjuKas/Create` |
| `58-kasir-kas.png` | Laporan Kas | Catatan kas masuk dan keluar dengan saldo berjalan; baris dari approval dibuat otomatis. | `/Kas?dari=2026-10-01&sampai=2026-10-25` |
| `59-kasir-laporan-piutang.png` | Laporan Piutang | Laporan keuangan piutang per periode dengan ekspor Excel. | `/Laporan/Keuangan?jenis=Piutang&dari=2026-10-01&sampai=2026-10-25` |
| `60-kasir-akses-ditolak.png` | Akses Ditolak (Kasir) | Kasir membuka halaman Produksi Raw yang khusus Admin Operasional dan mendapat pesan tidak memiliki izin (sesuai kasus uji T012). Diambil 3 Desember 2026 (database salinan, satu layar 1366 × 768). | `/Akun/AksesDitolak?ReturnUrl=%2FProduksiRaw` |

## Super Admin

| File | Judul usulan | Keterangan | Alamat |
|---|---|---|---|
| `24-sa-activity-log.png` | Activity Log | Riwayat aktivitas tambah, ubah, hapus, approve, dan tolak setiap pengguna dengan filter; hanya untuk Super Admin, tanpa ubah/hapus. | `/ActivityLog?dari=2026-11-01&sampai=2026-11-30` |
| `25-sa-activity-log-detail.png` | Detail Activity Log | Nilai sebelum dan sesudah per kolom; kolom yang berubah disorot. | `/ActivityLog/Detail/2` |
| `26-sa-stok.png` | Saldo Stok (Super Admin) | Saldo Main Stok dan Sub Stok per material, hanya lihat; tanpa tombol Saldo Awal (khusus Admin Operasional). Diambil 3 Desember 2026 dengan cara yang sama (database salinan, data demo, 1366 × 768, satu halaman penuh). Saldo SPL 4.172,30 berbeda dengan gambar 42 (4.150,10) karena gambar 42 memuat satu tiket Timbangan tambahan yang dibuat skrip pada 17/11/2026. | `/Stok` |
| `27-sa-stok-mutasi.png` | Riwayat Mutasi Stok (Super Admin) | Riwayat mutasi masuk/keluar material RAW dengan saldo berjalan, hanya lihat. Diambil 3 Desember 2026 dengan cara yang sama (database salinan, data demo, satu layar 1366 × 768); isi tabel sama dengan gambar 43. | `/Stok/Mutasi?materialId=1&dari=2026-10-01&sampai=2026-10-25` |
| `28-sa-akses-ditolak.png` | Akses Ditolak (Super Admin) | Super Admin membuka halaman Saldo Awal yang khusus Admin Operasional dan mendapat pesan tidak memiliki izin. Diambil 3 Desember 2026 (database salinan, satu layar 1366 × 768). Cocok untuk pengujian hak akses (4.2). | `/Akun/AksesDitolak?ReturnUrl=%2FStok%2FSaldoAwal` |

## Akses Ditolak per peran (matriks hak akses)

Halaman Akses Ditolak selalu sama untuk satu peran: pesannya "Anda tidak memiliki izin untuk mengakses halaman ini.", navbar sesuai peran yang login, dan alamat `ReturnUrl` tidak tampil di layar. Karena itu cukup **satu gambar per peran**:

| Peran | Gambar | Halaman yang dicoba |
|---|---|---|
| Super Admin | `28-sa-akses-ditolak.png` | Saldo Awal (`/Stok/SaldoAwal`) |
| Admin Operasional | `48-admin-akses-ditolak-approval.png` (kasus uji T011) | Approval (`/Approval`) |
| Admin Operasional | `46-admin-akses-ditolak.png` (gambar lama, 17/11/2026) | Kelola Pengguna (`/Pengguna`) |
| Kasir | `60-kasir-akses-ditolak.png` (kasus uji T012) | Produksi Raw (`/ProduksiRaw`) |

Matriks di bawah sudah **diperiksa** 3 Desember 2026: setiap kombinasi "ditolak" dibuka dengan Playwright pada database salinan berisi data demo, dan semuanya berakhir di `/Akun/AksesDitolak` dengan judul "Akses Ditolak" dan navbar peran yang benar (38 dari 38). Gambarnya tidak disimpan satu per satu karena isinya identik dengan gambar wakil peran di atas. Daftar halaman diambil dari atribut `[Authorize(Roles = ...)]` di controller.

| Halaman (pemilik) | Alamat | Super Admin | Admin Operasional | Kasir |
|---|---|---|---|---|
| Material (Super Admin) | `/Material` | boleh | ditolak | ditolak |
| Customer (Super Admin) | `/Customer` | boleh | ditolak | ditolak |
| Supplier (Super Admin) | `/Supplier` | boleh | ditolak | ditolak |
| Transporter (Super Admin) | `/Transporter` | boleh | ditolak | ditolak |
| Target (Super Admin) | `/Target` | boleh | ditolak | ditolak |
| Kelola Pengguna (Super Admin) | `/Pengguna` | boleh | ditolak (gambar 46) | ditolak |
| Approval (Super Admin) | `/Approval` | boleh | ditolak (gambar 48, T011) | ditolak |
| Activity Log (Super Admin) | `/ActivityLog` | boleh | ditolak | ditolak |
| Produksi Raw (Admin) | `/ProduksiRaw` | ditolak | boleh | ditolak (gambar 60, T012) |
| Produksi Tanah (Admin) | `/ProduksiTanah` | ditolak | boleh | ditolak |
| Terima Raw (Admin) | `/TerimaRaw` | ditolak | boleh | ditolak |
| Pembentukan Base (Admin) | `/PembentukanBase` | ditolak | boleh | ditolak |
| Timbangan (Admin) | `/Timbangan` | ditolak | boleh | ditolak |
| Saldo Awal (Admin) | `/Stok/SaldoAwal` | ditolak (gambar 28) | boleh | ditolak |
| Jual Material (Kasir) | `/JualMaterial` | ditolak | ditolak | boleh |
| Piutang (Kasir) | `/Piutang` | ditolak | ditolak | boleh |
| Aju Kas (Kasir) | `/AjuKas` | ditolak | ditolak | boleh |
| Kas (Kasir) | `/Kas` | ditolak | ditolak | boleh |
| Laporan Operasional (Super Admin, Admin) | `/Laporan/Operasional?jenis=ProduksiRaw` | boleh | boleh | ditolak |
| Laporan Keuangan (Super Admin, Kasir) | `/Laporan/Keuangan?jenis=JualMaterial` | boleh | ditolak | boleh |

Jumlah ditolak: Super Admin 10, Admin Operasional 13, Kasir 15 (total 38). Dashboard, Stok (saldo dan riwayat mutasi), dan menu Laporan boleh dibuka semua peran yang login.
