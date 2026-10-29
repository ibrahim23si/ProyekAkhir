# Pesan untuk Claude: revisi Laporan Akhir PA setelah draf 23

Halo Claude. Saya Baim. Tolong sesuaikan **Laporan Akhir PA draf 23** saya (Sistem Informasi Operasional Produksi dan Penjualan Batu Andesit, PT. Inti Teknosarana Bangun, RAD Tahap 2) dengan aplikasi yang sudah dibangun. Pesan ini disusun oleh Claude yang mengerjakan kode aplikasinya. Isinya: perubahan rancangan yang sudah saya putuskan dan sudah diterapkan di aplikasi sejak draf 23.

Aturan kerja:
- Jangan mengarang nomor subbab, tabel, gambar, atau kasus uji. Cari di naskah bagian yang membahas hal tersebut. Kalau tidak ketemu, atau kalau perubahan bertentangan dengan bagian lain, tanyakan ke saya.
- Pertahankan gaya bahasa dan format laporan yang sudah ada.
- Setelah selesai, beri saya daftar bagian yang diubah (subbab/tabel/lampiran dan ringkasan perubahannya).

---

## 1. Perubahan utama: Batu Kotor = Raw (keputusan 29/10/2026)

### Apa yang berubah
Di draf 23, Batu Kotor dirancang sebagai **material tersendiri (BTK)** dengan kelompok **`non_stok`**:
- dijual lewat Timbangan, tetapi tidak masuk Main Stok maupun Sub Stok;
- tidak pernah membuat mutasi stok (aturan **BR-34**, kasus uji **T085**).

Rancangan itu **tidak masuk akal**: Batu Kotor dijual padahal tidak pernah dicatat masuk. Setelah dicek ke kondisi lapangan, **"Raw" adalah istilah untuk Batu Kotor**. Jadi keduanya barang yang sama.

### Rancangan yang berlaku sekarang
- **Tidak ada material Batu Kotor tersendiri.** Material BTK dan kelompok `non_stok` dihapus dari sistem.
- Material **RAW** bernama tampil **"Raw (Batu Kotor)"**, kelompok `main`, kategori `raw`.
- **Masuk:** Batu Kotor masuk lewat **Produksi Raw** (dari tambang atau supplier, ditimbang gross/tara) ke **Main Stok RAW**. Ini proses yang sudah ada.
- **Diolah:** sebagian RAW diproses Stone Crusher lewat **Terima Raw** menjadi material olahan (Sub Stok). Ini juga sudah ada.
- **Dijual/keluar langsung:** Batu Kotor yang dijual langsung tanpa diolah dicatat sebagai **tiket Timbangan bermaterial RAW** (jenis jual, keluar, atau UTM). Tiket ini **mengurangi Main Stok RAW sebesar netto**, sama seperti material lain (BR-15).
- Tiket jual RAW diproses Kasir lewat Jual Material, lalu disetujui Super Admin seperti biasa. Harganya per ton. Pembeli perorangan memakai customer **"Umum"** dari data master.

### Bagian laporan yang perlu disesuaikan
1. **Proses To-Be (subbab 3.1.5) dan Penyesuaian Rancangan RAD Tahap 2 (subbab 3.2.4):**
   - Hapus uraian Batu Kotor sebagai material di luar Main/Sub Stok.
   - Ganti dengan: Batu Kotor = Raw, masuk lewat Produksi Raw, dan bisa dijual langsung lewat Timbangan yang mengurangi stok Raw.
   - Kalimat "sebelumnya Batu Kotor dicatat per rit tanpa timbangan; pada sistem wajib ditimbang dan harganya per ton" boleh tetap dipakai sebagai latar belakang As-Is → To-Be.
2. **Aturan bisnis BR-34** (kalau tercantum di laporan): hapus, atau tandai tidak berlaku. Pengecualian pada **BR-15** ("kecuali material non_stok tidak membuat mutasi") juga dihapus. BR-15 kini berlaku untuk semua material.
3. **Aturan saldo stok (BR-32/BR-33 atau yang setara):** hapus kalimat bahwa material `non_stok` tidak dihitung atau tidak ditampilkan. Semua material (Main dan Sub) dihitung.
4. **Kamus data (Lampiran B), tabel `materials`:**
   - Kolom `kelompok`: nilainya `main | sub` (tanpa `non_stok`).
   - Kolom `kategori`: nilainya `raw | tanah | olahan | base` (tanpa `batu_kotor`).
   - Data awal: hapus baris **BTK – Batu Kotor**, dan ubah nama RAW menjadi **"Raw (Batu Kotor)"**.
5. **Use case scenario (Lampiran A):**
   - Pada skenario Timbangan / material keluar dan Jual Material, ganti contoh "tiket Batu Kotor tanpa mengurangi stok" menjadi "tiket material Raw (Batu Kotor), stok Raw berkurang".
   - Pada skenario Kelola Data Master Material: material yang dikunci hanya Raw dan Tanah (bukan Batu Kotor lagi).
6. **Rancangan pengujian (subbab 3.4):**
   - Kasus uji **T085** ("tiket Batu Kotor tersimpan sebagai Jual Material tanpa mengubah saldo") **dihapus**. Kalau ingin tetap ada kasus uji Batu Kotor, ganti dengan: *"Tiket jual material Raw (Batu Kotor) tersimpan dan saldo Raw berkurang sebesar netto"*, dengan hasil diharapkan *saldo Raw berkurang, transaksi dapat diproses Kasir dan disetujui Super Admin*.
   - Tabel whitebox (WB-01 s.d. WB-09) **tidak berubah**.
7. **Rancangan dashboard:**
   - Hapus **grafik "Batu Kotor keluar per hari"**.
   - Hapus rincian kartu penjualan **"Material stok / Batu Kotor"**. Kartu penjualan cukup menampilkan total rupiah dan ton yang disetujui.
   - Grafik yang tersisa ada empat: Produksi Raw harian, Penjualan harian, Saldo stok per material, Material keluar per jenis. Batu Kotor sudah terwakili di kartu dan grafik saldo Raw.
8. **Rancangan laporan:** pada laporan Jual Material, hapus filter **Kelompok (Semua / Material stok / Batu Kotor)** dan kolom "Kelompok". Filter yang tersisa adalah periode, status, dan kolom cari.

---

## 2. Perubahan lain sejak draf 23 (cek apakah sudah masuk laporan)

Semua ini sudah diterapkan di aplikasi atas keputusan saya. Sesuaikan bila laporan masih memakai rancangan lama.

| Tanggal | Perubahan | Dampak ke laporan |
|---|---|---|
| 27/10/2026 | **Ekspor laporan ke Excel (.xlsx)** menggantikan CSV. File berisi judul laporan, nama perusahaan, periode, header tebal, angka dan tanggal berformat, serta baris total | Ganti semua penyebutan "ekspor CSV" menjadi "ekspor Excel (.xlsx)" |
| 27/10/2026 | **Kolom cari** di halaman Laporan (hasil ekspor ikut tersaring), Stok, dan Approval | Tambahkan pada rancangan antarmuka / fitur bila dibahas |
| 27/10/2026 | **Titik ribuan otomatis** pada isian rupiah (harga per ton, nominal kas, aju kas, pengembalian dana) | Opsional, untuk rancangan antarmuka |
| 28/10/2026 | **Nomor tiket Timbangan dibuat otomatis** oleh sistem (0001, 0002, …; dari sequence database), tidak bisa diketik atau diubah, dan tidak dipakai ulang | Aturan nomor tiket (BR-13): nomor tidak lagi diinput pengguna. Kasus uji **T025 dan T074–T075** (input nomor tiket ganda) tidak bisa terjadi lagi lewat form. Ubah menjadi "nomor tiket dibuat otomatis dan unik" atau tandai tidak berlaku. WB-04/WB-05 tetap berlaku |
| 28/10/2026 | **Produksi Raw dan Produksi Tanah** diinput sebagai **gross dan tara**. Netto = gross − tara dihitung otomatis, dan netto inilah yang masuk stok | Kamus data `produksi_raw` dan `produksi_tanah`: tambah kolom `gross` dan `tara` NUMERIC(12,2); `tonase` = netto. Aturan: tidak negatif, tara ≤ gross. Sesuaikan use case dan kasus uji produksi |
| 29/10/2026 | **Terima Raw dan Pembentukan Base**: setiap baris detail diisi **gross dan tara**, netto per baris dihitung otomatis. Jumlah Raw yang diproses (Terima Raw) dan jumlah produk akhir (Pembentukan Base) **tidak diketik lagi**, tetapi otomatis = total netto baris | Kamus data `terima_raw_detail` dan `pembentukan_base_detail`: tambah kolom `gross` dan `tara`; `tonase` = netto. Pesan "Total hasil olahan harus sama dengan jumlah Raw yang diproses" dan "Jumlah produk akhir harus sama dengan jumlah seluruh bahan" tidak bisa muncul lagi lewat form karena totalnya otomatis. Kasus uji blackbox terkait (**T028–T030, T071**) perlu disesuaikan. Aturannya tetap diperiksa di server, jadi **WB-01 s.d. WB-03 dan WB-08 s.d. WB-09 tetap berlaku** |

---

## 3. Ringkasan alur sistem yang benar (untuk dicocokkan dengan diagram)

1. **Super Admin:** kelola pengguna, data master (material, supplier, customer termasuk "Umum", transporter), dan target.
2. **Admin Operasional:**
   - Produksi Raw (Batu Kotor) dan Produksi Tanah dengan gross/tara, masuk Main Stok.
   - Terima Raw (RAW → olahan, gross/tara per baris).
   - Pembentukan Base (Tanah + olahan → Base A/B, gross/tara per baris).
   - Tiket Timbangan (jual/keluar/UTM, nomor otomatis), yang mengurangi stok material tiket, termasuk RAW.
3. **Kasir:** memproses tiket jual menjadi Jual Material (harga per ton dan metode bayar cash/transfer/deposito/tempo), mengajukan aju kas, dan mencatat kas manual.
4. **Super Admin:** menyetujui atau menolak. Penjualan yang disetujui menjadi kas masuk (cash/transfer/deposito) atau piutang (tempo). Aju kas yang disetujui menjadi kas keluar.
5. **Semua role (sesuai hak akses):** dashboard, stok, dan laporan dengan ekspor Excel.

Terima kasih. Kalau ada yang ragu, tanyakan ke saya sebelum mengubah.
