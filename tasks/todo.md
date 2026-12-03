# Daftar Tugas

Rincian dari `tasks/plan.md`. Kerjakan berurutan. Setiap tugas: `dotnet build` harus sukses sebelum lanjut.
Rujukan BR-xx, Txxx, WB-xx mengacu ke `docs/SPESIFIKASI_SISTEM.md`.

---

## Fase 0 – Persiapan

### Tugas 0.1: Nyalakan Docker & cek database
**Deskripsi:** Pastikan container `db-proyekakhir` berjalan dan database bisa diakses. Tidak membuat ulang container.
**Kriteria terima:**
- [x] `docker ps` menampilkan `db-proyekakhir` berstatus `Up`
- [x] `docker exec -it db-proyekakhir psql -U appuser -d proyekakhir -c "select 1"` berhasil
**Verifikasi:** output kedua perintah di atas.
**Dependensi:** –
**File:** –
**Ukuran:** XS

### Tugas 0.2: Git init + commit awal
**Deskripsi:** Mulai version control supaya setiap tahap bisa dikembalikan.
**Kriteria terima:**
- [x] `git init`, `dotnet new gitignore`
- [x] Commit "kondisi awal" tersimpan; `bin/` dan `obj/` tidak ikut
**Verifikasi:** `git log --oneline`, `git status` bersih.
**Dependensi:** –
**File:** `.gitignore`
**Ukuran:** XS
**Catatan:** `appsettings.json` masih berisi password lokal `1234`. Pilihan aman: kerjakan 0.4 dulu, baru commit.

### Tugas 0.3: Pasang EF Design + dotnet-ef
**Deskripsi:** Alat yang dibutuhkan untuk membuat migration.
**Kriteria terima:**
- [x] `Microsoft.EntityFrameworkCore.Design` versi 10.x ada di `ProyekAkhir.csproj`
- [x] `dotnet ef --version` menampilkan versi 10.x
**Verifikasi:** `dotnet build` sukses; `dotnet ef --version`.
**Dependensi:** –
**File:** `ProyekAkhir.csproj`
**Ukuran:** XS

### Tugas 0.4: Connection string ke user-secrets
**Deskripsi:** Password tidak lagi tersimpan di file yang ikut git.
**Kriteria terima:**
- [x] `dotnet user-secrets init` dan `ConnectionStrings:DefaultConnection` di-set lewat user-secrets
- [x] `appsettings.json` hanya berisi placeholder (tanpa password)
- [x] Aplikasi tetap membaca connection string (terbukti di 1.8)
**Verifikasi:** `dotnet user-secrets list` (jangan tempel output berisi password ke tempat lain); `dotnet build`.
**Dependensi:** 0.3 (opsional), sebaiknya sebelum commit 0.2
**File:** `ProyekAkhir.csproj` (UserSecretsId), `appsettings.json`
**Ukuran:** S

### Tugas 0.5: `Format.cs` + konstanta `Roles`
**Deskripsi:** Helper tampilan angka/tanggal id-ID dan konstanta nama role.
**Kriteria terima:**
- [x] `Roles.SuperAdmin`, `Roles.AdminOperasional`, `Roles.Kasir` bernilai snake_case
- [x] Helper format angka/tanggal sesuai bagian 2.2 dan konversi waktu ke `Asia/Jakarta`
**Verifikasi:** `dotnet build`.
**Dependensi:** –
**File:** `Helpers/Format.cs`, `Helpers/Roles.cs`
**Ukuran:** S

### Checkpoint 0
- [ ] Build sukses, commit tersimpan, tidak ada password di git
- [ ] Centang Fase 0 di spesifikasi bagian 8 + isi Log Progres (bagian 10)

---

## Fase 1 – Model, DbContext, migration

### Tugas 1.1: Enum + converter snake_case
**Deskripsi:** Enum untuk Role, KelompokMaterial, KategoriMaterial, SumberRaw, ArahMutasi, SumberTipe, JenisKeluar,
MetodeBayar, StatusApproval, StatusPiutang, JenisKas, plus satu `ValueConverter` generik enum ↔ teks snake_case.
**Kriteria terima:**
- [x] Semua nilai enum di bagian 5 tercakup
- [x] Converter mengubah `AdminOperasional` ↔ `"admin_operasional"`
**Verifikasi:** `dotnet build`.
**Dependensi:** –
**File:** `Models/Enums/*.cs` (11 enum), `Data/NamaSnakeCase.cs`, `Data/EnumSnakeCaseConverter.cs`
**Ukuran:** S

### Tugas 1.2: Entity master
**Deskripsi:** `User`, `Material`, `Customer`, `Supplier`, `Transporter`, `Target` dengan `[Table]` dan tipe sesuai bagian 5.
**Kriteria terima:**
- [x] Nama properti → snake_case cocok dengan kolom bagian 5
- [x] Tipe sesuai tabel tipe bagian 2.2 (`long`, `decimal`, `DateOnly`, ...)
**Verifikasi:** `dotnet build`.
**Dependensi:** 1.1
**File:** `Models/Entities/` (6 file)
**Ukuran:** M

### Tugas 1.3: Entity produksi & stok
**Deskripsi:** `ProduksiRaw`, `ProduksiTanah`, `TerimaRaw`, `TerimaRawDetail`, `PembentukanBase`, `PembentukanBaseDetail`, `MutasiStok`.
**Kriteria terima:**
- [x] Navigasi header ↔ detail ada
- [x] `MutasiStok.SumberId` tanpa FK
**Verifikasi:** `dotnet build`.
**Dependensi:** 1.2
**File:** `Models/Entities/` (7 file)
**Ukuran:** M

### Tugas 1.4: Entity timbangan & keuangan
**Deskripsi:** `Timbangan`, `JualMaterial`, `Piutang`, `AjuKas`, `LapKas`.
**Kriteria terima:**
- [x] Kolom dan nullable sesuai bagian 5
**Verifikasi:** `dotnet build`.
**Dependensi:** 1.2
**File:** `Models/Entities/` (5 file)
**Ukuran:** M

### Tugas 1.5: Konfigurasi `ApplicationDbContext`
**Deskripsi:** `DbSet` semua entity, `ToSnakeCase` untuk kolom, presisi decimal, converter enum, unique index,
index `mutasi_stok`, `DeleteBehavior.Restrict` (Cascade untuk detail).
**Kriteria terima:**
- [x] Semua UQ di bagian 5 terdaftar, termasuk komposit detail
- [x] Semua FK Restrict kecuali detail → header Cascade
- [x] `is_active` default `TRUE` di database (`HasDefaultValue(true)`), sesuai Lampiran B
- [x] Default status: `jual_material.status` dan `aju_kas.status` = `pending`, `piutang.status` = `belum_lunas` (Lampiran B)
- [x] Relasi 1-ke-0/1 (timbangan→jual_material, jual_material→piutang/lap_kas, aju_kas→lap_kas) terbaca benar di migration
- [x] Panjang varchar dan presisi decimal sudah ditulis sebagai atribut `[MaxLength]` / `[Precision]` di entity; cukup pastikan terbaca di migration
**Verifikasi:** `dotnet build`; `dotnet ef dbcontext script` (SQL dari model, tanpa database) menghasilkan 18 tabel sesuai Lampiran B.
**Dependensi:** 1.1–1.4
**File:** `Data/ApplicationDbContext.cs`
**Ukuran:** S

### Tugas 1.6: Audit di `SaveChangesAsync`
**Deskripsi:** Isi `created_at`/`created_by` saat tambah dan `updated_at`/`updated_by` saat ubah.
Id user dari claim `NameIdentifier` lewat `IHttpContextAccessor` (spesifikasi 2.2).
**Kriteria terima:**
- [x] Nilai waktu `DateTimeKind.Utc`
- [x] Tanpa user login (seed), `*_by` tidak membuat error
**Verifikasi:** `dotnet build`; uji InMemory di scratchpad (11 cek lulus: tambah, edit, tanpa login, piutang). `*_by` dari login sungguhan dibuktikan di Fase 2.
**Dependensi:** 1.5
**File:** `Data/ApplicationDbContext.cs`, `Program.cs` (`AddHttpContextAccessor`)
**Ukuran:** S

### Tugas 1.7: Seed material + Super Admin
**Deskripsi:** 10 material dan Super Admin lewat seeder saat startup (bukan `HasData`: id tetap di kolom identity membuat sequence PostgreSQL tidak naik sehingga insert berikutnya bentrok). Super Admin dibuat saat startup dari `Seed:SuperAdminEmail`/`Seed:SuperAdminPassword`
(user-secrets), di-hash dengan `PasswordHasher<User>`. Tidak membuat ganda jika sudah ada.
**Kriteria terima:**
- [x] Tidak ada email/password di kode
- [x] Seeder aman dijalankan berulang
**Verifikasi:** `dotnet build`; uji InMemory di scratchpad (13 cek lulus, termasuk dijalankan dua kali tanpa data ganda).
**Dependensi:** 1.5
**File:** `Data/SeedData.cs`, `Program.cs`
**Ukuran:** S

### Tugas 1.8: Migration `InitialSchemaTahap2` + verifikasi
**Deskripsi:** Bukti pertama aplikasi tersambung ke PostgreSQL.
**Kriteria terima:**
- [x] Urutan: `database update` dulu, baru `dotnet run` (seeder butuh tabel sudah ada)
- [x] Uji `IsActive = false` benar-benar tersimpan `false` (lanjutan dari 1.5)
- [x] `dotnet ef migrations add InitialSchemaTahap2` dan `dotnet ef database update` sukses
- [x] `\dt` menampilkan semua tabel bagian 5 + `__EFMigrationsHistory`
- [x] `\d` beberapa tabel (mis. `timbangan`, `jual_material`) cocok nama/tipe kolomnya
- [x] `materials` berisi 10 baris; `users` berisi 1 Super Admin setelah `dotnet run`
**Verifikasi:** perintah psql di spesifikasi Fase 1.
**Dependensi:** 0.1, 0.3, 0.4, 1.5–1.7
**File:** `Migrations/*`
**Ukuran:** S

### Checkpoint 1
- [x] Skema di psql = bagian 5 · build sukses · commit
- [x] Centang Fase 1 di spesifikasi + Log Progres
- [ ] Tinjau bersama sebelum lanjut

---

## Fase 2 – Autentikasi & pengguna

### Tugas 2.1: Cookie auth + filter global
**Kriteria terima:**
- [x] `UseAuthentication()` sebelum `UseAuthorization()`
- [x] Semua halaman wajib login kecuali Login (filter `AuthorizeFilter` global)
**Verifikasi:** `curl`: `/` dan `/Home/Privacy` → 302 ke `/Akun/Login?ReturnUrl=...`; `/Home/Error` dan file statis → 200.
**Dependensi:** Checkpoint 1
**File:** `Program.cs`, `Controllers/HomeController.cs` (`[AllowAnonymous]` pada Error)
**Ukuran:** S

### Tugas 2.2: Login / Logout / AksesDitolak
**Kriteria terima:**
- [x] Login dengan email + password
- [x] Akun nonaktif ditolak ("Akun Anda tidak aktif. Hubungi Super Admin.") — terbukti di 2.4
- [x] Email/password salah → "Email atau password tidak sesuai." (Lampiran A, T002); kosong/format salah → pesan validasi (T003, T004)
- [x] Email input di-trim + huruf kecil sebelum dicari (sama seperti seeder)
- [x] Claim NameIdentifier, Name, Email, Role tersimpan; ReturnUrl lokal saja
- [x] Logout menghapus cookie — terbukti di 2.3
- [x] `/Akun/AksesDitolak` menampilkan pesan persis di bagian 3
**Verifikasi:** `curl`: T002 (2 varian), T003, T004, T007 + ReturnUrl, ReturnUrl luar ditolak, POST tanpa antiforgery → 400.
**Dependensi:** 2.1
**File:** `Controllers/AkunController.cs`, `ViewModels/LoginViewModel.cs`, `Views/Akun/Login.cshtml`, `Views/Akun/AksesDitolak.cshtml`
**Ukuran:** M

### Tugas 2.3: `_Layout` menu per role + Dashboard kosong
**Kriteria terima:**
- [x] Tombol Logout (form POST + antiforgery); logout menghapus cookie
- [x] `AkunController.KeHalamanAwal()` diarahkan ke Dashboard; route bawaan `/` = Dashboard
- [x] Nama pengguna + badge role tampil; menu kosong saat belum login
- [x] Menu sesuai role — Pengguna hanya untuk Super Admin (terbukti dengan 3 akun di 2.4); item lain ditambahkan saat halamannya dibuat
- [x] TempData["Sukses"] / TempData["Error"] ditampilkan di `_Layout`
- [x] Setelah login diarahkan ke Dashboard
**Verifikasi:** `curl`: login → `/` (Dashboard Super Admin), nama + badge, Logout → /Akun/Login, /Dashboard sesudah logout → 302 ke Login. Menu per role dicek lagi di 2.4.
**Dependensi:** 2.2
**File:** `Views/Shared/_Layout.cshtml`, `Views/_ViewImports.cshtml`, `Helpers/Roles.cs` (`NamaTampilan`), `Controllers/DashboardController.cs`, `Views/Dashboard/Index.cshtml`, `Program.cs` (route)
**Ukuran:** S

### Tugas 2.4: Pengelolaan pengguna
**Kriteria terima:**
- [x] Uji login akun nonaktif ditolak (sisa dari 2.2)
- [x] Akun yang dinonaktifkan saat sedang login ikut keluar (validasi cookie terhadap `is_active`, mis. `OnValidatePrincipal`)
- [x] Index, Create, Edit (password opsional), Nonaktifkan; email unik
- [x] Hanya `super_admin`; role lain → AksesDitolak
**Verifikasi:** `curl` dengan 3 akun (Super Admin + admin.uji + kasir.uji): tambah/ubah/validasi, T005–T007, akses ditolak, nonaktif saat login → keluar, login nonaktif ditolak, aktifkan kembali, ubah role saat login → keluar, password kosong = tetap, password baru menggantikan lama. Bug form kosong (500) ditemukan dan diperbaiki.
**Dependensi:** 2.3
**File:** `Controllers/PenggunaController.cs`, `ViewModels/PenggunaFormViewModel.cs`, `Views/Pengguna/Index.cshtml`, `Views/Pengguna/Form.cshtml`, `Helpers/ValidasiSesi.cs`, `Helpers/Roles.cs`, `Program.cs`, `_Layout`
**Ukuran:** M

### Checkpoint 2
- [x] Perilaku T001–T007 tercapai · build · commit · centang spesifikasi + log
- [x] Mekanisme T011/T012 (role salah → /Akun/AksesDitolak) terbukti dengan halaman Pengguna; T008–T013 lengkap diuji saat halamannya dibuat (Fase 4–8)

---

## Fase 3 – Data master & target

### Tugas 3.1: CRUD Material (pola acuan)
**Kriteria terima:**
- [x] Index dengan pencarian, Create, Edit, Nonaktifkan/Aktifkan (tanpa hapus); kode unik (trim + huruf besar)
- [x] Material baru hanya kategori olahan/base, kelompok otomatis sub; Edit hanya nama
- [x] Material raw/tanah tidak bisa dinonaktifkan
- [x] Akses: super_admin + admin_operasional
**Verifikasi:** `curl`: daftar + cari + urutan enum, akses (kasir ditolak), validasi (kosong, kode ganda, kategori raw dipaksa, >20 karakter), RAW tidak bisa dinonaktifkan, tambah SP12 "Split 1-2" oleh admin.uji, ubah nama (kode/kategori paksa diabaikan), nonaktif → aktif. SP12 dibiarkan aktif (data uji disetujui Baim).
**Dependensi:** Checkpoint 2
**File:** `Controllers/MaterialController.cs`, `ViewModels/MaterialFormViewModel.cs`, `Views/Material/Index.cshtml`, `Views/Material/Form.cshtml`, `Helpers/Label.cs`, `_Layout` (dropdown Data Master)
**Ukuran:** M

### Tugas 3.2 / 3.3 / 3.4: CRUD Customer, Supplier, Transporter
Satu tugas per entity, menyalin pola 3.1. Kriteria sama dengan 3.1 (tanpa kode unik). View model bersama `ViewModels/MitraFormViewModel.cs` (Transporter tanpa alamat).
- [x] 3.2 Customer — `curl`: menu + akses (kasir ditolak), validasi (nama kosong/>150, telepon huruf/>20), tambah "CV Uji Bangun" (telepon spasi → NULL), ubah oleh admin.uji, cari telepon, nonaktif → aktif. Dibiarkan aktif.
- [x] 3.3 Supplier — disalin dari Customer (sed + diff baris per baris). `curl`: menu + akses, validasi, tambah "PT Uji Batu Supplier" oleh admin.uji (alamat spasi → NULL), ubah oleh SA, cari, nonaktif → aktif. Dibiarkan aktif.
- [x] 3.4 Transporter — disalin dari Customer tanpa alamat. `curl`: dropdown Data Master lengkap (4 item), akses, kolom/isian tanpa alamat, alamat dipaksa lewat POST diabaikan, tambah "CV Uji Angkut" oleh admin.uji, telepon dikosongkan → NULL, nonaktif → aktif. Dibiarkan aktif.
**Dependensi:** 3.1 · **Ukuran:** M masing-masing

### Tugas 3.5: CRUD Target + BR-27
**Kriteria terima:**
- [x] Rentang tanggal tumpang tindih ditolak dengan pesan jelas
- [x] `tanggal_selesai` ≥ `tanggal_mulai`; hanya super_admin
**Verifikasi:** `curl`: akses (hanya SA), validasi (kosong, 0, negatif, terlalu besar, selesai < mulai), BR-27 (bersinggungan di kedua batas, di dalam, mengapit → ditolak; bersebelahan → diterima; ubah dengan rentang sendiri → boleh), status Berjalan/Akan datang, created_by/updated_by = Super Admin (audit 1.6 terbukti dengan login), hapus lewat halaman konfirmasi. Target uji dihapus. **Bug ditemukan:** culture server en-ID membaca "5000.50" sebagai 500050 → diperbaiki dengan `UseRequestLocalization` InvariantCulture di `Program.cs`, diuji ulang + 15 halaman regresi.
**Dependensi:** 3.1
**File:** `Services/TargetService.cs`, `ViewModels/TargetFormViewModel.cs`, `Controllers/TargetController.cs`, `Views/Target/Index|Form|Delete.cshtml`, `Program.cs` (AddScoped + RequestLocalization), `_Layout`
**Ukuran:** M

### Checkpoint 3
- [x] Build · commit · centang spesifikasi + log

---

## Fase 4 – Inti stok

### Tugas 4.1: Kelas murni `TerimaRawValidator` + `MutasiBuilder`
**Deskripsi:** Tanpa EF/DB, agar bisa diuji whitebox (bagian 7).
**Kriteria terima:**
- [x] BR-06/BR-07 dan BR-08–BR-10 diterapkan, pesan error persis sesuai spesifikasi
- [x] Perbandingan tonase pada 2 desimal
**Verifikasi:** `dotnet build`; `dotnet test` di `~/Developer/CSharp/ProyekAkhir.Tests`: 18 lulus (WB-01, 02, 03, 06, 07, 08, 09 + 11 aturan pendukung BR-06, BR-08, BR-09).
**Dependensi:** Checkpoint 3
**File:** `Services/StokModel.cs` (BarisDetail, HasilMutasi, PembulatanTonase), `Services/TerimaRawValidator.cs`, `Services/PembentukanBaseValidator.cs`, `Services/MutasiBuilder.cs`; project test: `TerimaRawTests.cs`, `PembentukanBaseTests.cs`
**Ukuran:** S

### Tugas 4.2: `StokService`
**Kriteria terima:**
- [x] `TulisMutasi`, `HapusMutasi(sumberTipe, sumberId)`, `HitungSaldo(materialId?)`, `RiwayatMutasi(...)`
- [x] Saldo = Σ masuk − Σ keluar, tidak pernah memblokir (BR-32)
**Verifikasi:** `dotnet build`; `StokServiceTests` (7 test, InMemory): SumberId terisi, saldo masuk−keluar, material tanpa mutasi = 0, saldo negatif ditandai, hapus hanya milik transaksi, ubah = hapus + tulis ulang, riwayat saldo awal + berjalan. Query dijalankan read-only ke PostgreSQL: SQL `CASE WHEN arah = 'masuk'` benar. Total test 25 lulus.
**Dependensi:** 4.1
**File:** `Services/StokService.cs` (+ record SaldoMaterial, BarisRiwayat, RiwayatMutasi), `Services/MutasiBuilder.cs` (`Satu` jadi publik), `Program.cs`; test: `StokServiceTests.cs`
**Ukuran:** S

### Tugas 4.3: Halaman Stok (saldo, mutasi, saldo awal)
**Kriteria terima:**
- [x] Keputusan Baim 2026-10-21: paling banyak satu saldo awal per material (tambah/ubah/hapus)
- [x] Saldo dikelompokkan Main/Sub, badge "Saldo negatif – periksa kembali data"
- [x] Saldo awal hanya admin_operasional, `sumber_tipe = saldo_awal`
- [x] Riwayat mutasi per material dan periode
**Verifikasi:** `curl`: akses per role (Stok + Mutasi semua role, Saldo Awal hanya admin), Main/Sub Stok, riwayat default bulan berjalan, validasi (kosong, 0, material tidak ada, tanggal terbalik), tambah RAW 100.50 + BAY 20 (tersimpan masuk/saldo_awal/sumber_id NULL), ganda ditolak, ubah 120.25, saldo awal periode benar, hapus via konfirmasi → mutasi_stok kembali 0. Badge negatif diuji di unit test; terlihat di UI mulai 4.6.
**Dependensi:** 4.2
**File:** `Controllers/StokController.cs`, `ViewModels/SaldoAwalFormViewModel.cs`, `Views/Stok/Index|Mutasi|SaldoAwal|SaldoAwalForm|HapusSaldoAwal.cshtml`, `Services/StokService.cs` (saldo awal), `Helpers/Label.cs` (Sumber), `_Layout` (menu Stok)
**Ukuran:** M

### Tugas 4.4: Produksi Raw (BR-01–BR-04)
**Kriteria terima:**
- [x] Validasi tambang/supplier di server; total_jam & produktivitas dihitung server
- [x] Simpan/ubah/hapus menyesuaikan mutasi dalam satu DB transaction (BR-31)
**Verifikasi:** `ProduksiRawTests` (11 unit test; total 36 lulus). HTTP (skrip bash di scratchpad): akses hanya admin, T015 kosong, T016 jam terbalik, T018 negatif, tambang tanpa jam, supplier kosong/tidak ada → ditolak tanpa data; T014/T078 950.50 t 08:00–17:30 → 9,50 jam & 100,05 t/jam, mutasi masuk RAW, saldo 1.150,50 setelah T079 supplier 200 t (jam dibuang, produktivitas null) dan T017 tonase 0; filter sumber & tanggal; T019 ubah → produktivitas dihitung ulang, supplier→tambang, mutasi tetap 1 per data, updated_by terisi; T020 hapus via konfirmasi → saldo turun, akhirnya produksi_raw & mutasi_stok = 0.
**Dependensi:** 4.3
**File:** `Services/ProduksiRawValidator.cs`, `Services/ProduksiRawService.cs`, `ViewModels/ProduksiRawFormViewModel.cs`, `Controllers/ProduksiRawController.cs`, `Views/ProduksiRaw/Index|Form|Delete.cshtml`, `Helpers/Label.cs`, `Program.cs`, `_Layout` (dropdown Produksi); test: `ProduksiRawTests.cs`
**Ukuran:** M

### Tugas 4.5: Produksi Tanah (BR-05)
- [x] Tanggal + tonase wajib, tonase ≥ 0; simpan/ubah/hapus menyesuaikan mutasi TNH dalam satu DB transaction
**Verifikasi:** `ProduksiTanahTests` (2; total 38 lulus). HTTP: akses hanya admin, T065 kosong, T066 negatif (tambah & ubah), T064 350.25 t → mutasi masuk TNH, saldo TNH 350,25 (RAW tetap 0), tonase 0 diterima, filter tanggal, T067 ubah 400 t + tanggal → mutasi ikut berubah, updated_by terisi, T068 hapus via konfirmasi → saldo 0; akhirnya produksi_tanah & mutasi_stok = 0.
**File:** `Services/ProduksiTanahService.cs`, `ViewModels/ProduksiTanahFormViewModel.cs`, `Controllers/ProduksiTanahController.cs`, `Views/ProduksiTanah/Index|Form|Delete.cshtml`, `Program.cs`, `_Layout`; test: `ProduksiTanahTests.cs`
**Dependensi:** 4.4 (salin pola) · **Ukuran:** M

### Tugas 4.6: Terima Raw (BR-06, BR-07)
**Kriteria terima:**
- [x] Form baris dinamis + total berjalan (JS); validasi final di server lewat `TerimaRawValidator`
- [x] Mutasi: keluar Raw, masuk tiap olahan (via `MutasiBuilder`)
**Verifikasi:** HTTP: akses hanya admin; pilihan hanya material olahan aktif; T031 kosong, tanpa baris, T032 Raw negatif, T029/T030 total ≠ Raw (pesan persis), baris sebagian (pesan per nomor baris), material ganda/Raw dipaksa/tidak ada, tonase baris 0 → ditolak tanpa data; T028/T080 100 = BAY 60 + ABU 40 (+ baris kosong diabaikan) → RAW keluar 100, BAY/ABU masuk; tanpa stok Raw saldo RAW −100 tetap tersimpan + badge "Saldo negatif" (BR-32); ubah 120 = BAY 60 + SPL 60 (material sama tidak bentrok UQ), mutasi ditulis ulang; ubah tidak sama ditolak, detail tetap; form ubah menampilkan material & tonase tersimpan; hapus via konfirmasi → saldo kembali 0, terima_raw/detail/mutasi = 0. **Belum diuji otomatis:** JavaScript baris dinamis di browser (dicoba Baim).
**Dependensi:** 4.4
**File:** `Services/TerimaRawService.cs`, `ViewModels/TerimaRawFormViewModel.cs` (+ BarisDetailViewModel), `Controllers/TerimaRawController.cs`, `Views/TerimaRaw/Index|Detail|Form|Delete|_Ringkasan.cshtml`, `wwwroot/js/baris-dinamis.js`, `Services/TerimaRawValidator.cs` (konstanta pesan), `Program.cs`, `_Layout`
**Ukuran:** M

### Tugas 4.7: Pembentukan Base (BR-08–BR-10)
- [x] Produk akhir hanya material base; bahan Tanah/olahan, minimal satu Tanah + satu olahan, tanpa ganda, tonase > 0; jumlah bahan = tonase_hasil (pesan persis BR-10). Validasi final di server lewat `PembentukanBaseValidator`
- [x] Mutasi: keluar setiap bahan, masuk Base (via `MutasiBuilder`); simpan/ubah/hapus dalam satu DB transaction
**Verifikasi:** 38 unit test lulus (WB-08, WB-09). HTTP: akses hanya admin (SA & kasir → AksesDitolak), menu di dropdown Produksi; pilihan produk hanya BSA/BSB, bahan hanya Tanah + olahan aktif; T070 kosong, T071 jumlah ≠ hasil (pesan persis), T072 tanpa Tanah, tanpa olahan, produk BAY dipaksa, produk tidak ada + bahan Raw dipaksa + ganda + tonase 0, baris sebagian (pesan per nomor baris), hasil 0 → ditolak tanpa data; T069 BSA 100,50 = TNH 40,25 + BAY 60,25 (+ baris kosong diabaikan, keterangan di-trim) → TNH/BAY keluar, BSA masuk, halaman Stok TNH −40,25 / BAY −60,25 (badge negatif) / BSA 100,50; form ubah menampilkan data tersimpan; T073 ubah tidak sama ditolak, data tetap; ubah BSB 120 = TNH 50 + BAY 30 + ABU 40 (material sama tidak bentrok UQ), tanggal & mutasi ditulis ulang, updated_by terisi; hapus via konfirmasi → pembentukan_base/detail/mutasi = 0. Password 3 akun di-reset ke password lokal atas izin Baim (2026-10-25) karena terlupa. **Belum diuji otomatis:** JavaScript baris dinamis di browser.
**Dependensi:** 4.6 (pakai ulang JS baris dinamis)
**File:** `Services/PembentukanBaseService.cs`, `ViewModels/PembentukanBaseFormViewModel.cs`, `Controllers/PembentukanBaseController.cs`, `Views/PembentukanBase/Index|Detail|Form|Delete|_Ringkasan.cshtml`, `Services/PembentukanBaseValidator.cs` (konstanta pesan), `Program.cs`, `_Layout`
**Ukuran:** M

### Tugas 4.8: Nopol truk di Produksi Raw (keputusan Baim 2026-10-25, pertanyaan terbuka no. 7)
- [x] Kolom `produksi_raw.nopol` VARCHAR(20) NOT NULL lewat migration `TambahNopolProduksiRaw` (data lama terisi kosong, tidak ada data terhapus)
- [x] Nopol wajib untuk tambang maupun supplier, maks. 20 karakter, dirapikan `Helpers/Nopol.Rapikan` (dipakai ulang di Timbangan)
**Verifikasi:** 43 unit test lulus (+5 `NopolTests`). HTTP: isian tampil di form; tambang tanpa nopol, supplier nopol spasi, 21 karakter → ditolak tanpa data; " bm  1234 ab " tersimpan "BM 1234 AB", tampil di Index/Delete/form ubah; data lama tanpa nopol tidak bisa disimpan sebelum nopol diisi; ubah supplier → tambang dengan nopol baru; data uji dihapus.
**File:** `Models/Entities/ProduksiRaw.cs`, `Helpers/Nopol.cs`, `ViewModels/ProduksiRawFormViewModel.cs`, `Controllers/ProduksiRawController.cs`, `Views/ProduksiRaw/Form|Index|Delete.cshtml`, `Migrations/*_TambahNopolProduksiRaw.cs`; test: `NopolTests.cs`

### Checkpoint 4
- [x] T014–T020, T028–T032, T064–T073, T078–T081 tercapai (lihat verifikasi 4.4–4.7)
- [x] Buat 4–5 transaksi contoh, hitung manual, cocokkan dengan halaman Stok — 6 transaksi via HTTP (saldo awal RAW 500, Produksi Raw tambang 950,50 08:00–17:30 → 9,50 jam / 100,05 t/jam, Produksi Raw supplier 200, Produksi Tanah 350,25, Terima Raw 600 = BAY 300 + ABU 200 + SPL 100, Pembentukan Base BSA 250 = TNH 100 + BAY 150) → 11 material di halaman Stok cocok dengan hitungan manual dan SUM di database; riwayat mutasi RAW saldo berjalan benar
- [x] Build · centang spesifikasi + log
- [ ] Commit (dijalankan Baim) · tinjau bersama

---

## Fase 5 – Timbangan

### Tugas 5.1: `TiketValidator` + `TimbanganService`
**Kriteria terima:**
- [x] Nomor tiket di-trim + huruf besar, unik ("Nomor tiket sudah digunakan.") – BR-13; dicek di service (lewat `BolehDipakai`) dan unique index (pelanggaran 23505 → `SimpanAsync` mengembalikan false)
- [x] Netto dihitung server, tara ≤ gross – BR-12; customer wajib jika `jual` – BR-11
- [x] Mutasi keluar sebesar netto untuk ketiga jenis – BR-15
- [x] Kunci BR-14 (cek ada `jual_material`) sudah ditulis: `SudahDiprosesAsync`, ubah material/gross/tara/jenis ditolak, hapus melempar exception; diuji penuh setelah Fase 6
- [x] `TiketValidator.BolehDipakai` + test WB-04, WB-05 di project test
**Verifikasi:** `dotnet build` sukses; 56 unit test lulus (+13 `TimbanganTests`: WB-04, WB-05, normalisasi, BR-11 jual/keluar/UTM, BR-12 T023/T024/negatif, netto 2 desimal). Nopol tiket memakai `Helpers/Nopol.Rapikan` (4.8). Validasi master (material/customer/transporter aktif) di service; perilaku HTTP diuji di 5.2.
**Dependensi:** Checkpoint 4
**File:** `Services/TiketValidator.cs`, `Services/TimbanganService.cs`
**Ukuran:** S

### Tugas 5.2: Halaman Timbangan
**Kriteria terima:**
- [x] Tab Jual / Keluar / UTM + filter tanggal; netto tampil via JS
- [x] Tiket yang sudah diproses Kasir: form mengunci material/gross/tara/jenis, tombol Hapus disembunyikan, POST hapus ditolak (BR-14)
**Verifikasi:** HTTP: akses hanya admin (SA & kasir → AksesDitolak), menu Timbangan hanya untuk admin; T022 semua kosong (7 pesan), jual tanpa customer, T023 tara > gross, gross/tara negatif, material/customer/transporter tidak ada → ditolak tanpa data; T021/T082 jual " tk-001 " / " bm  1234 ab " → tersimpan TK-001 / BM 1234 AB, netto 30,50 − 10,25 = 20,25, mutasi keluar BAY 20,25 (saldo 150 → 129,75), keterangan di-trim, created_by terisi; T025/T074–T077 tiket ganda (persis, huruf kecil, spasi) → "Nomor tiket sudah digunakan."; T024 netto 0 diterima (keluar tanpa customer); UTM tanpa customer → SPL keluar 25; tab Semua/Jual/Keluar/UTM 3/1/1/1, periode lain kosong, Tambah dari tab UTM memilih UTM; T026 ubah dengan nomor sendiri → netto & mutasi ditulis ulang, updated_by terisi; ubah ke nomor tiket lain ditolak; ubah jenis + material (belum diproses) → mutasi pindah ke ABU; T027 hapus via konfirmasi → semua tiket & mutasi timbangan = 0, saldo kembali (BAY 150, ABU 200, SPL 100). **Belum diuji:** BR-14 dengan data `jual_material` nyata (Fase 6) dan JS netto di browser (dicoba Baim).
**Dependensi:** 5.1
**File:** `Controllers/TimbanganController.cs`, `ViewModels/TimbanganFormViewModel.cs`, `Views/Timbangan/*`
**Ukuran:** M

### Checkpoint 5
- [x] Build · centang spesifikasi + log
- [x] Commit · "tiket jual muncul di daftar tiket tersedia Kasir" terbukti di 6.2

---

## Fase 6 – Jual Material, approval, piutang

### Tugas 6.1: Generator nomor transaksi
**Kriteria terima:**
- [x] `JM-yyyyMMdd-NNNN` dan `AK-yyyyMMdd-NNNN`, urut per hari (tanggal Asia/Jakarta)
**Verifikasi:** `dotnet build` sukses; 61 unit test lulus (+5 `NomorTransaksiTests`: mulai 0001, lanjut dari nomor terbesar walau tidak urut, hari/prefix lain diabaikan, lewat 9999, akhiran bukan angka). Kelas murni `NomorTransaksi` + `NomorTransaksiService` (baca nomor hari ini dari DB). Nomor dibuat sekali saat transaksi baru, tidak berubah saat diubah. Bentrok dua pengguna bersamaan ditolak unique index → service pemanggil (6.2, 7.1) mengulang ambil nomor. Query DB diuji lewat HTTP di 6.2.
**Dependensi:** Checkpoint 5 · **File:** `Services/NomorTransaksiService.cs` · **Ukuran:** S

### Tugas 6.2: Tiket tersedia + buat Jual Material (BR-16–BR-18)
**Kriteria terima:**
- [x] Hanya tiket `jual` tanpa `jual_material`; data fisik read-only dari tiket
- [x] Total dihitung server; aturan tempo/jatuh tempo; status awal `pending`
**Verifikasi:** 72 unit test lulus (+11 `JualMaterialTests`). HTTP: Tiket Tersedia & Jual Material hanya kasir (admin & SA → AksesDitolak), menu Penjualan kasir; BR-16 daftar hanya TK-J1/TK-J2 (tiket keluar TK-K1 tidak muncul), Create untuk tiket keluar / tidak ada / sudah diproses → kembali ke Tiket Tersedia dengan pesan; T045 form hanya punya isian harga, metode, jatuh tempo — data tiket tampil read-only; T043 kosong, harga 0 / negatif, T044 tempo tanpa jatuh tempo → ditolak tanpa data; T042 cash 150.000 × 20,25 → JM-20261025-0001, total Rp 3.037.500,00, status pending, created_by kasir; gross/netto/material/customer/status dipaksa lewat POST diabaikan, jatuh tempo untuk cash dikosongkan; tempo 125.000,50 × 10 → JM-20261025-0002, Rp 1.250.005,00, jatuh tempo tersimpan; tab status Semua/Menunggu 2, Disetujui/Ditolak kosong; Detail lengkap; stok tidak berubah. **BR-14 kini teruji:** badge "Sudah diproses Kasir", form Timbangan mengunci material/gross/tara/jenis, ubah gross atau jenis jual→keluar ditolak, ubah nopol diterima, halaman & POST hapus ditolak. Data uji (TK-J1, TK-J2, TK-K1, 2 JM pending) dibiarkan untuk 6.3/6.4. **Belum diuji:** JS total & isian jatuh tempo di browser, bentrok nomor/tiket dua kasir bersamaan (ditangani kode, tidak disimulasikan).
**Dependensi:** 6.1
**File:** `Services/JualMaterialService.cs`, `Controllers/JualMaterialController.cs`, `Views/JualMaterial/*`
**Ukuran:** M

### Tugas 6.3: Ubah / hapus / ajukan ulang (BR-19)
- [x] Ubah/hapus hanya pending/rejected (`JualMaterialValidator.BolehDiubah`); GET/POST Edit & Delete untuk approved dialihkan ke Detail dengan pesan
- [x] Ubah rejected = ajukan ulang: status pending, `catatan_reject`, `approved_by`, `approved_at` dikosongkan; nomor & tiket tetap; total dihitung ulang dari netto terkini
- [x] Hapus: tiket kembali ke Tiket Tersedia, kunci BR-14 di Timbangan lepas
**Verifikasi:** 75 unit test lulus (+3 BR-19). HTTP (status pending): tombol Ubah/Hapus tampil; form ubah terisi data tersimpan; harga 0 ditolak; JM-0002 tempo → transfer 130.000 → total Rp 1.300.000, jatuh tempo dikosongkan, timbangan_id/nomor dipaksa lewat POST diabaikan, updated_at terisi; hapus JM-0001 via konfirmasi → TK-J1 kembali tersedia, tiket tetap ada; admin kini bisa ubah gross TK-J1 (32,50 → netto 22,25); proses ulang → JM-20261025-0003 total Rp 3.337.500 (nomor yang dihapus tidak dipakai ulang); id tidak ada → 404. tiket `jual` yang sudah diproses tidak bisa dihapus (BR-14, terbukti di 6.2). **Terbukti di 6.4:** T049–T051 (approved: tombol tidak tampil, GET/POST Edit & Delete dialihkan ke Detail dengan pesan, data tetap) dan ajukan ulang rejected (catatan tampil di form, simpan → pending, catatan/approved_by/approved_at kosong, total dihitung ulang).
**Dependensi:** 6.2 · **Ukuran:** S

### Tugas 6.4: Approval penjualan (BR-20, BR-21)
**Kriteria terima:**
- [x] Setujui: `lap_kas` debit (cash/transfer/deposito) atau `piutang` (tempo), dalam satu DB transaction
- [x] Tolak wajib catatan; stok & timbangan tidak berubah
- [x] Keputusan memakai update bersyarat `status = pending` (`ExecuteUpdateAsync`) → tidak bisa diputuskan dua kali; unique index `lap_kas`/`piutang.jual_material_id` sebagai pengaman kedua
**Verifikasi:** HTTP: Approval hanya SA (admin & kasir → AksesDitolak), menu Approval; T052 tab Menunggu berisi JM-0002 & JM-0003, detail punya Setujui/Tolak + keterangan dampak; T055/T056 tolak tanpa catatan / hanya spasi → "Catatan penolakan wajib diisi.", status tetap pending; tolak dengan catatan → rejected, catatan di-trim, approved_by = SA, approved_at terisi, lap_kas/piutang 0; T083 saldo & tiket identik sebelum/sesudah penolakan; T057 setujui/tolak ulang transaksi rejected & approved → "Transaksi ini sudah diputuskan sebelumnya.", tidak ada kas ganda, tombol keputusan hilang; T053 setujui cash JM-0003 → lap_kas debit Rp 3.337.500, tanggal hari ini (Jakarta), keterangan "Penjualan JM-20261025-0003", jual_material_id terisi, aju_kas_id NULL, created_by SA; versi tempo (T046–T048, T053–T054): TK-J3 BSA 30 t × 200.000 → JM-0004 tempo → setujui → piutang Rp 6.000.000, jatuh tempo 30/11/2026 disalin, belum_lunas, tanpa lap_kas; JM-0002 yang diajukan ulang (transfer 1.400.000) disetujui → lap_kas debit kedua; detail approved menampilkan kas masuk / piutang; tab akhir Menunggu 0 / Disetujui 3 / Ditolak 0; id tidak ada → 404; approval tidak mengubah stok (BSA turun hanya karena tiket TK-J3 baru).
**Dependensi:** 6.3
**File:** `Services/ApprovalService.cs`, `Controllers/ApprovalController.cs`, `Views/Approval/*`
**Ukuran:** M

### Tugas 6.5: Piutang (BR-22)
**Kriteria terima:**
- [x] Filter status, sorot jatuh tempo ≤ 7 hari, Tandai Lunas dengan `tanggal_lunas`
**Verifikasi:** 83 unit test lulus (+8 `PiutangTests`). HTTP: Piutang hanya kasir (admin & SA → AksesDitolak), menu di dropdown Penjualan; piutang uji dibuat lewat alur penuh (tiket → JM tempo → approval): JT 20/10 (lewat), 28/10 (3 hari), 30/11; tab Belum lunas urut jatuh tempo, baris merah "Lewat 5 hari", kuning "Segera, 3 hari lagi", 30/11 tanpa sorot; tanggal lunas kosong / besok ditolak; form default hari ini; lunas 24/10 → status lunas, updated_by kasir, updated_at terisi; tandai lunas ulang (GET & POST) → "Piutang ini sudah ditandai lunas.", tanggal tetap; lap_kas tidak bertambah (BR-22); tab Lunas & Semua benar; id tidak ada → 404. Tambahan (bukan spesifikasi): tanggal lunas tidak boleh melewati hari ini.
**Dependensi:** 6.4 · **Ukuran:** S

### Checkpoint 6
- [x] Build · centang spesifikasi + log — T042–T045, T049–T057, T083 dan versi tempo T046–T048, T053–T054 tercapai (lihat 6.2–6.4)
- [ ] Commit (dijalankan Baim)

---

## Fase 7 – Kas & aju kas

### Tugas 7.1: CRUD Aju Kas (BR-23)
- [x] Kasir: Index (tab status), Create, Edit, Delete (konfirmasi), Detail; nominal > 0; nomor `AK-yyyyMMdd-NNNN` (tanggal pembuatan, bukan tanggal isian) dengan ulang otomatis saat bentrok
- [x] Ubah/hapus hanya pending (`AjuKasValidator.BolehDiubah`); rejected **tidak** bisa diajukan ulang (berbeda dari Jual Material, mengikuti BR-23) — kasir membuat pengajuan baru
**Verifikasi:** 90 unit test lulus (+7 `AjuKasTests`). HTTP: hanya kasir (admin & SA → AksesDitolak), menu Kas → Aju Kas, tanggal default hari ini; T059 kosong (3 pesan), keterangan hanya spasi, T060 nominal 0 / negatif → ditolak tanpa data; T058 dua pengajuan → AK-20261025-0001 (Rp 2.500.000,50, keterangan di-trim) & -0002, status pending walau `Status` dipaksa, created_by kasir; tab Menunggu 2 / Disetujui 0 / Ditolak 0; ubah pending (nominal 0 ditolak, lalu valid; nomor dipaksa diabaikan, updated_at terisi); hapus via konfirmasi; lap_kas tidak berubah; id tidak ada → 404. **Terbukti di 7.2:** T061–T063 untuk approved & rejected (tombol tidak tampil, GET/POST Edit & Delete dialihkan ke Detail dengan pesan, data tetap).
**Dependensi:** Checkpoint 6 · **Ukuran:** M

### Tugas 7.2: Approval aju kas + refund (BR-24, BR-25)
**Kriteria terima:**
- [x] Setujui → `lap_kas` kredit; tolak wajib catatan
- [x] Refund hanya untuk `approved`, 0 < nominal_refund ≤ nominal, tanpa `lap_kas` baru
- [x] Approval aju kas di halaman Approval (navigasi Penjualan / Aju Kas dengan jumlah menunggu), update bersyarat `status = pending` seperti Jual Material
- [x] Tambahan (bukan spesifikasi): tanggal refund wajib dan tidak melewati hari ini; refund boleh dicatat ulang untuk koreksi
**Verifikasi:** 100 unit test lulus (+10 BR-25). HTTP: Approval Aju Kas hanya SA (kasir → AksesDitolak), navigasi "Aju Kas 2" menunggu, detail menampilkan dampak kredit; tolak tanpa catatan / spasi → "Catatan penolakan wajib diisi.", tolak dengan catatan → rejected (catatan di-trim, approved_by SA), lap_kas tidak berubah; setujui AK-0001 → approved, lap_kas kredit Rp 2.750.000 tanggal hari ini, keterangan "Aju kas AK-20261025-0001: Beli solar 200 liter", aju_kas_id terisi, jual_material_id NULL, created_by SA; putuskan ulang approved/rejected → "Transaksi ini sudah diputuskan sebelumnya.", tidak ada kredit ganda; T061–T063 approved & rejected terkunci; refund untuk pending/rejected ditolak; refund kosong, 0, > nominal (2.750.000,01), tanggal besok, bukan angka → ditolak; 250.000 → tersimpan; koreksi 300.000 per 24/10 dan refund = nominal penuh diterima; lap_kas tetap 3 baris (refund tanpa kas); detail menampilkan kas keluar & pengembalian; id tidak ada → 404.
**Dependensi:** 7.1 · **Ukuran:** S

### Tugas 7.3: Laporan kas + transaksi manual (BR-26)
**Kriteria terima:**
- [x] Saldo berjalan per tanggal; baris otomatis read-only; baris manual bisa CRUD
**Verifikasi:** 106 unit test lulus (+6 `KasTests`). HTTP: Laporan Kas hanya kasir (admin & SA → AksesDitolak), menu Kas → Laporan Kas / Aju Kas; Oktober awal: saldo awal 0, 3 baris otomatis dengan tautan JM/AK, saldo berjalan 3.337.500 → 4.737.500 → 1.987.500, tanpa tombol ubah/hapus; validasi manual (kosong 4 pesan, nominal 0, keterangan spasi) ditolak; tambah debit 5.000.000 per 1/10 (FK dipaksa lewat POST diabaikan, keterangan di-trim, created_by kasir) dan kredit 150.000 per 30/9 → kembali ke laporan bulan transaksi; Oktober: saldo awal −150.000 (dari September), saldo akhir 6.837.500 = −150.000 + 9.737.500 − 2.750.000; periode satu hari 25/10: saldo awal 4.850.000; ubah manual (nominal 0 ditolak, lalu 175.000); baris otomatis: GET/POST Edit & Delete dialihkan dengan "Transaksi kas dari Jual Material atau Aju Kas hanya dapat dilihat.", data tetap; hapus manual via konfirmasi (data uji dihapus) → saldo kembali 1.987.500; id tidak ada → 404.
**Dependensi:** 7.2 · **Ukuran:** M

### Checkpoint 7
- [x] T058–T063 · build · centang spesifikasi + log (lihat 7.1–7.3)
- [ ] Commit (dijalankan Baim)

---

## Fase 8 – Dashboard & laporan

### Tugas 8.1: Kartu dashboard (BR-28, BR-29, BR-33)
**Kriteria terima:**
- [x] Semua kartu di bagian 6; filter periode default bulan berjalan
- [x] Saldo memakai `StokService.HitungSaldo` (sama dengan halaman Stok, T084)
- [x] Keputusan: penjualan approved masuk periode menurut **tanggal tiket Timbangan**; capaian target memakai rentang target yang mencakup hari ini (bukan filter); piutang & menunggu approval = kondisi saat ini; tanggal filter terbalik ditukar
**Verifikasi:** 113 unit test lulus (+7 `DashboardTests`: persen capaian 1 desimal, target 0, produktivitas, tanpa jam → null). HTTP: dashboard 200 untuk ketiga role; kartu Oktober sama dengan query langsung DB — Raw tambang 950,50 t, produktivitas 100,05 t/jam (950,50 ÷ 9,50), supplier 200, Tanah 350,25, keluar 87,25 t (jual 82,25 / keluar 5 / UTM 0), penjualan Rp 12.737.500 / 82,25 t, kas debit Rp 4.737.500, piutang 2 / Rp 7.000.000, menunggu 0/0; T084 saldo 11 material di dashboard identik dengan halaman Stok; September → angka periode 0, piutang tetap; tanggal terbalik ditukar; target uji Okt 2.000 t (SA) → capaian 47,5% (950,50 dari 2.000), tetap 47,5% walau filter September, target uji dihapus; tautan "Lihat piutang" hanya kasir, "Periksa sekarang" hanya SA saat ada yang menunggu.
**Dependensi:** Checkpoint 7 · **Ukuran:** M

### Tugas 8.2: Grafik Chart.js (versi dipatok)
- [x] Chart.js **4.4.9** disimpan lokal `wwwroot/lib/chart.js/dist/chart.umd.js` (+ LICENSE.md, MIT) — tidak bergantung internet saat demo; tarball npm diverifikasi dengan hash SHA-512 resmi registry
- [x] 4 grafik bagian 6: Produksi Raw harian (bar bertumpuk tambang/supplier), penjualan disetujui harian (garis, Rp), saldo stok per material (bar, merah untuk negatif), material keluar per jenis (doughnut); data dari model yang sama dengan kartu, hari kosong diisi 0 (`DashboardService.IsiHarian`)
**Verifikasi:** 114 unit test lulus (+1 `IsiHarian`). HTTP: 4 canvas + script Chart.js tersaji (200, 206.670 byte, text/javascript). Script inline dijalankan di Node dengan `Chart` tiruan: periode 18–26/10 → Raw tambang 950,5 pada 20/10, supplier 200 pada 21/10, penjualan Rp 12.737.500 pada 25/10, saldo 11 material sama dengan kartu (BSB −20 berwarna merah), keluar 82,25 / 5 / 0; format sumbu Rp dan tooltip ton benar. **Belum dilihat di browser** (dicoba Baim).
**Dependensi:** 8.1 · **Ukuran:** S

### Tugas 8.3: Laporan operasional + ekspor CSV
**Kriteria terima:**
- [x] CSV UTF-8 dengan BOM, terbuka benar di Excel — pemisah koma, angka `1050.50` (titik desimal, tanpa ribuan), tanggal `yyyy-MM-dd`, teks dikutip RFC 4180, teks berawalan = + - @ diberi petik (cegah rumus). **Catatan:** Excel berbahasa Indonesia memakai `;` sebagai pemisah; jika Baim melihat satu kolom, ganti `CsvLaporan.Pemisah` ke ';'
- [x] Akses sesuai kelompok role (T013): `/Laporan/Operasional` `[Authorize(SA, admin_operasional)]`, kasir → AksesDitolak (termasuk URL CSV); menu Laporan & daftar sesuai role
- [x] `TabelLaporan` satu model untuk tabel dan CSV (isi pasti sama); 6 laporan: Produksi Raw, Produksi Tanah, Terima Raw (per hasil olahan), Pembentukan Base (per bahan), Timbangan (filter jenis keluar), Mutasi Stok (filter material); nama/filter tidak dikenal → 400
**Verifikasi:** 119 unit test lulus (+5 `CsvLaporanTests`: BOM, isi baris & kutip, cegah rumus). HTTP (Oktober): jumlah baris tabel = DB = CSV untuk keenam laporan (2/1/3/2/6/17), total di footer benar (Raw 1.150,50 & 9,50 jam; Timbangan gross 129,50 / tara 42,25 / netto 87,25; Mutasi masuk 2.850,75 / keluar 937,25); CSV `text/csv; charset=utf-8`, nama file `laporan-<Jenis>-<dari>-<sampai>.csv`, dibaca ulang dengan modul csv Python; filter Timbangan Keluar (1 baris, netto 5) & Mutasi BAY (3 baris) ikut ke CSV; September kosong; default 1/10–hari ini; tanggal terbalik ditukar; jenis tidak dikenal → 400. **Belum dibuka di Excel** (dicoba Baim). Data lama Produksi Raw (sebelum 4.8) nopolnya kosong.
**Dependensi:** 8.1 · **Ukuran:** M

### Tugas 8.4: Laporan penjualan & keuangan
- [x] `/Laporan/Keuangan` `[Authorize(SA, kasir)]`: Jual Material (periode tanggal tiket, filter status), Kas (saldo awal + saldo berjalan, sama dengan halaman Laporan Kas), Piutang (periode jatuh tempo, filter status), Aju Kas (filter status, termasuk refund); menu Laporan untuk semua role, daftar sesuai kelompok
**Verifikasi:** HTTP: admin → AksesDitolak (halaman & CSV), SA & kasir 200; daftar laporan admin 6/0, SA 6/4, kasir 0/4; Oktober tabel = DB = CSV (JM 5, Kas 4 termasuk saldo awal, Piutang 2, Aju Kas 2), BOM; total JM 82,25 t / Rp 12.737.500 (= dashboard), Kas debit 4.737.500 / kredit 2.750.000 / saldo akhir 1.987.500 (= halaman Laporan Kas), Piutang Rp 2.000.000, Aju Kas Rp 3.950.000 / refund 300.000; filter status JM Disetujui 5 / Menunggu 0, Aju Kas Ditolak 1 (ikut ke CSV), Piutang Belum lunas 1, Piutang November 1 (Rp 6.000.000); jenis/status tidak dikenal → 400; regresi operasional (filter jenis keluar tetap, filter status tidak muncul).
**Dependensi:** 8.3 · **Ukuran:** M

### Checkpoint 8
- [x] Build · centang spesifikasi + log — T013 (laporan per kelompok role) dan T084 (saldo dashboard = Stok) terbukti
- [ ] Commit (dijalankan Baim) · Baim cek grafik di browser dan CSV di Excel

---

## Fase 9 – Whitebox testing

### Tugas 9.1: Project xUnit + WB-01 s.d. WB-09
**Kriteria terima:**
- [x] Project di `~/Developer/CSharp/ProyekAkhir.Tests` (di luar folder project utama) — dimajukan ke 4.1
- [x] Satu test per jalur WB, nama jelas (mis. `WB01_TotalOlahanSamaDenganRaw_Valid`) — WB01–WB03, WB06, WB07 di `TerimaRawTests`; WB04, WB05 di `TimbanganTests`; WB08, WB09 di `PembentukanBaseTests`
- [x] `dotnet test` lulus; output disimpan ke `docs/hasil-whitebox.txt` (WB 9/9, seluruh 119/119, beserta lingkungan & commit)
- [x] Atas permintaan Baim: `docs/PENGUJIAN_WHITEBOX.md` siap salin ke Bab 4 — tujuan, unit yang diuji, lingkungan, tabel WB-01–WB-09 (data uji, harapan, hasil, status), nama method test, 110 test pendukung per kelas, cara menjalankan ulang, kesimpulan. Uraian jalur dicocokkan Baim dengan Tabel 3.27 di laporan (isi tabel itu tidak ada di repo)
**Dependensi:** 4.1, 5.1 · **Ukuran:** M

---

## Fase 10 – Perapihan

- [ ] 10.1 Uji manual alur lengkap per role (dijalankan Baim) — panduan siap: `docs/PANDUAN_UJI_MANUAL.md` (A login/akses 10 langkah, B Super Admin 13, C Admin 19, D Kasir 17, E alur demo lintas role 7; 🖥️ = hanya bisa dicek di browser: JS baris dinamis/netto/total/toggle isian, grafik, CSV di Excel)
- [x] 10.2 Rapikan tampilan (sisi kode) — penanda menu aktif (item + induk dropdown, JualMaterial dibedakan per action); hapus halaman template `Home/Index` & `Home/Privacy` (Inggris, tak terpakai); halaman Error berbahasa Indonesia tanpa teks developer; halaman status ramah 404/400/403 (`UseStatusCodePagesWithReExecute` → `Home/Status`). Tidak ada teks Inggris tersisa selain tombol "Login"
**Verifikasi:** HTTP: menu aktif benar di 11 halaman (mis. /Customer → Data Master + Customer, /JualMaterial/TiketTersedia → Penjualan + Tiket Tersedia); /Home/Index, /Home/Privacy, alamat ngawur (login & tamu), data tak ada → 404 "Halaman tidak ditemukan"; laporan jenis ngawur → 400 "Permintaan tidak valid"; /Home/Error tampil berbahasa Indonesia; regresi: redirect login, AksesDitolak, CSV, file statis tetap normal. **Tampilan visual belum dilihat** (masukan Baim lewat tangkapan layar)
- [x] 10.3 Data contoh demo sidang (seed terpisah, bisa dihapus) — `Data/DemoData.cs`, perintah `dotnet run -- demo isi` / `dotnet run -- demo hapus` (berhenti tanpa menyalakan web)
  - Keputusan Baim 2026-10-26: **ditambahkan** di atas data uji (tidak menghapus), periode **1 Sep – 25 Okt 2026**, mitra **fiktif** (5 customer, 2 supplier, 2 transporter)
  - Penanda: nomor tiket `DEMO-`, keterangan `[Demo]`, nama mitra di daftar; mitra dihapus hanya jika tak dipakai data lain
  - Transaksi stok lewat service aplikasi (ProduksiRaw/Tanah, TerimaRaw, PembentukanBase, Timbangan); keuangan dibuat dengan validator & helper yang sama; tiap langkah dijalankan **atas nama** akun sesuai role (created_by: admin = operasional, kasir = penjualan/kas/aju kas, SA = approval/target); created_at/approved_at/tanggal kas disesuaikan tanggal transaksi; Random seed tetap → hasil selalu sama
  - Isi: 47 hari kerja; 63 Produksi Raw (tambang harian + supplier Sel/Jum), 23 Tanah, 47 Terima Raw (6 olahan), 23 Pembentukan Base (BSA/BSB), 149 tiket (jual/keluar/UTM), 106 JM (96 disetujui → 78 kas + 18 piutang, 5 ditolak, 5 menunggu), 7 aju kas (5 disetujui, 3 refund, 1 ditolak, 1 menunggu), 4 kas manual, target Sep 10.000 t & Okt 11.000 t
**Verifikasi:** cadangan `pg_dump` dibuat sebelum mengubah data; saldo total = saldo sebelum + saldo demo untuk 11 material; 0 JM tidak konsisten (approved tanpa kas/piutang atau sebaliknya), nomor JM = tanggal tiket, total = netto × harga; `demo isi` kedua ditolak; `demo hapus` → jumlah baris 16 tabel & saldo stok **identik** dengan sebelum demo (diff kosong); isi ulang menghasilkan data identik; perintah tak dikenal diberi pesan. Aplikasi: dashboard Okt capaian 88,1%, 6 menunggu approval, grafik 56 hari, tidak ada saldo negatif, 8 piutang lewat jatuh tempo tersorot, laporan Kas Sep–Okt 91 baris.

---

## Fase 11 – Penyesuaian draf 23 (2026-10-27)

> Catatan 2026-10-29: bagian Batu Kotor `non_stok` (BR-34, T085, grafik dan rincian Batu Kotor) **dibatalkan** oleh Tugas 12.8 — Batu Kotor = Raw. Centang di bawah adalah riwayat.

Latar: Laporan Akhir PA diperbarui ke draf 23. Rujukan aturan: spesifikasi bagian 1.1, 3, BR-15, BR-32, **BR-34**, bagian 7 (T085). Jangan ubah kolom tabel; nilai enum baru disimpan di kolom varchar yang sudah ada.

### Tugas 11.1: Data master hanya Super Admin (F-02, Tabel 3.12)
**Kriteria terima:**
- [x] `MaterialController`, `CustomerController`, `SupplierController`, `TransporterController` → `[Authorize(Roles = Roles.SuperAdmin)]`
- [x] Menu Data Master di `_Layout` hanya tampil untuk super_admin
- [x] Dropdown master di form transaksi admin (Produksi Raw, Timbangan, dll.) tetap terisi (hanya halaman kelola yang dibatasi)
**Verifikasi:** HTTP (salinan uji di port 5299 agar tidak bentrok dengan aplikasi Baim di 5215): admin_operasional ke /Material, /Customer, /Supplier, /Transporter, /Material/Create, /Customer/Edit/1 → AksesDitolak; SA 200; menu Data Master tidak tampil untuk admin, tampil untuk SA; form Timbangan admin tetap memuat customer & material, form Produksi Raw tetap memuat supplier.
**Dependensi:** – · **File:** 4 controller master, `Views/Shared/_Layout.cshtml` · **Ukuran:** XS

### Tugas 11.2: Material Batu Kotor (`non_stok`)
**Kriteria terima:**
- [x] `KelompokMaterial.NonStok` → `non_stok`, `KategoriMaterial.BatuKotor` → `batu_kotor` (converter snake_case yang sudah ada)
- [x] `dotnet ef migrations add` hanya jika model berubah; jika migration kosong, jangan ditambahkan (hapus dengan `migrations remove`) — migration uji `CekEnumDraf23` ber-`Up()` kosong → dihapus; snapshot dikembalikan ke versi commit; `has-pending-model-changes`: tidak ada perubahan (kolom varchar(20) tanpa check constraint)
- [x] Seeder startup menambah BTK "Batu Kotor" (non_stok, batu_kotor) bila belum ada; tidak mengubah data lain
- [x] `MaterialController`: BTK dikunci seperti Raw/Tanah (tidak bisa ubah kategori/kelompok, tidak bisa dinonaktifkan); material baru tetap hanya olahan/base — `MaterialController.Dikunci(kategori)` dipakai controller & view
- [x] Tampilan kelompok "Non-stok" di daftar material (`Label.Kelompok`, `Label.Kategori` "Batu Kotor")
**Verifikasi:** psql: `BTK|Batu Kotor|non_stok|batu_kotor|true`; aplikasi dinyalakan 2× → tetap 1 BTK; halaman Material (SA): BTK di kelompok Non-stok tanpa tombol Nonaktifkan; POST paksa UbahStatus → "Material BTK tidak dapat dinonaktifkan.", is_active tetap true; form ubah BTK kategori read-only; pilihan kategori material baru tetap Olahan/Base. **Sementara (sampai 11.3/11.4):** BTK sudah muncul di pilihan material Timbangan dan masih akan membuat mutasi; saldo BTK (0) masih ikut di tabel/grafik saldo dashboard.
**Dependensi:** – · **Ukuran:** S

### Tugas 11.3: Timbangan Batu Kotor tanpa mutasi (BR-15, BR-34)
**Kriteria terima:**
- [x] Simpan tiket BTK (jenis `jual`, `keluar`, atau `utm`) → tidak ada baris `mutasi_stok`
- [x] Ubah material tiket stok → BTK: mutasi lama dihapus; BTK → stok: mutasi keluar dibuat; semuanya dalam satu DB transaction (BR-31) — memakai alur hapus-lalu-tulis-ulang `TimbanganService.SimpanAsync` yang sudah ada
- [x] Hapus tiket BTK berjalan normal (BR-14 tetap: tiket yang sudah punya jual_material tidak bisa dihapus)
- [x] Tiket BTK jenis `jual` tampil di Tiket Tersedia Kasir dan bisa diproses sampai approval (kas atau piutang)
- [x] Logika "material ini membuat mutasi atau tidak" dibuat di kelas murni agar bisa diuji — `MutasiBuilder.UntukTimbangan(tanggal, materialId, kelompok, netto)`
**Verifikasi:** 123 unit test lulus (+4 `BatuKotorTests`: Main/Sub keluar sebesar netto, T085 non_stok tanpa mutasi, netto 0). HTTP (port 5299): BTK ada di pilihan material Timbangan; tiket UJI-BTK-J/K/U (jual/keluar/UTM, netto 18,40) → 0 mutasi, saldo 13 material identik; tiket K BTK→BAY → 1 mutasi (BAY keluar 18,40), BAY→BTK → 0 mutasi, saldo kembali identik; UJI-BTK-J tampil di Tiket Tersedia → JM-20261027-0001 cash 60.000 × 18,40 = Rp 1.104.000 → disetujui SA → lap_kas debit, saldo tetap; BR-14: ganti material tiket yang sudah diproses ditolak, hapus ditolak; tiket K & U (belum diproses) terhapus. **Data uji tersisa:** UJI-BTK-J + JM-20261027-0001 (disetujui) + kas Rp 1.104.000 — bisa jadi contoh Batu Kotor saat demo.
**Dependensi:** 11.2 · **Ukuran:** S

### Tugas 11.4: `non_stok` dilarang di modul stok, disembunyikan dari Stok (BR-32, BR-34)
**Kriteria terima:**
- [x] Terima Raw (detail hanya olahan) dan Pembentukan Base (bahan olahan/Tanah) menolak BTK — pastikan dropdown dan validasi server (sudah tertolak oleh filter kategori & validator BR-06/BR-08/BR-09 yang ada; tidak perlu kode baru)
- [x] Saldo awal menolak material non_stok — pesan "Batu Kotor tidak termasuk stok sehingga tidak memiliki saldo awal."
- [x] `StokService.HitungSaldo`, halaman Stok, grafik saldo dashboard, laporan Mutasi Stok hanya material main/sub — filter `Kelompok != NonStok` di `HitungSaldoAsync`, pilihan material `StokController` (Riwayat Mutasi & Saldo Awal) dan laporan Mutasi Stok
**Verifikasi:** 124 unit test lulus (+1 `BR32_HitungSaldo_BatuKotorNonStokTidakIkut`). HTTP (port 5299): BTK tidak ada di halaman Stok, tabel & grafik saldo dashboard (12 material), pilihan Riwayat Mutasi, Saldo Awal, laporan Mutasi Stok, Terima Raw, Pembentukan Base; BTK tetap ada di halaman Material dan pilihan Timbangan; T084 12 material dashboard = Stok; POST paksa BTK → Saldo Awal, Terima Raw ("Hasil olahan harus material berkategori olahan."), Pembentukan Base sebagai bahan ("Bahan hanya boleh material Tanah atau material olahan.") dan sebagai produk ("Produk akhir harus Base A atau Base B.") ditolak; mutasi BTK tetap 0.
**Dependensi:** 11.2 · **Ukuran:** S

### Tugas 11.5: Dashboard & laporan memisahkan Batu Kotor
**Kriteria terima:**
- [x] Kartu penjualan approved dipisah: material stok vs Batu Kotor (ton dan rupiah); total tetap bisa dilihat — `RingkasanDashboard.PenjualanStok` / `PenjualanBatuKotor` (`PenjualanDashboard(Ton, Rupiah)`), total = jumlah keduanya
- [x] Kartu tonase keluar per jenis tetap menghitung semua tiket (termasuk BTK)
- [x] Laporan Jual Material: filter kelompok Semua / Material stok / Batu Kotor, ikut ke CSV — enum `KelompokPenjualan`, kolom baru "Kelompok", judul memuat filter (mis. "Jual Material (Batu Kotor, Disetujui)")
**Verifikasi:** 124 unit test lulus. HTTP (port 5299, Oktober): kartu = DB — total Rp 123.691.770 / 929,97 t = material stok Rp 122.587.770 / 911,57 t + Batu Kotor Rp 1.104.000 / 18,40 t; keluar per jenis jual 1.097,98 (termasuk BTK) / keluar 190,12 / UTM 208,18; laporan Jual Material Semua / Material stok / Batu Kotor = 52 / 51 / 1 baris (tabel = DB = CSV), kolom Kelompok di CSV sesuai filter, filter terpilih tetap terpilih, gabungan Batu Kotor + Disetujui 1 baris; filter kelompok tidak muncul di Kas & Aju Kas; kelompok tak dikenal → 400. Grafik penjualan harian tetap total (tidak dipisah).
**Dependensi:** 11.3 · **Ukuran:** S

### Tugas 11.6: Test, panduan, demo
**Kriteria terima:**
- [x] Unit test BR-34/T085 (tiket non_stok → tanpa mutasi; ganti material stok ↔ non_stok) + seluruh test lama lulus (WB-01 s.d. WB-09 tidak berubah) — `BatuKotorTests` (4), `StokServiceTests` +1, `DashboardTests` +2; ganti material stok ↔ non_stok diuji lewat HTTP di 11.3 (logika ada di service EF)
- [x] `docs/hasil-whitebox.txt` diperbarui bila jumlah test berubah — WB 9/9, seluruh 126/126; `docs/PENGUJIAN_WHITEBOX.md` ikut diperbarui (tabel pendukung, total 126, tanggal 27/10)
- [x] `docs/PANDUAN_UJI_MANUAL.md`: langkah admin membuka Data Master kini → AksesDitolak; tambah langkah Batu Kotor (timbang, cek saldo tidak berubah, proses jual) — A5, A7a, B2, B4/B4a/B4b, B14, B15, bagian baru **E. Batu Kotor** (E1–E11); alur lintas role menjadi F
- [x] Data demo (opsional, tanya Baim): beberapa tiket BTK — **Baim setuju (27/10)**: Rabu & Sabtu 1–2 tiket `DEMO-yyMMdd-B{n}`, jual 80% (70% ke customer "Umum"), keluar 10%, UTM 10%, Rp 60.000/ton; pengacak terpisah (`_acakBtk`) → data demo lama tetap identik
**Verifikasi:** 126 unit test lulus. Data demo diuji di salinan database `proyekakhir_uji` (database utama Baim tidak disentuh, lalu salinan dihapus): demo hapus + isi → 7 kelompok data demo lama (timbangan, JM, Produksi Raw, Terima Raw, Pembentukan Base, aju kas, saldo mutasi) **identik** (md5) dengan versi sebelumnya; 21 tiket BTK (19 jual, 2 UTM, 11 ke "Umum") dengan 0 mutasi; JM BTK 16 disetujui (15 kas + 1 piutang), 2 menunggu, 1 ditolak; `demo hapus` membersihkan BTK dan "Umum", tiket BTK non-demo tetap. **Database utama belum diisi BTK demo** — Baim menjalankan `demo hapus` lalu `demo isi` bila mau.
**Dependensi:** 11.1–11.5 · **Ukuran:** S

### Tugas 11.7: Kartu saldo per material di dashboard (keputusan Baim 2026-10-27)
**Deskripsi:** Tabel "Saldo stok saat ini" di dashboard diganti kartu: satu kartu per material main/sub, supaya pimpinan langsung melihat stok setiap jenis batu.
**Kriteria terima:**
- [x] Kartu dibentuk dari hasil `StokService.HitungSaldoAsync()` (tetap sumber yang sama, BR-33/T084); **tidak ada daftar material yang ditulis tetap di kode** — disaring & diurutkan kelas murni `DashboardService.SaldoTampil(...)`
- [x] Dua kelompok berjudul "Main Stok" dan "Sub Stok"; urutan mengikuti kategori lalu nama
- [x] Isi kartu: nama + kode material, saldo (ton, format id-ID), badge "Negatif" dan warna merah bila saldo < 0 (BR-32)
- [x] Material nonaktif dengan saldo 0 disembunyikan; nonaktif dengan saldo ≠ 0 tetap tampil dengan label "Nonaktif"
- [x] BTK (non_stok) tidak pernah muncul
- [x] Responsif (Bootstrap grid `row-cols-2 row-cols-md-3 row-cols-lg-4`); tautan "Halaman Stok" tetap ada
- [x] Grafik "Saldo stok per material" tetap ada dan angkanya sama dengan kartu (grafik memakai daftar `SaldoTampil` yang sama)
**Verifikasi:** tambah material olahan baru lewat Data Master (SA) → kartu baru muncul dengan saldo 0 tanpa ubah kode, lalu catat Terima Raw dengan material itu → saldo kartu berubah; angka setiap kartu = halaman Stok; material uji dinonaktifkan/dirapikan setelah dicek.
**Hasil:** unit test `SaldoTampil_UrutMainLaluSub_KategoriLaluNama_NonaktifNolDisembunyikan`. HTTP (port 5299): 12 kartu [Main Stok] RAW, TNH · [Sub Stok] BAY, ABU, BRJ, KLS, RHL, SPL, SP12, SP21, BSA, BSB; setiap kartu = halaman Stok; grafik saldo = kartu (urutan & isi); BTK tidak muncul; tabel lama hilang; tautan Halaman Stok ada. SA tambah olahan UJK → kartu UJK 0,00 + ada di grafik tanpa ubah kode; Terima Raw 10 t → kartu UJK 10,00 = Stok; dirapikan: Terima Raw uji dihapus (mutasi UJK 0), UJK dinonaktifkan → kartu disembunyikan. **Sisa:** material UJK "Uji Kartu" nonaktif tetap ada (master tidak bisa dihapus).
**Dependensi:** 11.4 · **File:** `Views/Dashboard/Index.cshtml`, `Services/DashboardService.cs` · **Ukuran:** S

### Tugas 11.8: Grafik Batu Kotor harian (keputusan Baim 2026-10-27)
**Deskripsi:** Batu Kotor tidak punya saldo (hanya dicatat sisi keluar), jadi yang dipantau adalah tonase keluarnya per hari.
**Kriteria terima:**
- [x] Grafik batang bertumpuk Chart.js: sumbu x tanggal periode filter (hari kosong = 0, pakai `DashboardService.IsiHarian`), dataset jual / keluar / UTM, satuan ton — `HarianDashboard` + `BatuKotorJual/Keluar/Utm` (default 0), parameter opsional `batuKotor` di `IsiHarian`
- [x] Sumber: tiket Timbangan dengan material berkelompok `non_stok` pada periode filter
- [x] Judul "Batu Kotor keluar per hari (ton)"; jika tidak ada data, tetap tampil dengan nilai 0
- [x] Total grafik = total tonase Batu Kotor pada laporan Timbangan dengan periode yang sama
**Verifikasi:** unit test agregasi harian (jika ditaruh di kelas murni); HTTP: angka grafik = query langsung DB.
**Hasil:** 126 unit test lulus (+2 dashboard: `SaldoTampil_…`, `IsiHarian_BatuKotorPerJenis_HariKosongNol`). HTTP (port 5299): Oktober 31 titik dan Sep–Okt 61 titik, total grafik 18,40 t = DB = laporan Timbangan (baris BTK); Agustus 31 titik semua nol; judul tampil. Warna jenis sama dengan donat (jual hijau, keluar abu, UTM oranye). **Visual belum dilihat di browser.**
**Dependensi:** 11.3, 11.5 · **Ukuran:** S

### Checkpoint 11
- [x] Build · semua test lulus · centang Fase 11 di spesifikasi + log progres — T085 tercapai, admin → AksesDitolak di master, T084 tetap, 126 test lulus
- [ ] Commit (dijalankan Baim)


## Fase 12 – Perbaikan hasil uji manual Baim (2026-10-27)

Catatan uji manual Baim (role Super Admin dan Admin Operasional). Keputusan Baim 27/10: ekspor diganti **Excel .xlsx**; nomor tiket Timbangan **otomatis dan tidak bisa diubah**; gross/tara/netto di **Produksi Raw dan Produksi Tanah**; Terima Raw membingungkan karena tulisan "selisih".

### Tugas 12.1: Pemisah ribuan pada isian rupiah
**Kriteria terima:**
- [x] Isian Harga per ton (Jual Material), Nominal (Kas, Aju Kas), dan Nominal pengembalian (Aju Kas) menampilkan titik ribuan saat diketik (contoh `1.250.000`) — atribut `data-rupiah`, skrip di `wwwroot/js/site.js`; koma = desimal (maks. 2 angka)
- [x] Nilai yang dikirim ke server tetap angka biasa, jadi validasi server tidak berubah — isian asli menjadi `hidden` dan tetap bernama sama
- [x] Tanpa JavaScript, isian tetap bisa dipakai
**Hasil:** jsdom: `1250000` → tampil `1.250.000` kirim `1250000`; `1.250.000,5` → kirim `1250000.5`; `00075000` → `75.000`; huruf diabaikan; nilai awal dari server `1500.50` → `1.500,50`. HTTP (port 5299): keempat halaman memuat `data-rupiah`; halaman Ubah JM-240 dijalankan di jsdom → awal `185.000`, ketik `200.000` → total Rp 4.540.000,00 (netto 22,70 t). **Belum dilihat di browser asli.**
**Ukuran:** S

### Tugas 12.2: Petunjuk Terima Raw yang jelas
**Kriteria terima:**
- [x] Tulisan "Selisih" diganti "Belum dibagi X ton" / "Kelebihan X ton" / "Sudah sesuai" — teks diatur `data-teks-kurang`/`data-teks-lebih` di `wwwroot/js/baris-dinamis.js`; form kosong tanpa badge
- [x] Ada petunjuk singkat di form: jumlah Raw harus habis dibagi ke hasil olahan (dengan contoh angka)
- [x] Berlaku juga di Pembentukan Base (memakai skrip yang sama) — "Bahan kurang X ton" / "Bahan lebih X ton"
**Hasil:** halaman asli (port 5299) dijalankan di jsdom: Raw 100 → "Belum dibagi 100,00 ton"; +60 → "Belum dibagi 40,00 ton"; +45,5 → "Kelebihan 5,50 ton"; 40 → "Sudah sesuai" (hijau). Base sama dengan teks "Bahan kurang/lebih". Validasi server tidak berubah. Panduan uji C6/C8 disesuaikan. **Belum dilihat di browser asli.**
**Ukuran:** XS

### Tugas 12.3: Kolom pencarian di Laporan, Stok, Approval
**Kriteria terima:**
- [x] Laporan: isian "Cari" menyaring baris yang memuat kata kunci (semua kolom teks); hasil ekspor ikut tersaring — kelas murni `SaringLaporan.Cari`; sel teks dan tanggal (dd/MM/yyyy) dicari, angka tidak; total dihitung ulang, kolom `Dijumlah: false` (Raw diolah, Tonase hasil Base, Saldo Kas) dikosongkan saat mencari
- [x] Stok: cari kode/nama material — juga kategori
- [x] Approval: cari nomor transaksi, customer, material, atau keterangan — Penjualan: no. transaksi, no. tiket, customer, material, metode, pengaju; Aju Kas: no. pengajuan, keperluan, pengaju; kata kunci terbawa saat pindah tab
**Hasil:** helper `Helpers/Cari.cs` (setiap kata harus muncul, tanpa beda huruf besar/kecil). 136 unit test lulus (+10 `CariTests`). HTTP (port 5299), periode Sep–Okt: Timbangan `btk` 180 → 22 baris, total netto 425,47 = DB; Terima Raw `base ayakan` 285 → 48, total Raw diolah kosong; Jual Material `umum` 132 → 11; Kas `JM-2026` 108 → 96; CSV = jumlah baris layar; tak cocok → "Tidak ada data yang cocok dengan pencarian."; Stok `split` → SP12 SP21 SPL, `olahan` → 9, kasir `tanah` → TNH, tak cocok → pesan di Main & Sub; Approval disetujui 118 → `umum` 9, Aju Kas 6 → `solar` 3; admin tetap AksesDitolak. Panduan uji B16–B20. **Belum dilihat di browser asli.**
**Ukuran:** S

### Tugas 12.4: Ekspor Excel .xlsx menggantikan CSV
**Kriteria terima:**
- [x] Paket ClosedXML; tombol "Ekspor Excel" di semua laporan operasional, penjualan, dan keuangan — ClosedXML 0.105.1 (tanpa kerentanan menurut `dotnet list package --vulnerable`); parameter `excel=true`, file `laporan-{Jenis}-{dari}-{sampai}.xlsx`; `CsvLaporan` dihapus
- [x] Judul dan periode di atas tabel, header tebal, lebar kolom pas, angka format ribuan `#,##0.00`, tanggal `dd/MM/yyyy`, baris total tebal — kelas murni `Services/ExcelLaporan.cs`; baris 1 judul, 2 perusahaan, 3 periode (+ kata kunci cari), 5 header (latar biru muda, filter, dibekukan), garis tipis, lebar 10–50, cetak landscape 1 halaman lebar
- [x] Isi sama dengan tabel di layar (satu `TabelLaporan`); teks berawalan `= + - @` tetap aman — teks selalu sel teks (tidak pernah rumus)
- [x] Unit test `CsvLaporanTests` diganti test ekspor Excel — `ExcelLaporanTests` (5)
**Hasil:** 136 unit test lulus. HTTP (port 5299) Sep–Okt: ke-10 laporan + Timbangan cari `btk` diunduh, dibaca dengan openpyxl (pustaka berbeda): jumlah baris = layar (67, 25, 285, 50, 180, 659, 132, 108, 16, 10, 22), **0 sel beda** dari tabel layar, total sama; tipe `application/vnd.openxmlformats-officedocument.spreadsheetml.sheet`; admin → Excel keuangan dan kasir → Excel operasional tetap AksesDitolak. Spesifikasi bagian 7 & 9, panduan C19/D16/E11, CLAUDE.md disesuaikan. **Belum dibuka di Excel asli.**
**Ukuran:** M

### Tugas 12.5: Nomor tiket Timbangan otomatis
**Kriteria terima:**
- [x] Nomor tiket diisi sistem: angka urut 4 digit (`0001`, `0002`, …); tidak dipakai ulang setelah dihapus — **diubah:** dimulai dari 0001 (bukan lanjut dari angka terbesar, karena di database ada tiket uji manual `123456` dan `6436`), nomor yang sudah dipakai tiket lama dilewati. Sumber angka: sequence PostgreSQL `nomor_tiket_seq` (migration `TambahUrutanNomorTiket`, hanya `CREATE SEQUENCE`)
- [x] Admin tidak bisa mengetik/mengubah nomor tiket (ditampilkan read-only); nomor bentrok saat simpan bersamaan diulang otomatis — isian tanpa `name`, `Salin` tidak menyalin nomor; sequence membuat simpan bersamaan tidak bentrok
- [x] BR-13 (unik) tetap berlaku; tiket lama dan data demo tidak berubah — `TiketValidator.BolehDipakai` (WB-04/05) dipakai saat memilih nomor; unique index tetap
- [x] Spesifikasi BR-11/BR-13 disesuaikan (dilaporkan ke Baim untuk laporan) — juga bagian 5 (`nomor_tiket`), panduan C16/C16a/C16b, CLAUDE.md (daftar migration)
**Hasil:** 141 unit test lulus (+5: `NomorOtomatis_EmpatDigit` ×4, `NomorOtomatis_BentrokTiketLama_TidakBolehDipakai`). Migration diuji di salinan `proyekakhir_uji` (database utama tidak disentuh, salinan dihapus). HTTP (port 5299 → salinan): form tambah "Otomatis saat disimpan" tanpa `name`; kirim `NomorTiket=HACK-99` → tersimpan **0001**; berikutnya 0002; tiket manual lama `0004` disisipkan → 0003 lalu **0005** (0004 dilewati); hapus 0005 → tiket baru **0006**; tara > gross ditolak tanpa memakai nomor; ubah 0001 dengan `NomorTiket=XXX` → tetap 0001, gagal validasi tetap menampilkan 0001; **6 simpan bersamaan** → semua 302, 9 tiket 9 nomor berbeda, setiap tiket punya mutasi keluar. **Database utama belum dimigrasi — Baim menjalankan `dotnet ef database update`.**
**Ukuran:** S

### Tugas 12.6: Gross, tara, netto di Produksi Raw dan Produksi Tanah
**Kriteria terima:**
- [x] Migration `TambahGrossTaraProduksi`: kolom `gross`, `tara` NUMERIC(12,2) di `produksi_raw` dan `produksi_tanah`; data lama diisi gross = tonase, tara = 0 — `AddColumn` + `UPDATE … SET gross = tonase, tara = 0`
- [x] Form: isi gross dan tara, netto tampil otomatis; server menghitung tonase = gross − tara (tara ≤ gross, tidak negatif), mutasi stok memakai netto — aturan bersama kelas murni `Services/GrossTara.cs` (juga dipakai `TiketValidator`, pesan sama); kolom `tonase` tetap = netto sehingga stok, dashboard, produktivitas tidak berubah; netto berjalan `data-netto-gross` di `site.js`; pesan tonase dari validator lama ditempel di isian Gross
- [x] Tampilan daftar, laporan, dan data demo ikut gross/tara/netto — daftar & hapus Raw/Tanah, laporan Produksi Raw/Tanah (kolom Gross, Tara, Netto + total); demo: netto tetap dari pengacak di posisi yang sama, tara = ⌈netto ÷ 25⌉ × 9,5 t tanpa pengacak
- [x] Spesifikasi bagian 5 (Lampiran B) dan BR-01/BR-05 disesuaikan
**Hasil:** 147 unit test lulus (+6 `GrossTaraTests`). Di salinan `proyekakhir_uji` (database utama tidak disentuh, salinan dihapus): migration → 67 Raw & 25 Tanah, tonase dan sidik saldo stok identik, semua gross = tonase/tara = 0. HTTP: form tanpa isian Tonase; Raw tambang 30 − 10 → tonase 20, mutasi masuk 20, produktivitas 10,00/jam; supplier 40 − 12 → 28 (produktivitas null); tara > gross, gross negatif, isian kosong → pesan; ubah 35 − 10 → tonase & mutasi 25; Tanah 25,5 − 9,5 → 16; daftar & laporan menampilkan Gross/Tara/Netto dengan total. Data demo hapus + isi → sidik Produksi Raw, Tanah, tiket DEMO-, dan saldo stok **identik**; 63 Raw + 23 Tanah demo gross − tara = tonase. **Bug 12.5 ditemukan & diperbaiki:** `SimpanAsync` mengganti nomor tiket demo `DEMO-…` dengan nomor otomatis → kini nomor hanya dibuat bila kosong (form tidak pernah mengisi nomor); uji 12.5 diulang lulus, database utama tidak terdampak (170 tiket DEMO- utuh, sequence belum terpakai). **Database utama belum dimigrasi — Baim menjalankan `dotnet ef database update`.**
**Ukuran:** M

### Tugas 12.7: Gross, tara, netto per baris Terima Raw dan Pembentukan Base (keputusan Baim 2026-10-29)
**Kriteria terima:**
- [x] Migration `TambahGrossTaraDetail`: kolom `gross`, `tara` NUMERIC(12,2) di `terima_raw_detail` dan `pembentukan_base_detail`; data lama gross = tonase, tara = 0
- [x] Form: setiap baris diisi gross dan tara, netto per baris tampil otomatis; jumlah Raw diproses / jumlah produk akhir readonly = total netto (`baris-dinamis.js`); server menghitung ulang dari baris (nilai kiriman diabaikan), pesan per baris lewat `GrossTara.ValidasiBaris`
- [x] Detail/hapus dan laporan Terima Raw/Base menampilkan Gross, Tara, Netto; data demo ikut gross/tara
**Hasil:** 148 unit test lulus (+1 `ValidasiBaris_PesanDiberiNomorBaris`). Di salinan `proyekakhir_uji` (salinan dihapus setelahnya): form tanpa isian `TonaseRaw`; BAY 130−10, SPL 110−10, ABU 90−10 (+ kiriman `TonaseRaw=999`) → tonase_raw **300**, mutasi RAW −300, BAY +120, SPL +100, ABU +80; tara > gross / tara kosong / material kosong → pesan per baris; ubah BAY 140−10 → 310 dan mutasi ikut; Base A ← TNH 25−5 + BAY 40−10 → 50, mutasi TNH −20, BAY −30, BSA +50; BR-09 tetap menolak; laporan Gross/Tara/Netto + total. jsdom: netto per baris, total, isian utama, baris baru/hapus, netto negatif merah. Demo isi: 285 detail TR + 48 detail Base gross − tara = tonase, header = total detail; demo hapus bersih. **Database utama belum dimigrasi — Baim menjalankan `dotnet ef database update`.**
**Ukuran:** M

### Tugas 12.8: Batu Kotor = Raw, material BTK dihapus (keputusan Baim 2026-10-29)
**Kriteria terima:**
- [x] Enum `NonStok`/`BatuKotor`, seed BTK, label, kunci BTK dihapus; seed RAW bernama "Raw (Batu Kotor)"
- [x] Timbangan RAW (Batu Kotor) mengurangi stok RAW (`MutasiBuilder.UntukTimbangan` tanpa pengecualian); Stok, saldo awal, laporan Mutasi tanpa penyaring non-stok
- [x] Dashboard tanpa grafik "Batu Kotor keluar per hari" dan rincian penjualan Material stok / Batu Kotor; laporan Jual Material tanpa filter dan kolom Kelompok
- [x] Migration `HapusMaterialBatuKotor`: hapus material `non_stok`, dibatalkan dengan pesan bila masih ada tiket BTK; nama RAW → "Raw (Batu Kotor)"
- [x] Data demo: 21 tiket Raw (Batu Kotor) bermaterial RAW, mengurangi saldo demo RAW
- [x] Pesan revisi laporan untuk Claude lokal: `docs/PESAN_REVISI_LAPORAN_BATU_KOTOR.md`
**Hasil:** 145 unit test lulus (`BatuKotorTests` → `TimbanganMutasiTests` 3 test; dihapus T085, saldo non-stok, grafik Batu Kotor harian). Di salinan `proyekakhir_uji` (salinan database utama, dihapus setelahnya): migration **ditolak** saat ada tiket BTK (pesan jelas, BTK & nama RAW tidak berubah); setelah tiket dipindah ke RAW → BTK terhapus, RAW "Raw (Batu Kotor)", seed tidak membuat BTK lagi (10 material). HTTP: Data Master & form Timbangan tanpa BTK; tiket jual RAW 30−10 → mutasi RAW keluar 20; Stok & Saldo Awal memuat RAW; Kasir proses JM Rp 1.200.000 → SA setujui; dashboard tanpa grafik Batu Kotor, penjualan = jumlah approved di database; laporan Jual Material tanpa Kelompok, ekspor Excel 200; demo isi → 21 tiket RAW semuanya bermutasi, saldo demo RAW 4.769,02; demo hapus → data lain identik. **Database utama berisi tiket 0006 bermaterial BTK — Baim memindahkannya ke RAW sebelum `dotnet ef database update`.**
**Ukuran:** M

### Checkpoint 12
- [x] Build · semua test lulus · panduan uji manual diperbarui · log progres — 145 test, WB 9/9, `docs/hasil-whitebox.txt` dibuat ulang, `PENGUJIAN_WHITEBOX.md` (17 kelas, total 145), spesifikasi Fase 12 + log, panduan C3/C4/C4a, C6–C12, bagian E
- [ ] Commit (dijalankan Baim)

## Fase 13 – Iterasi 5 (draf 31, 2026-11-02)

Masukan pimpinan PT ITB pada 2 November 2026 (Tabel 3.15 Test dan Masukan Pengguna Iterasi 5), pesan lengkap di `docs/PESAN_ITERASI_5.md`. Keputusan Baim 2026-11-02: kunci setelah **5** kali gagal berturut-turut selama **15 menit**; CAPTCHA **buatan sendiri** di server; logo PT ITB dari Baim. Kasus uji Black Box belum bernomor T di laporan, jadi panduan memakai label sementara **IT5-xx**.

### Tugas 13.1: Tombol tampilkan/sembunyikan password
**Kriteria terima:**
- [x] Kolom password di Login punya tombol ikon mata; klik → teks terlihat, klik lagi → tersembunyi (ikon berganti) — `input-group` Bootstrap, ikon SVG inline (mata / mata dicoret), skrip `data-tampil-password` di `wwwroot/js/site.js`
- [x] Tombol bisa dipakai dengan keyboard dan punya label untuk pembaca layar (`aria-label`, `aria-pressed`); tidak mengirim form — `<button type="button">`, label berganti "Tampilkan password" / "Sembunyikan password"
- [x] Tanpa JavaScript, kolom tetap berupa password biasa — tombol ber-atribut `hidden`, dimunculkan oleh skrip
**Verifikasi:** jsdom pada halaman Login asli (port 5299) + `dotnet build`
**Hasil:** build 0 warning 0 error. jsdom (HTML + `site.js` dari port 5299): tanpa JS tombol tersembunyi dan isian `password`; dengan JS tombol tampil; klik 1 → `text`, `aria-pressed=true`, "Sembunyikan password", ikon mata dicoret, nilai tetap, fokus kembali ke isian; klik 2 → kembali `password`; klik tombol tidak mengirim form. Nama isian tidak berubah, jadi login dan validasi tetap. **Belum dilihat di browser asli.**
**Ukuran:** XS

### Tugas 13.2: Nama dan logo PT Inti Teknosarana Bangun
**Kriteria terima:**
- [x] File logo dari Baim di `wwwroot/img/` — dari WhatsApp (2 Nov, 552×220 JPEG, berisi ikon ITB + tulisan nama): `logo-itb.jpg` utuh, `logo-itb-ikon.jpg` potongan ikon 145×150 (`sips`). File `images.png` sebelumnya ternyata logo Wikimedia, tidak dipakai
- [x] Halaman Login: logo + "PT Inti Teknosarana Bangun" di atas form, tanpa "SI Batu Andesit" — logo utuh (maks. lebar 280px) di atas "Masuk ke Sistem"
- [x] Judul tab dan `navbar-brand` di `_Layout` memakai nama (dan logo kecil) PT ITB — ikon 32px + "PT Inti Teknosarana Bangun"; judul tab "<Halaman> - PT Inti Teknosarana Bangun"
**Verifikasi:** HTTP: Login dan Dashboard tidak lagi memuat "SI Batu Andesit"; file logo 200
**Hasil:** build 0 warning. HTTP (port 5299): judul "Login - PT Inti Teknosarana Bangun", 0 kemunculan "SI Batu Andesit" di seluruh view, kedua logo 200 `image/jpeg`. **Belum dilihat di browser asli** (tidak ada browser headless di Mac ini).
**Ukuran:** XS

### Tugas 13.3: Migration lockout dan `activity_logs`
**Kriteria terima:**
- [x] `User`: `FailedLoginCount` (int, default 0), `LockoutEnd` (DateTime?, UTC)
- [x] Entity `ActivityLog` + enum `AksiLog` (`tambah|ubah|hapus|approve|tolak`, varchar(20)); kolom sesuai spesifikasi bagian 5; `nilai_sebelum`/`nilai_sesudah` `jsonb`; FK `user_id` Restrict; index `created_at` dan `user_id` — `role` berupa `string` (teks bebas, bukan enum) agar tetap tersimpan apa adanya
- [x] Migration `TambahLockoutDanActivityLog`; data `users` lama: hitungan 0, tidak terkunci
**Verifikasi:** migration diuji di salinan `proyekakhir_uji` (`\d users`, `\d activity_logs`), database utama tidak disentuh; `dotnet build`
**Hasil:** build 0 warning. Migration hanya `AddColumn` ×2 + `CreateTable` + 2 index. Di salinan `proyekakhir_uji` (dibuat dengan `pg_dump` dari database utama): `users` + `failed_login_count integer not null default 0` dan `lockout_end timestamptz`; 7 akun → hitungan 0, tidak terkunci, sidik `users` identik sebelum/sesudah; `activity_logs` sesuai bagian 5 (jsonb, FK Restrict, index); 19 tabel + `__EFMigrationsHistory`. `Down` ke `HapusMaterialBatuKotor` → tabel & kolom hilang, `update` lagi → kembali. HTTP (port 5299 → salinan): login password salah → 200 "Email atau password tidak sesuai.", log tanpa error. 145 unit test lulus. Database utama tetap 6 migration, tanpa `activity_logs`. Salinan `proyekakhir_uji` **dipertahankan** untuk uji 13.4–13.8 dan dihapus di Checkpoint 13. **Database utama belum dimigrasi — Baim menjalankan `dotnet ef database update`.**
**Ukuran:** S

### Tugas 13.4: Penguncian akun sementara (BR-35, BR-36)
**Kriteria terima:**
- [x] Kelas murni untuk aturan kunci (gagal ke-5 → kunci 15 menit, berhasil → reset, selama terkunci tidak menambah hitungan, kunci habis → mulai dari 0) — `Services/KunciLogin.cs` (`SetelahGagal`, `Terkunci`, `PesanTerkunci`)
- [x] `AkunController.Login` memakai aturan itu; pesan umum T002 tetap untuk email tidak terdaftar dan password salah — hitungan disimpan dengan update bersyarat (`ExecuteUpdate` hanya bila status masih sama, ulang bila kalah balapan), jadi tidak menyentuh `updated_at` dan tidak masuk activity log
- [x] Akun terkunci + password benar → pesan kunci beserta jam bisa mencoba lagi (WIB); akun terkunci + password salah → pesan umum
- [x] Unit test aturan kunci — `KunciLoginTests` (6)
**Verifikasi:** unit test; HTTP di salinan database: 5× salah → password benar ditolak dengan pesan kunci; `lockout_end` dimundurkan → login berhasil dan hitungan 0
**Hasil:** 151 unit test lulus (+6). HTTP (port 5299 → salinan `proyekakhir_uji`, password `admin.uji` di salinan diganti password uji): salah 1–4 → hitungan 1–4 pesan umum; benar → masuk, hitungan 0; salah 5× → hitungan 5, kunci sampai +15 menit; terkunci + salah → pesan umum, hitungan & kunci tidak berubah; terkunci + benar → "Akun dikunci sementara … Coba lagi setelah pukul 10:28 WIB."; email tak terdaftar → pesan umum; kunci habis + salah → hitungan 1; kunci habis + benar → masuk, hitungan 0; **10 percobaan salah bersamaan** → hitungan tepat 5 dan terkunci; `updated_at` tidak berubah; log tanpa error.
**Ukuran:** S

### Tugas 13.5: CAPTCHA buatan sendiri (BR-37)
**Kriteria terima:**
- [x] Kelas murni pembuat kode angka acak dan gambar SVG (angka digambar sebagai garis, ada garis pengganggu; kode tidak muncul sebagai teks di SVG/HTML) — `Services/Captcha.cs`: 5 angka dari `RandomNumberGenerator`, goresan per angka (kotak 10×16) diskalakan, diputar, digeser acak, 6 warna, 40 titik + 6 kurva pengganggu; SVG 170×56; jawaban dicocokkan waktu-tetap, spasi diabaikan
- [x] `AddSession`; jawaban disimpan di session, sekali pakai; endpoint gambar CAPTCHA + tombol "Ganti kode" — session memori server, cookie `.ProyekAkhir.Sesi` HttpOnly, habis 20 menit tidak aktif; `GET /Akun/GambarCaptcha` (`image/svg+xml`, `no-store`) mengganti kode setiap diminta; "Ganti kode" memuat gambar baru lewat `site.js` (tanpa JS: muat ulang halaman Login)
- [x] Login: CAPTCHA diperiksa sebelum password; salah/kosong → pesan di bawah isian, tidak menambah hitungan gagal; session habis → pesan kedaluwarsa + kode baru — kode dihapus dari session pada setiap kiriman (berhasil maupun gagal); isian CAPTCHA selalu dikosongkan
- [x] Unit test pembuat kode dan pemeriksaan jawaban — `CaptchaTests` (14)
**Verifikasi:** unit test; HTTP: tanpa CAPTCHA ditolak, CAPTCHA benar + password benar masuk, jawaban lama tidak bisa dipakai ulang
**Hasil:** build 0 warning, 165 unit test lulus (+14). Gambar dicek visual (12 contoh, dirender ke PNG dengan Quick Look): terbaca, tidak terpotong — ukuran angka diperkecil setelah contoh pertama terpotong. HTTP (port 5299 → salinan; jawaban dibaca skrip uji dari bentuk garis SVG, hanya di scratchpad): benar+benar → masuk; salah → "Kode CAPTCHA tidak sesuai. Ketik kode yang baru.", hitungan gagal tetap 0; kosong → "Kode CAPTCHA wajib diisi."; tanpa memuat gambar → "Kode CAPTCHA kedaluwarsa. Ketik kode yang baru."; CAPTCHA salah + password salah → hitungan tetap 0; CAPTCHA benar + password salah → hitungan 1; jawaban yang sama dikirim lagi → kedaluwarsa; email kosong + CAPTCHA salah → kedua pesan tampil; jawaban berspasi → masuk; log tanpa error. jsdom: "Ganti kode" mengganti `src` gambar, mengosongkan isian, fokus ke isian, tidak berpindah halaman. **Belum dilihat di browser asli.**
**Ukuran:** M

### Tugas 13.6: Activity log otomatis di `SaveChanges` (BR-38)
**Kriteria terima:**
- [x] Kelas murni penyusun isi log: tambah = semua kolom (sesudah), ubah = kolom yang berubah saja (sebelum/sesudah), hapus = semua kolom (sebelum); tidak pernah memuat `password_hash`, `failed_login_count`, `lockout_end`; perubahan password ditandai `"(diubah)"`; kolom audit `created_*`/`updated_*` diabaikan; ubah tanpa kolom tersisa tidak dicatat — `Services/ActivityLogBuilder.cs`; juga `id` diabaikan (ada di `data_id`); password lama ditandai `"(disembunyikan)"`; enum dicatat sebagai teks database (`admin_operasional`)
- [x] `ApplicationDbContext`: log ditulis dalam transaksi yang sama, `id` data baru terisi; `mutasi_stok` dan `activity_logs` sendiri tidak dicatat; tanpa pengguna login tidak dicatat — ubah/hapus dibaca sebelum simpan, tambah disusun **setelah** simpan pertama (sebelumnya FK detail ke header masih id sementara EF, ditemukan saat uji); transaksi dibuka sendiri bila pemanggil belum membukanya
- [x] Unit test penyusun isi log — `ActivityLogBuilderTests` (14)
**Verifikasi:** unit test; di salinan database lewat HTTP: tambah/ubah/hapus Produksi Raw, Terima Raw (header + detail), data master, pengguna (ganti password) tercatat dengan role dan nilai yang benar; tidak ada hash di `jsonb`; demo isi/hapus tidak membuat log
**Hasil:** build 0 warning, 179 unit test lulus (+14). HTTP (port 5299 → salinan, 3 role): Produksi Raw tambah/ubah (hanya gross, tonase, produktivitas)/hapus; simpan ulang tanpa perubahan → tidak ada log; Terima Raw tambah → 1 header + 2 detail dengan `terima_raw_id` asli; ubah → ubah header + hapus detail lama + tambah detail baru; hapus → header + 2 detail; ubah pengguna (nama + password) → `{"name", "password": "(disembunyikan)"}` → `{"…", "password": "(diubah)"}`; ubah material → hanya `nama`; Kasir tambah kas → `lap_kas`. Role tercatat sesuai (super_admin/admin_operasional/kasir). 0 log berisi hash, kolom lockout, kolom audit, atau `mutasi_stok`. **Atomik:** constraint uji di salinan yang menolak log → Produksi Raw (transaksi service) dan ubah Material (transaksi dibuka `SaveChanges`) 500 dan data **tidak** tersimpan (jumlah Produksi Raw & mutasi tetap). `demo hapus` + `demo isi` di salinan → jumlah log tetap. Log aplikasi tanpa error selain yang disengaja.
**Ukuran:** M

### Tugas 13.7: Activity log approve/tolak dan tandai lunas
**Kriteria terima:**
- [x] Setujui/tolak Jual Material dan aju kas tercatat `approve`/`tolak` (status sebelum/sesudah, catatan penolakan) di transaksi yang sama — `ApplicationDbContext.CatatAktivitas<T>()` (modul diambil dari nama tabel entity); **tolak** Jual Material/aju kas kini dibungkus transaksi (sebelumnya satu `ExecuteUpdate` tanpa transaksi)
- [x] Tandai lunas piutang tercatat `ubah` — `{"status": "belum_lunas", "tanggal_lunas": null}` → `{"status": "lunas", "tanggal_lunas": "…"}`, juga dibungkus transaksi
- [x] Baris `lap_kas`/`piutang` yang dibuat approval tercatat `tambah` lewat 13.6
**Verifikasi:** HTTP di salinan database; keputusan ganda (T057) tidak membuat log kedua
**Hasil:** build 0 warning, 180 unit test lulus (+1 `Json_UntukApproval_EnumMenjadiTeksDatabase`). HTTP (port 5299 → salinan): Kasir tambah aju kas → `tambah aju_kas`; SA setujui JM tempo → `approve jual_material` + `tambah piutang`; setujui JM tunai → `approve` + `tambah lap_kas` debit; tolak JM → `tolak` dengan `catatan_reject`; setujui aju kas → `approve` + `tambah lap_kas` kredit; tolak aju kas → `tolak`; Kasir tandai lunas → `ubah piutang`; semua role tercatat benar. Setujui/tolak/tandai lunas **kedua kali** → tidak ada log baru (1 log per keputusan). Atomik: constraint uji menolak log `jual_material` → tolak 500, status tetap `pending`. Log aplikasi tanpa error.
**Ukuran:** S

### Tugas 13.8: Halaman Activity Log Super Admin (BR-39)
**Kriteria terima:**
- [x] `ActivityLogController` `[Authorize(Roles = super_admin)]`, menu sendiri di `_Layout`; admin & kasir → AksesDitolak
- [x] Daftar terbaru dulu: waktu (WIB), pengguna, role, aksi, modul (nama ramah), id data; filter tanggal, pengguna, modul, aksi; dibagi per halaman — 50 per halaman (`ActivityLogTampilan`), periode default bulan berjalan, batas hari WIB lewat `Format.AwalHariUtc`, pilihan modul = modul yang pernah tercatat (`Label.Modul`), badge warna per aksi
- [x] Detail: tabel nilai sebelum dan sesudah per kolom — kolom yang berubah disorot pada aksi ubah/approve/tolak
- [x] Tidak ada tombol, action, atau route ubah/hapus — hanya dua action `[HttpGet]`
- [x] **Tambahan:** saldo awal stok (`mutasi_stok` bersumber `saldo_awal`) ikut dicatat; mutasi otomatis lain tetap tidak — celah 13.6 yang ditemukan saat menyusun nama modul
- [x] **Permintaan Baim:** navbar hanya logo (tanpa tulisan nama PT); nama PT dipindah ke `alt` gambar
**Verifikasi:** HTTP per role; filter dicek terhadap query SQL di salinan database
**Hasil:** build 0 warning, 195 unit test lulus (+15: `ActivityLogTampilanTests` 14, `DicatatModul_MutasiHanyaSaldoAwal` diperluas). HTTP (port 5299 → salinan): admin/kasir `/ActivityLog` dan `/Detail` → AksesDitolak, menu tidak tampil; SA 200; GET Edit/Delete/Create → 404, POST Index/Detail/Delete → 405. Saldo awal BAY tambah/ubah/hapus → 3 log `mutasi_stok` (label "Saldo Awal Stok"). Dengan 123 log uji sementara (dihapus lagi): 7 kombinasi filter **sama dengan SQL**; log 23:59:59 WIB masuk 31 Okt, 00:00 WIB masuk 1 Nov; 120 log → 3 halaman (50/50/20), filter terbawa saat pindah halaman, `halaman=99`/`-5` dibatasi; urutan terbaru dulu; detail berisi `<script>` tampil ter-encode; detail ubah pengguna → name + password "(disembunyikan)/(diubah)"; id tak ada → 404. Tampilan dicek visual (Quick Look + Bootstrap lokal): daftar, detail, Login; filter Aksi semula terpotong → lebar kolom diperbaiki. Log aplikasi tanpa error.
**Ukuran:** M

### Tugas 13.9: Panduan, dokumen, log progres
**Kriteria terima:**
- [x] `docs/PANDUAN_UJI_MANUAL.md`: langkah IT5-xx untuk show password, logo, lockout, CAPTCHA, activity log — bagian G (IT5-01 s.d. IT5-23); Persiapan + langkah `dotnet ef database update`; A2–A4 kini dengan Kode CAPTCHA; A5 menu SA + Activity Log
- [x] `docs/hasil-whitebox.txt` dan `docs/PENGUJIAN_WHITEBOX.md` diperbarui bila jumlah test berubah — dibuat ulang dari keluaran asli (9 WB + 195), tabel +4 kelas (`KunciLoginTests` 6, `CaptchaTests` 14, `ActivityLogBuilderTests` 16, `ActivityLogTampilanTests` 14), lingkungan commit `7c1203a`, 2 Nov 2026
- [x] Spesifikasi bagian 8 dicentang + bagian 10, `CLAUDE.md` (status, migration)
- [x] Bagian "Keputusan baru untuk laporan" (Gambar 3.21, 3.22, Lampiran A, Lampiran B) — `docs/PESAN_PROGRES_ITERASI_5.md` bagian 6–7
**Ukuran:** S

### Checkpoint 13
- [x] Build · semua test lulus (WB-01 s.d. WB-09 tetap) · panduan uji manual · log progres — build 0 warning, 195 test, salinan `proyekakhir_uji` dihapus
- [ ] Commit (dijalankan Baim)

---

## Fase 14 – Security Testing (pengujian keempat, 2026-11-16)

Atas arahan dosen, laporan menambah Security Testing (pesan `docs/PESAN_SECURITY_TESTING.md`). ZAP baseline pertama 16 November 2026: **0 FAIL, 9 WARN, 59 PASS** (`docs/security/zap-baseline-sebelum.*`): Medium = CSP (10038), anti-clickjacking (10020); Low = X-Content-Type-Options (10021), Permissions-Policy (10063), COOP/CORP/COEP (90004); Info = 10031, 10049, 10111, 10112. Kasus uji keamanan memakai label sementara **ST-xx**. **Hasil hanya ditulis setelah benar-benar dijalankan.**

### Tugas 14.1: Pindahkan skrip inline ke file JavaScript
**Kriteria terima:**
- [x] Skrip inline `JualMaterial/Form`, `ProduksiRaw/Form`, `Timbangan/Form` dipindah ke file di `wwwroot/js/` (satu file per halaman atau digabung dengan `site.js` bila kecil), dimuat dengan `asp-append-version`
- [x] Dashboard: data grafik di `<script type="application/json" id="data-dashboard">` (isi tetap dari `Json.Serialize`), kode Chart.js di `wwwroot/js/dashboard.js`
- [x] `<script type="importmap"></script>` kosong di `_Layout` dihapus
- [x] Tidak ada lagi `<script>` tanpa `src` di `Views/` selain blok `application/json`; tidak ada atribut `on...=` atau `javascript:`
**Verifikasi:** `grep` di `Views/`; HTTP (port 5299): file JS 200, halaman memuat file tersebut; jsdom: perilaku sama seperti sebelumnya (isian tersembunyi/muncul, netto, total, titik ribuan); `dotnet build`
**Hasil:** build 0 warning. File baru `produksi-raw.js`, `timbangan.js`, `jual-material.js`, `dashboard.js`; nilai Razor lewat `data-nilai-supplier`, `data-nilai-jual`, `data-netto`, `data-nilai-tempo`; netto Timbangan kini memakai skrip bersama `site.js` (`data-netto-gross`/`data-netto-tara`, logika sama); data grafik di `<script type="application/json" id="data-dashboard">`; `importmap` kosong dihapus. `grep`: satu-satunya `<script>` tanpa `src` adalah blok JSON; 0 `on…=`/`javascript:`. Perilaku dicek Playwright (14.4).
**Ukuran:** S

### Tugas 14.2: Ganti atribut `style` dengan class CSS
**Kriteria terima:**
- [x] `Akun/Login` (logo maks. 280px) → class di `wwwroot/css/site.css`
- [x] `TerimaRaw/Form` dan `PembentukanBase/Form` (lebar kolom `th`) → class lebar kolom
- [x] `Dashboard/Index` progress bar: `data-persen`, lebar diatur skrip lewat `element.style.width`; angka persen tetap tampil sebagai teks
- [x] Tidak ada `style="` dan `<style` di `Views/`
**Verifikasi:** `grep`; tampilan Login, Terima Raw, Pembentukan Base, Dashboard dibandingkan sebelum/sesudah (Quick Look atau browser); `dotnet build`
**Hasil:** 12 atribut `style` → class `logo-login`, `kolom-no`, `kolom-angka`, `kolom-aksi` di `site.css`; progress bar `data-persen` + skrip di `site.js` (dibatasi 0–100). `grep`: 0 `style="`/`<style` di `Views/`. Progress bar dicek Playwright dengan target sementara di salinan (lebar terisi `%`).
**Ukuran:** XS

### Tugas 14.3: Middleware header keamanan
**Kriteria terima:**
- [x] `Helpers/HeaderKeamanan.cs` + `app.UseHeaderKeamanan()` paling awal di `Program.cs`, berlaku untuk semua respons (halaman, file statis, gambar CAPTCHA, halaman status 404/400, redirect)
- [x] `Content-Security-Policy: default-src 'self'; script-src 'self'; style-src 'self'; img-src 'self' data:; frame-ancestors 'none'; form-action 'self'; base-uri 'self'; object-src 'none'`
- [x] `X-Frame-Options: DENY`, `X-Content-Type-Options: nosniff`
- [x] `Permissions-Policy` mematikan kamera, mikrofon, geolokasi, pembayaran, USB, dan sejenisnya
- [x] `Cross-Origin-Opener-Policy: same-origin`, `Cross-Origin-Resource-Policy: same-origin`, `Cross-Origin-Embedder-Policy: require-corp` (bila merusak sesuatu → lapor Baim, tidak dilonggarkan diam-diam)
- [x] `Referrer-Policy: strict-origin-when-cross-origin` (tambahan dari checklist, dilaporkan sebagai keputusan baru)
- [x] Nilai header berupa konstanta di satu kelas; unit test memastikan CSP tidak memuat `'unsafe-inline'`/`'unsafe-eval'`
**Verifikasi:** HTTP (port 5299): `curl -I` ke `/Akun/Login`, `/Akun/GambarCaptcha`, satu file `/lib/...`, `/css/site.css`, alamat salah (404), `/` (redirect) → semua header ada; unit test; `dotnet build`
**Hasil:** `Helpers/HeaderKeamanan.cs` (konstanta + `UseHeaderKeamanan()` lewat `Response.OnStarting`), dipasang sebelum `UseExceptionHandler`. `curl` (port 5298 → salinan): 8 header ada di `/Akun/Login`, `/Akun/GambarCaptcha`, `/css/site.css`, file `/lib/…`, 404, dan redirect 302 `/`. COEP `require-corp` tidak memblokir apa pun. Unit test `HeaderKeamananTests` (20).
**Ukuran:** S

### Tugas 14.4: Password login dan pemeriksaan halaman tanpa pelanggaran CSP
**Kriteria terima:**
- [x] Login gagal (password salah, CAPTCHA salah, akun terkunci): HTML respons tidak memuat password yang dikirim, isian Password tanpa `value` (temuan ZAP 10031); email tetap di-encode Razor
- [x] Semua halaman tiap role dibuka dengan CSP aktif: baris dinamis Terima Raw/Base, netto, total, isian muncul/tersembunyi (Produksi Raw, Timbangan, Jual Material), titik ribuan rupiah, grafik dashboard, progress bar, tombol mata, "Ganti kode" CAPTCHA, validasi form
- [x] Tidak ada error/pelanggaran CSP di console (Baim 2026-11-16: Playwright + Chromium di scratchpad)
**Verifikasi:** HTTP + jsdom (port 5299); console browser asli; daftar halaman yang dicek ditulis di Hasil
**Hasil:** Playwright + Chromium headless 1194 (scratchpad; ekstraksi bawaan macet, zip diekstrak manual) pada salinan **sebelum** (5299) dan **sesudah** (5298), database salinan `proyekakhir_uji` (password uji 3 akun hanya di salinan; `superadmin@gmail.com` ternyata nonaktif, dipakai `baim@gmail.com`): 105 halaman (3 role + Login), 0 pelanggaran CSP, 0 error/peringatan console di keduanya; 20 cek perilaku lulus di keduanya (mata, Ganti kode, supplier/jam, netto, tara > gross, info customer, baris dinamis + total ×2, titik ribuan, total + jatuh tempo JM, 4 grafik, progress bar, login 3 role). Uji kontrol: skrip inline + `style` sisipan **jalan** di sebelum, **diblokir** di sesudah (`script-src-elem`, `style-src-attr`). Login gagal: password tidak ada di HTML, isian tanpa `value`.
**Ukuran:** S

### Tugas 14.5: Fondasi integration test
*(disetujui Baim 2026-11-16: database uji boleh, CAPTCHA tetap di test)*
**Kriteria terima:**
- [x] `ProyekAkhir.Tests`: paket `Microsoft.AspNetCore.Mvc.Testing` 10.0.x (versi dipatok); aplikasi: `public partial class Program;`
- [x] Fixture `WebApplicationFactory<Program>`: connection string dari user-secrets aplikasi dengan nama database diganti `proyekakhir_uji_keamanan`; membuat database lewat migration di awal, menghapusnya di akhir; **menolak berjalan** bila nama database `proyekakhir`
- [x] Akun uji per role dibuat di database uji (password uji hanya di kode test, bukan password asli)
- [x] Pembuatan kode CAPTCHA lewat service DI (`PembuatKodeCaptcha`); di test diganti kode tetap; perilaku aplikasi sama (unit test `CaptchaTests` tetap lulus)
- [x] Helper test: ambil anti-forgery token + cookie dari form, login per role
**Verifikasi:** satu test asap (GET `/Akun/Login` 200 + header keamanan); database utama tidak berubah (jumlah baris tabel utama sebelum/sesudah); database uji hilang setelah test; `dotnet build`, `dotnet test`
**Hasil:** `Services/PembuatKodeCaptcha.cs` (singleton, `AkunController` memakainya); `public partial class Program;`. Test: `Integrasi/PabrikAplikasiUji.cs` (lingkungan `Pengujian` agar user-secrets tidak dibaca aplikasi, koneksi dari user-secrets dengan nama database diganti, `EnsureDeleted` + `Migrate` di awal, `EnsureDeleted` di akhir, dua pengaman nama database), akun uji SA/Admin/Kasir, helper token + login. Setelah test: hanya `proyekakhir` dan `proyekakhir_uji` (salinan pemeriksaan browser) yang ada. `CaptchaTests` tetap lulus.
**Ukuran:** M

### Tugas 14.6: Kasus uji ST-01 s.d. ST-12
**Kriteria terima:** satu method test per ST, nama jelas (mis. `ST01_LimaKaliPasswordSalah_AkunTerkunci15Menit`)
- [x] ST-01 (A07) 5 kali password salah → terkunci 15 menit; password benar ditolak dengan pesan kunci (BR-35)
- [x] ST-02 (A07) email tidak terdaftar dan password salah → pesan sama "Email atau password tidak sesuai." (BR-36)
- [x] ST-03 (A07) CAPTCHA salah → ditolak, `failed_login_count` tidak bertambah (BR-37)
- [x] ST-04 (A07) kode CAPTCHA yang sudah dipakai dikirim ulang → "kedaluwarsa"
- [x] ST-05 (A01) dashboard dan halaman transaksi tanpa login → redirect ke `/Akun/Login`
- [x] ST-06 (A01) Kasir dan Admin Operasional membuka Activity Log dan Pengguna → "Anda tidak memiliki izin untuk mengakses halaman ini."
- [x] ST-07 (A01) POST/DELETE ke alamat ubah/hapus activity log → 404/405
- [x] ST-08 (A01) akun dinonaktifkan saat masih login → permintaan berikutnya diarahkan ke Login
- [x] ST-09 (A02) `password_hash` berformat hash ASP.NET Identity (bukan password asli); `activity_logs` tidak memuat password asli maupun hash
- [x] ST-10 (A03) `' OR '1'='1` di email login → tidak masuk; di kolom cari (Laporan, Stok, Approval, Activity Log) → 200 tanpa error
- [x] ST-11 (A03) `<script>alert(1)</script>` di kolom keterangan → daftar menampilkan `&lt;script&gt;` (ter-encode), tidak ada tag skrip mentah
- [x] ST-12 (A01/CSRF) POST form tanpa anti-forgery token → 400
- [x] Bila ada ST yang gagal: dicatat apa adanya, diperbaiki di aplikasi, lalu diuji ulang (keduanya ditulis di Hasil)
**Verifikasi:** `dotnet test` (keluaran asli disimpan); database utama tidak berubah
**Hasil:** `Integrasi/SecurityTests.cs` `[Trait("Kategori", "Integrasi")]`: 49 test (ST-01…ST-12 + header di 5 jenis respons + password tidak kembali ke form), **49 lulus**. Percobaan pertama ST-09 gagal karena query test menggabungkan kolom `jsonb` dengan string (kesalahan test, bukan aplikasi), diperbaiki. Seluruh test 264 lulus. 52/52 action POST memakai `[ValidateAntiForgeryToken]`.
**Ukuran:** M

### Tugas 14.7: ZAP baseline sesudah dan perbandingan (ST-13)
*(Baim 2026-11-17, arahan Claude lokal: scan resmi dijalankan **Copilot** dengan perintah yang sama; agent membaca file JSON hasilnya lalu melengkapi perbandingan. Menggantikan keputusan 16/11)*
**Kriteria terima:**
- [x] Scan ulang dengan perintah yang sama (`zap-baseline.py -t http://host.docker.internal:5215 ... -I`) → `docs/security/zap-baseline-sesudah.html` dan `.json`
- [x] Tabel perbandingan PASS/WARN/FAIL dan peringatan per risiko (sebelum vs sesudah), diambil dari file JSON, bukan diketik ulang
- [x] Peringatan Medium 10038 dan 10020 hilang; peringatan yang masih tersisa dijelaskan apa adanya
**Verifikasi:** file JSON sebelum/sesudah
**Hasil:** scan resmi dijalankan Copilot (arahan Claude lokal) di aplikasi Baim port 5215 dengan kode Fase 14, 17/11/2026 08:54 WIB: 33 URL, **0 FAIL, 4 WARN, 64 PASS** (sebelum: 0/9/59). Dari JSON: Medium 2 → 0, Low 5 → 0, Informational 6 → 6 (10031, 10049 ×3, 10111, 10112). `zap.yaml` hanya berbeda di nama file laporan. Pratinjau agent (salinan 5298) sama. Perbandingan di `docs/PESAN_PROGRES_SECURITY.md` bagian 4.
**Ukuran:** XS

### Tugas 14.8: Dokumen progres, panduan, log
**Kriteria terima:**
- [x] `docs/PESAN_PROGRES_SECURITY.md` (pola `PESAN_PROGRES_ITERASI_5.md`): header dan nilainya, perbandingan ZAP, hasil ST-xx apa adanya (termasuk yang gagal dan perbaikannya), keputusan baru, batasan (ZAP tidak memindai halaman setelah login karena CAPTCHA)
- [x] `docs/PANDUAN_UJI_MANUAL.md` bagian H: langkah manual ST-xx untuk Baim (cek header di DevTools, console CSP, CSRF, XSS di data uji)
- [x] `docs/hasil-whitebox.txt` dan `docs/PENGUJIAN_WHITEBOX.md` diperbarui dari keluaran asli bila jumlah test berubah
- [x] Spesifikasi bagian 8 dicentang + bagian 10, `CLAUDE.md` (status, jumlah test)
**Hasil:** `docs/PESAN_PROGRES_SECURITY.md` (bagian 4 dilengkapi setelah scan resmi); panduan bagian H (ST-01…ST-12, ST-13a…c); `hasil-whitebox.txt` dibuat ulang dari keluaran asli (9 WB, 264 semua, 49 integrasi); `PENGUJIAN_WHITEBOX.md` +2 kelas, total 264.
**Ukuran:** S

### Checkpoint 14
- [x] Build 0 warning · semua test lulus (WB-01 s.d. WB-09 tetap) · ZAP sesudah tersimpan · dokumen progres · database uji dihapus — build 0 warning, 264 test, ZAP sesudah 0 FAIL/4 WARN/64 PASS, `proyekakhir_uji_keamanan` dihapus otomatis tiap test, salinan `proyekakhir_uji` dihapus 17/11
- [ ] Commit (dijalankan Baim)

---

## Fase 15 – Bahan Bab 4 Laporan (draf 35, 2026-11-17)

Permintaan Baim 2026-11-17. Placeholder draf 35: 4.1 "[Diisi setelah sistem final selesai: tampilan dan fungsi setiap modul, disertai gambar]", 4.2 "[Diisi dari pengujian yang benar-benar dijalankan …]", 4.3 "[Flow graph dan nilai V(G) setiap unit sesuai subbab 3.4.2 belum disusun …]", 4.5 "[Diisi dari pelaksanaan UAT: jumlah responden, skor setiap aspek, dan persentase …]". **Tidak mengubah kode aplikasi.** Database utama tidak disentuh.

### Tugas 15.1: Flow graph dan V(G) whitebox
**Kriteria terima:**
- [x] Untuk tiap unit (`TerimaRawValidator.Validasi`, `TiketValidator.BolehDipakai`, `MutasiBuilder.UntukTerimaRaw`, `MutasiBuilder.UntukPembentukanBase`): potongan kode dengan nomor node, flow graph (PNG + SVG), jumlah node N, edge E, region/percabangan P
- [x] V(G) = E − N + 2 dan V(G) = P + 1 memberi hasil yang sama
- [x] Tabel jalur independen per unit, dipasangkan dengan WB-01 s.d. WB-09 dan nama method test xUnit
- [x] Selisih antara jumlah jalur independen dan Tabel 3.29 dilaporkan apa adanya
**Verifikasi:** setiap node dan edge dicek terhadap kode asli; gambar dibuka dan diperiksa
**Hasil:** flow graph dari kode `dce2477` (SVG dibuat skrip, dirender PNG ×3 dengan Chromium headless, dicek visual; label edge kiri dipindah agar tidak menumpuk). N/E/V(G): `TerimaRawValidator.Validasi` 15/20/**7**, `TiketValidator.BolehDipakai` 5/5/2, `MutasiBuilder.UntukTerimaRaw` 6/6/2, `UntukPembentukanBase` 6/6/2; E − N + 2 = P + 1 di keempat unit; 13 jalur independen. **Selisih:** unit pertama V(G) = 7 tetapi Tabel 3.29 hanya WB-01–03 (WB-02/03 jalur sama); J3–J6 sudah diuji test pendukung, **J7 belum** → keputusan Baim 17/11: tambah test pendukung `TonaseHasilOlahanNol_TotalTetapSama_Ditolak`, Tabel 3.29 tetap 9 WB. 265 test lulus; `hasil-whitebox.txt` dibuat ulang; `PENGUJIAN_WHITEBOX.md` bagian 7.
**File:** `docs/whitebox/` (gambar), `docs/PENGUJIAN_WHITEBOX.md` (bagian flow graph)
**Ukuran:** S

### Tugas 15.2: Tangkapan layar Hasil Implementasi (4.1)
**Kriteria terima:**
- [x] Salinan database utama + `demo isi`, salinan aplikasi port 5299
- [x] Gambar per modul per role: Login (dengan CAPTCHA), Dashboard tiap role, data master, Target, Produksi Raw, Produksi Tanah, Terima Raw, Pembentukan Base, Stok + riwayat mutasi, Timbangan, Jual Material, Approval, Piutang, Aju Kas, Laporan Kas, Laporan + ekspor, Pengguna, Activity Log, contoh pesan validasi dan akses ditolak
- [x] Daftar gambar: nama file, judul gambar usulan, keterangan singkat fungsi halaman (tanpa nomor gambar final)
- [x] Tidak ada password atau data rahasia yang terlihat
**Verifikasi:** setiap gambar dibuka dan diperiksa; salinan database dihapus setelah selesai
**Hasil:** 45 gambar (tamu 2, Super Admin 16 termasuk Activity Log yang diambil setelah aktivitas Admin dan Kasir, Admin Operasional 17, Kasir 10) di `docs/gambar-bab4/` + `DAFTAR_GAMBAR.md` (judul usulan, keterangan, alamat). Percobaan pertama memakai salinan database utama: saldo RAW/TNH ±10 juta ton dan BRJ/RHL negatif karena **data uji Baim** ikut tersalin → diganti salinan **kosong dari migration + seed + `demo isi`** dengan akun `@contoh.com`. Kesalahan skrip yang ditemukan dan diperbaiki: klik submit pertama ternyata tombol Logout navbar (sesi berakhir), riwayat mutasi tanpa material. Kartu target dashboard kosong karena target demo berakhir 31/10 (perilaku asli, dicatat di keterangan). Semua gambar dicek lewat lembar kontak + beberapa dibuka penuh. Salinan database dihapus, salinan aplikasi dimatikan.
**File:** `docs/gambar-bab4/`
**Ukuran:** M

### Tugas 15.3: Black Box T001–T085 (4.2)
*(Baim 2026-11-17: pilihan (b), agent menjalankan otomatis dan menentukan Berhasil/Gagal dari hasil teramati; Baim tetap mengecek mandiri)*
**Kriteria terima:**
- [x] Formulir T001–T085 dari Tabel 3.16 s.d. 3.28 draf 35 (Input, Expected Result, kolom Actual Result dan Berhasil/Gagal kosong)
- [x] Sesuai keputusan Baim: panduan manual, atau hasil otomatis sebenarnya + tangkapan layar per kasus
- [x] Ringkasan jumlah berhasil/gagal hanya dari hasil yang benar-benar dijalankan; kegagalan dicatat beserta perbaikannya
**Hasil:** skrip Playwright 85 kasus (satu fungsi per kasus, cek halaman + database salinan), dijalankan 3 kali di salinan bersih (migration + seed + `demo isi`, akun `@contoh.com`); hasil akhir **83 Berhasil, 2 Gagal**, 0 error skrip, log aplikasi tanpa exception. **Gagal:** T025 (form tambah Timbangan menampilkan "Otomatis saat disimpan", bukan nomor berikutnya — rancangan Tugas 12.5 berbeda dengan expected naskah), T032 (gross/tara negatif di baris Terima Raw ditolak validasi browser **tanpa pesan terlihat**; sama di Pembentukan Base). **Catatan:** T018 pesan berbahasa Inggris ("Please enter a value greater than or equal to 0.", aturan `min` jQuery Validation). Perbaikan skrip selama pengujian (bukan aplikasi): pemeriksaan pesan ikut menghitung angka netto merah (T032 sempat lolos keliru), T040 halaman hapus tanpa tombol, input hidden ikut dicek. Naskah: sel ID T033 ganda; daftar tabel draf 35 belum sesuai nomor tabel di isi. Bukti 84 PNG + `HASIL_BLACKBOX.md` + JSON di `docs/blackbox/`; dicek lewat lembar kontak. Salinan database dihapus.
**Ukuran:** M

### Tugas 15.4: Kuesioner dan rekap UAT (4.5)
*(Baim 2026-11-17: 4 responden — 1 Kasir, 2 Admin Operasional, 1 Super Admin; bentuk .docx cetak + rekap Excel)*
**Kriteria terima:**
- [x] Kuesioner UAT-01 s.d. UAT-19 persis Tabel 3.31, skala SS–STS (5–1) Tabel 3.32, identitas responden (nama, role), pernyataan sesuai role pengguna
- [x] Lembar rekap Excel: isian jawaban per responden, skor per pernyataan dan per aspek, persentase = skor aktual ÷ skor ideal × 100% (rumus Bab 2), kategori penerimaan bila ada di Bab 2
- [x] Tidak ada jawaban contoh yang bisa terbaca sebagai data asli
**Hasil (2026-12-03):** sumber naskah draf 39 (Tabel 3.31/3.32 sama dengan draf 35). `docs/uat/Kuesioner_UAT.docx`: 3 lembar cetak (Super Admin 11 pernyataan, Admin Operasional 13, Kasir 13) sesuai kolom Pengguna, identitas, petunjuk, skala, saran, tanda tangan; dicek lewat ekspor PDF Microsoft Word. `docs/uat/Rekap_UAT.xlsx`: sheet Petunjuk, Skala, Responden (R1 Super Admin, R2–R3 Admin Operasional, R4 Kasir), Jawaban (isian 1–5 dengan validasi, sel abu-abu untuk pernyataan di luar role, skor/persentase per pernyataan dan per responden, sebaran SS–STS), Rekap (per aspek + keseluruhan). Skor ideal = 50 penilaian × 5 = 250. Persentase tampil "belum lengkap" sampai semua isian terisi. Rumus diverifikasi di salinan uji berisi angka acak yang dihitung Microsoft Excel, cocok dengan hitungan Python, 0 error; salinan uji tidak ikut disimpan. Bab 2 tidak memuat tabel kategori penerimaan, jadi rekap hanya persentase. Belum ada data responden.
**Ukuran:** S

### Tugas 15.5: Pesan bahan Bab 4
**Kriteria terima:**
- [ ] `docs/PESAN_BAHAN_BAB4.md`: daftar file dan untuk subbab mana, teks yang siap dipakai (flow graph, V(G)), hal yang masih menunggu data Baim
- [ ] Spesifikasi bagian 8 dicentang + bagian 10, `CLAUDE.md`
**Ukuran:** XS

### Tugas 15.6: Perbaikan hasil Black Box (T032, T018) dan expected T025
*(Keputusan Baim 2026-11-17: T032 dan T018 diperbaiki di aplikasi; T025 cukup Expected Result di laporan yang disesuaikan)*
**Penyebab:** atribut HTML `min="0"` membuat jQuery Validation memakai aturan `min` bawaan dengan pesan bahasa Inggris (T018); pada baris dinamis Terima Raw / Pembentukan Base tidak ada wadah pesan, sehingga form tertahan tanpa pesan (T032).
**Kriteria terima:**
- [x] `wwwroot/js/validasi-id.js`: pesan bawaan jQuery Validation dalam Bahasa Indonesia, dimuat di `_ValidationScriptsPartial` setelah `jquery.validate` (file statis, lolos CSP)
- [x] Isian gross/tara baris dinamis (Terima Raw, Pembentukan Base, termasuk `<template>`) tanpa `min="0"`; nilai negatif dikirim ke server dan ditolak dengan pesan per baris yang sudah ada (`GrossTara.ValidasiBaris`)
- [x] Pesan model binding ASP.NET "must be a number" dll. dalam Bahasa Indonesia (`ModelBindingMessageProvider`)
- [x] T018 dan T032 diuji ulang (+ gross negatif di baris Pembentukan Base); Black Box 85 kasus dijalankan ulang di salinan bersih; `dotnet build` 0 warning, `dotnet test` lulus
- [x] `HASIL_BLACKBOX.md` mencatat T032 "gagal pada pengujian pertama, diperbaiki, lalu berhasil"; T025 dicatat menunggu Expected baru di laporan
**Hasil:** `validasi-id.js` (16 pesan) dimuat di `_ValidationScriptsPartial`; `min="0"` dihapus dari 8 isian baris (Terima Raw, Pembentukan Base, termasuk template); `ModelBindingMessageProvider` 11 pesan Indonesia (data-val-number kini "Gross (ton) harus berupa angka."). Build 0 warning, 265 test lulus. Black Box ulang di salinan bersih: **84 Berhasil, 1 Gagal (T025)**; T018 "Nilai tidak boleh kurang dari 0."; T032 "Baris 1: gross tidak boleh negatif. / Baris 1: tara tidak boleh lebih besar dari gross."; probe Pembentukan Base menampilkan pesan yang sama. `HASIL_BLACKBOX.md` memuat kedua putaran dan tabel perbaikan; usulan Expected T025 di `PESAN_BAHAN_BAB4.md`. Salinan database dihapus.
**Ukuran:** S

### Checkpoint 15
- [ ] Semua bahan tersedia atau ditandai "menunggu data" · salinan database dihapus · log progres
- [ ] Commit (dijalankan Baim)

