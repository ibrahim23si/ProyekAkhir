# Instruksi Copilot – ProyekAkhir

Sebelum mengerjakan tugas apa pun di repository ini:

1. Baca `CLAUDE.md` (konteks, lingkungan, aturan keamanan database).
2. Baca `docs/SPESIFIKASI_SISTEM.md` (aturan kerja, aturan bisnis BR-xx, model data, rencana fase).

Ringkasan aturan:
- Gunakan Bahasa Indonesia untuk penjelasan dan teks antarmuka.
- Kerjakan satu fase dalam satu waktu, lalu jalankan `dotnet build` setelah setiap perubahan.
- Jangan mengubah skema di luar bagian 5 spesifikasi tanpa persetujuan.
- Jangan menghapus database, container, volume, atau migration yang sudah diterapkan.
- Jangan mengisi hasil pengujian Black Box atau UAT.
