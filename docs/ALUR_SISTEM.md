# Alur Sistem Secara Keseluruhan

Sistem Informasi Operasional Produksi dan Penjualan Batu Andesit (PT. Inti Teknosarana Bangun)

Dokumen ini menjelaskan **siapa mengerjakan apa, dan urutannya**: dari batu digali di tambang sampai uang tercatat di kas. Di akhir ada **contoh satu hari dengan angka**, jadi kamu bisa mencoba sendiri dan mencocokkan hasilnya.

> Diagram ditulis dengan Mermaid. GitHub menampilkannya sebagai gambar. Di VS Code, buka pratinjau Markdown (`Cmd+Shift+V`). Jika diagram belum tampil, pasang ekstensi "Markdown Preview Mermaid Support".

---

## 1. Tiga role dan tugasnya

| Role | Akun uji | Di mana bekerja | Tugas utama |
|---|---|---|---|
| **Super Admin** (pimpinan) | `superadmin@gmail.com` | Kantor | Menyiapkan data master, akun, dan target; **menyetujui atau menolak** penjualan dan aju kas; memantau dashboard |
| **Admin Operasional** | `admin.uji@contoh.com` | Lokasi tambang | Mencatat **produksi**, **pengolahan batu**, dan **tiket Timbangan** (material keluar) |
| **Kasir** | `kasir.uji@contoh.com` | Kantor | Memproses tiket jual menjadi **Jual Material**, mengelola **kas**, **aju kas**, dan **piutang** |

Password akun uji tidak ditulis di dokumen ini.

### Menu yang terlihat per role

| Menu | Super Admin | Admin Operasional | Kasir |
|---|:-:|:-:|:-:|
| Dashboard, Stok (lihat saldo) | ✓ | ✓ | ✓ |
| Laporan operasional (produksi, Timbangan, mutasi stok) | ✓ | ✓ | |
| Laporan penjualan & keuangan (Jual Material, kas, piutang, aju kas) | ✓ | | ✓ |
| Data Master (Material, Customer, Supplier, Transporter) | ✓ | | |
| Approval, Target, Pengguna | ✓ | | |
| Produksi (Produksi Raw, Produksi Tanah, Terima Raw, Pembentukan Base), Timbangan, Saldo Awal | | ✓ | |
| Penjualan (Tiket Tersedia, Jual Material, Piutang), Kas (Laporan Kas, Aju Kas) | | | ✓ |

Jika sebuah role membuka halaman yang bukan haknya, sistem menampilkan halaman **Akses Ditolak**.

---

## 2. Gambaran besar dalam satu diagram

```mermaid
flowchart LR
    subgraph SA0[Super Admin - persiapan]
        M[Data master<br/>material, customer,<br/>supplier, transporter]
        T[Target produksi]
    end

    subgraph AO[Admin Operasional - lapangan]
        PR[Produksi Raw<br/>gross − tara]
        PT[Produksi Tanah<br/>gross − tara]
        TR[Terima Raw<br/>Raw → olahan]
        PB[Pembentukan Base<br/>Tanah + olahan → Base]
        TB[Tiket Timbangan<br/>jual / keluar / UTM]
    end

    subgraph KS[Kasir - kantor]
        JM[Jual Material<br/>harga & metode bayar]
        AK[Aju Kas]
        KM[Kas manual]
        PI[Piutang<br/>tandai lunas]
    end

    subgraph SA1[Super Admin - keputusan]
        AP[Approval]
    end

    M --> PR & PT & TB
    PR --> TR --> PB
    PT --> PB
    PR & PT & TR & PB & TB -->|mutasi stok| STOK[(Saldo Stok)]
    TB -->|tiket jenis jual| JM --> AP
    AK --> AP
    AP -->|cash/transfer/deposito| KAS[(Kas)]
    AP -->|tempo| PI
    AP -->|aju kas disetujui| KAS
    KM --> KAS
    STOK & KAS & PI & T --> DB[Dashboard & Laporan]
```

**Cara membacanya:** batu masuk lewat **produksi**, diolah lewat **Terima Raw** dan **Pembentukan Base**, lalu keluar lewat **tiket Timbangan**. Tiket yang dijual diproses **Kasir**, kemudian **disetujui Super Admin**. Setelah disetujui, uangnya tercatat di **kas** (bayar langsung) atau di **piutang** (bayar belakangan).

---

## 3. Urutan login dan pekerjaan

### Tahap 0 – Persiapan (sekali di awal, **Super Admin dulu**)

Super Admin harus login lebih dulu, karena role lain membutuhkan data yang dibuatnya.

| No | Login sebagai | Menu | Yang dilakukan | Kenapa harus dulu |
|---|---|---|---|---|
| 0.1 | Super Admin | Pengguna | Membuat akun Admin Operasional dan Kasir | Tanpa akun, mereka tidak bisa login |
| 0.2 | Super Admin | Data Master → Material | Memeriksa daftar material (RAW, TNH, olahan, Base A/B, BTK). Menambah material olahan baru bila perlu | Pilihan material di form produksi dan Timbangan diambil dari sini |
| 0.3 | Super Admin | Data Master → Supplier | Menambah supplier Raw | Wajib dipilih saat Produksi Raw dari supplier |
| 0.4 | Super Admin | Data Master → Customer | Menambah customer pembeli | Wajib dipilih pada tiket **jual** |
| 0.5 | Super Admin | Data Master → Transporter | Menambah perusahaan angkutan (opsional di tiket) | |
| 0.6 | Super Admin | Target | Mengisi target produksi (tonase + rentang tanggal) | Dashboard menghitung persentase capaian dari sini |
| 0.7 | Admin Operasional | Stok → Saldo Awal | Mengisi saldo awal setiap material saat sistem mulai dipakai (sekali saja) | Agar saldo di sistem sama dengan stok fisik di lapangan |

Data master **tidak bisa dihapus**, hanya dinonaktifkan. Data yang sudah dinonaktifkan tidak muncul lagi di pilihan form, tetapi transaksi lama tetap aman.

### Tahap 1 – Produksi (setiap hari, **Admin Operasional**)

```mermaid
flowchart LR
    A[Truk dari tambang<br/>atau supplier] -->|ditimbang| B[Produksi Raw<br/>gross, tara → netto]
    B -->|netto masuk| RAW[(Main Stok: RAW)]
    C[Pengupasan tanah] -->|ditimbang| D[Produksi Tanah<br/>gross, tara → netto]
    D -->|netto masuk| TNH[(Main Stok: TNH)]
```

| No | Menu | Isian | Hasil di sistem |
|---|---|---|---|
| 1.1 | Produksi → **Produksi Raw** | Tanggal, sumber (Tambang/Supplier), nopol truk, **gross**, **tara**, jam mulai & selesai (khusus tambang), supplier (khusus supplier) | Netto = gross − tara masuk **Main Stok RAW**. Untuk sumber tambang, sistem menghitung total jam dan **produktivitas** (ton/jam) |
| 1.2 | Produksi → **Produksi Tanah** | Tanggal, **gross**, **tara** | Netto masuk **Main Stok TNH** |

Aturan penting:
- Tara tidak boleh lebih besar dari gross, dan keduanya tidak boleh negatif.
- Hanya Raw dari **tambang** yang dihitung sebagai **realisasi target**. Raw dari supplier ditampilkan terpisah.

### Tahap 2 – Pengolahan batu (**Admin Operasional**)

```mermaid
flowchart LR
    RAW[(RAW)] -->|keluar| TR[Terima Raw<br/>masuk Stone Crusher]
    TR -->|masuk| O[(Sub Stok olahan:<br/>Split, Batu Abu,<br/>Base Ayakan, dll.)]
    TNH[(TNH)] -->|keluar| PB[Pembentukan Base]
    O -->|keluar| PB
    PB -->|masuk| BASE[(Sub Stok:<br/>Base A / Base B)]
```

| No | Menu | Yang dilakukan | Aturan | Hasil |
|---|---|---|---|---|
| 2.1 | Produksi → **Terima Raw** | Satu baris per material hasil olahan, isi **gross** dan **tara** hasil timbang | Netto setiap baris = gross − tara. **Jumlah Raw yang diproses terisi otomatis** dari total netto, tidak perlu diketik | RAW berkurang sebesar total netto, setiap material olahan bertambah sebesar nettonya |
| 2.2 | Produksi → **Pembentukan Base** | Pilih produk (Base A/B), lalu isi bahan (minimal satu **Tanah** dan satu **olahan**) dengan **gross** dan **tara** | **Jumlah produk akhir terisi otomatis** dari total netto bahan | Tanah dan olahan berkurang, Base bertambah |

Jika jumlahnya tidak sama, data **tidak disimpan** dan stok tidak berubah. Inilah yang diuji whitebox WB-01 s.d. WB-03 dan WB-06 s.d. WB-09.

### Tahap 3 – Material keluar lewat Timbangan (**Admin Operasional**)

Setiap material yang keluar dari lokasi **wajib** punya tiket Timbangan.

| Jenis keluar | Artinya | Lanjut ke mana |
|---|---|---|
| **Jual** | Dibeli customer | Muncul di **Tiket Tersedia** milik Kasir (Tahap 4) |
| **Keluar** | Keluar untuk keperluan lain (dicatat di keterangan) | Selesai di sini |
| **UTM** | Dipakai untuk kebutuhan internal/UTM | Selesai di sini |

| No | Menu | Isian | Hasil |
|---|---|---|---|
| 3.1 | **Timbangan** → Tambah Tiket | Jenis keluar, tanggal, nopol, material, gross, tara, customer (wajib untuk jual), transporter (opsional), keterangan | **Nomor tiket dibuat otomatis** (0001, 0002, …) dan tampil di pesan sukses. Tulis nomor ini di kertas tiket. Netto = gross − tara, dan **stok material berkurang sebesar netto** |

Aturan penting:
- Nomor tiket tidak bisa diketik atau diubah, dan tidak pernah terpakai ulang meskipun tiketnya dihapus.
- Tiket yang **sudah diproses Kasir** dikunci: material, gross, tara, dan jenisnya tidak bisa diubah, dan tiket tidak bisa dihapus.
- **Batu Kotor (BTK)** dicatat lewat Timbangan seperti material lain, tetapi **tidak mengurangi stok** karena BTK tidak punya saldo. BTK dipantau lewat grafik "Batu Kotor keluar per hari" di dashboard.

### Tahap 4 – Penjualan (**Kasir**, lalu **Super Admin**)

```mermaid
sequenceDiagram
    actor AO as Admin Operasional
    actor K as Kasir
    actor SA as Super Admin
    participant S as Sistem

    AO->>S: Simpan tiket Timbangan jenis "Jual"
    S-->>K: Tiket muncul di Tiket Tersedia
    K->>S: Proses tiket: isi harga per ton + metode bayar
    S-->>S: Total = netto × harga, nomor JM-yyyyMMdd-NNNN, status Menunggu
    SA->>S: Approval → Periksa → Setujui / Tolak
    alt Disetujui, metode cash / transfer / deposito
        S-->>S: Kas masuk (debit) dicatat otomatis
    else Disetujui, metode tempo
        S-->>S: Piutang dibuat (belum lunas)
    else Ditolak (catatan wajib)
        S-->>K: Status Ditolak + catatan; Kasir bisa ubah lalu ajukan ulang
    end
```

| No | Login | Menu | Yang dilakukan |
|---|---|---|---|
| 4.1 | Kasir | Penjualan → **Tiket Tersedia** | Pilih tiket jual yang belum diproses. Data fisiknya (nopol, customer, material, netto) tampil dari tiket dan tidak bisa diubah |
| 4.2 | Kasir | (form proses) | Isi **harga per ton** (ketik `185000`, tampil `185.000`), lalu pilih metode: cash, transfer, deposito, atau **tempo**. Khusus tempo, isi tanggal jatuh tempo. Simpan → status **Menunggu approval** |
| 4.3 | Super Admin | **Approval** → tab Penjualan | Buka transaksi yang menunggu, periksa harganya, lalu **Setujui** atau **Tolak** (alasan wajib diisi) |
| 4.4 | Kasir | Penjualan → Jual Material | Transaksi yang ditolak bisa diubah, lalu diajukan ulang dan kembali berstatus Menunggu |
| 4.5 | Kasir | Penjualan → **Piutang** | Untuk transaksi tempo yang sudah dibayar customer: **Tandai Lunas** dan isi tanggal lunas. Piutang yang jatuh tempo ≤ 7 hari atau sudah lewat diberi sorotan |

Aturan penting:
- Transaksi yang sudah **disetujui** terkunci: tidak bisa diubah atau dihapus.
- Penolakan **tidak** mengubah tiket dan **tidak** mengubah stok, karena stok sudah berkurang sejak tiket Timbangan dibuat.
- Menandai piutang lunas **tidak** membuat baris kas otomatis. Jika uangnya masuk ke kas, Kasir mencatatnya sebagai **kas manual**.

### Tahap 5 – Kas dan aju kas (**Kasir**, lalu **Super Admin**)

| No | Login | Menu | Yang dilakukan | Hasil |
|---|---|---|---|---|
| 5.1 | Kasir | Kas → **Aju Kas** | Ajukan pengeluaran (keperluan + nominal). Nomor otomatis `AK-yyyyMMdd-NNNN`, status Menunggu | |
| 5.2 | Super Admin | **Approval** → tab Aju Kas | Setujui atau tolak (alasan wajib) | Disetujui → **kas keluar (kredit)** dicatat otomatis |
| 5.3 | Kasir | Aju Kas → Pengembalian | Jika ada sisa uang yang dikembalikan: isi nominal pengembalian (maksimal sebesar nominal aju kas) | Hanya dicatat, tidak membuat baris kas |
| 5.4 | Kasir | Kas → **Laporan Kas** | Tambah, ubah, atau hapus transaksi kas **manual** (debit/kredit) | Baris dari penjualan dan aju kas hanya bisa dilihat. Saldo kas = Σ debit − Σ kredit, ditampilkan berjalan per tanggal |

### Tahap 6 – Memantau hasil (**semua role**, terutama Super Admin)

| Halaman | Isinya |
|---|---|
| **Dashboard** | Capaian target (%), produksi Raw tambang/supplier, Tanah, produktivitas, material keluar per jenis, penjualan disetujui (material stok dan Batu Kotor dipisah), kas masuk, piutang belum lunas, jumlah transaksi menunggu approval, **kartu saldo per material**, dan 5 grafik |
| **Stok** | Saldo setiap material Main Stok dan Sub Stok, riwayat mutasi per material, dan kolom cari. Saldo negatif ditandai merah, tetapi tidak memblokir penyimpanan |
| **Laporan** | 6 laporan operasional dan 4 laporan keuangan, dengan filter periode, kolom cari, dan **Ekspor Excel (.xlsx)** |

---

## 4. Ke mana setiap transaksi memengaruhi stok

Saldo stok **selalu** dihitung dari tabel `mutasi_stok`: saldo = total masuk − total keluar. Setiap transaksi menulis mutasinya sendiri, dan ketika transaksi diubah atau dihapus, mutasinya ikut menyesuaikan.

| Transaksi | Masuk | Keluar |
|---|---|---|
| Saldo awal | Material yang dipilih | – |
| Produksi Raw | RAW sebesar netto | – |
| Produksi Tanah | TNH sebesar netto | – |
| Terima Raw | Setiap material olahan | RAW |
| Pembentukan Base | Base A / Base B | Tanah dan olahan yang dipakai |
| Tiket Timbangan (jual/keluar/UTM) | – | Material tiket sebesar netto |
| Tiket Timbangan **Batu Kotor** | – | – (tidak ada mutasi) |
| Jual Material, approval, kas, piutang | – | – (tidak memengaruhi stok) |

---

## 5. Contoh satu hari dengan angka (bisa dicoba)

Anggap semua saldo awalnya 0. Ikuti urutan ini, lalu cocokkan hasilnya dengan tabel di akhir.

| Urutan | Login | Menu | Isian | Akibat |
|---|---|---|---|---|
| 1 | Admin Operasional | Produksi Raw | Tambang, gross **412**, tara **12**, 07:00–16:00 | Netto 400 → RAW **+400**. Total jam 9,00, produktivitas 44,44 ton/jam |
| 2 | Admin Operasional | Produksi Tanah | Gross **70**, tara **10** | Netto 60 → TNH **+60** |
| 3 | Admin Operasional | Terima Raw | Base Ayakan gross 130 tara 10, Split gross 110 tara 10, Batu Abu gross 90 tara 10 | Netto 120 + 100 + 80 → jumlah Raw otomatis **300**. RAW **−300**, BAY **+120**, SPL **+100**, ABU **+80** |
| 4 | Admin Operasional | Pembentukan Base | Base A ← Tanah gross 25 tara 5 + Base Ayakan gross 40 tara 10 | Netto 20 + 30 → produk otomatis **50**. TNH **−20**, BAY **−30**, BSA **+50** |
| 5 | Admin Operasional | Timbangan | Jual, Split, customer CV Contoh, gross **30**, tara **10** | Tiket **0001**, netto 20 → SPL **−20** |
| 6 | Admin Operasional | Timbangan | Jual, Batu Kotor, customer Umum, gross **28,4**, tara **10** | Tiket **0002**, netto 18,40. Stok **tidak** berubah |
| 7 | Kasir | Tiket Tersedia → proses 0001 | Harga **185.000**, metode **Cash** | JM-…-0001, total **Rp 3.700.000**, status Menunggu |
| 8 | Kasir | Tiket Tersedia → proses 0002 | Harga **60.000**, metode **Tempo**, jatuh tempo 7 hari lagi | JM-…-0002, total **Rp 1.104.000**, status Menunggu |
| 9 | Kasir | Aju Kas | Beli solar, **Rp 500.000** | AK-…-0001, status Menunggu |
| 10 | Super Admin | Approval → Penjualan | Setujui JM-…-0001 dan JM-…-0002 | 0001 → **kas masuk Rp 3.700.000**. 0002 → **piutang Rp 1.104.000** (belum lunas) |
| 11 | Super Admin | Approval → Aju Kas | Setujui AK-…-0001 | **Kas keluar Rp 500.000** |

### Hasil yang seharusnya terlihat

**Halaman Stok / kartu saldo di Dashboard:**

| Material | Perhitungan | Saldo |
|---|---|---:|
| RAW | 400 − 300 | 100,00 |
| TNH | 60 − 20 | 40,00 |
| BAY (Base Ayakan) | 120 − 30 | 90,00 |
| SPL (Split) | 100 − 20 | 80,00 |
| ABU (Batu Abu) | 80 | 80,00 |
| BSA (Base A) | 50 | 50,00 |
| BTK (Batu Kotor) | tidak punya saldo | tidak tampil |

**Laporan Kas:** debit Rp 3.700.000, kredit Rp 500.000, saldo **Rp 3.200.000**.

**Piutang:** 1 belum lunas, Rp 1.104.000 (bersorot karena jatuh tempo ≤ 7 hari).

**Dashboard:**
- Penjualan disetujui Rp 4.804.000 (material stok Rp 3.700.000 + Batu Kotor Rp 1.104.000).
- Kas masuk Rp 3.700.000.
- Menunggu approval 0.
- Grafik Batu Kotor menunjukkan 18,40 ton jual pada hari itu.

**Laporan → Ekspor Excel:** setiap laporan berisi angka yang sama dengan tabel di layar.

---

## 6. Status yang perlu dikenali

| Data | Status | Siapa yang mengubah | Bisa diubah/dihapus? |
|---|---|---|---|
| Jual Material | Menunggu → **Disetujui** / **Ditolak** | Super Admin | Menunggu dan Ditolak: bisa (Kasir). Disetujui: **tidak** |
| Aju Kas | Menunggu → **Disetujui** / **Ditolak** | Super Admin | Hanya saat Menunggu |
| Piutang | Belum lunas → **Lunas** | Kasir | Hanya ditandai lunas |
| Tiket Timbangan | Belum diproses → **Sudah diproses Kasir** | Otomatis saat Kasir memproses | Sudah diproses: data fisik terkunci, tidak bisa dihapus |

---

## 7. Ringkasan urutan

1. **Super Admin:** akun, data master, target.
2. **Admin Operasional:** saldo awal (sekali), lalu setiap hari mengisi Produksi Raw/Tanah, Terima Raw, Pembentukan Base, dan tiket Timbangan.
3. **Kasir:** memproses tiket jual menjadi Jual Material, serta mengajukan aju kas.
4. **Super Admin:** menyetujui atau menolak penjualan dan aju kas.
5. **Kasir:** menandai piutang lunas, mencatat kas manual, mengajukan ulang transaksi yang ditolak.
6. **Semua:** memantau Dashboard, Stok, dan Laporan (ekspor Excel).

Aturan bisnis lengkap (BR-01 s.d. BR-34) ada di [SPESIFIKASI_SISTEM.md](SPESIFIKASI_SISTEM.md). Langkah uji per role ada di [PANDUAN_UJI_MANUAL.md](PANDUAN_UJI_MANUAL.md).
