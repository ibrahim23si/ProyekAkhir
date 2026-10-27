// Form dengan baris dinamis (Terima Raw, Pembentukan Base).
// Hanya membantu tampilan: tambah/hapus baris dan total berjalan. Validasi final tetap di server.
//
// Pemakaian di view:
//   <div data-baris-dinamis data-prefix="Detail" data-target="TonaseRaw" data-total="total-olahan" data-selisih="selisih-olahan"
//        data-teks-kurang="Belum dibagi" data-teks-lebih="Kelebihan">
//     <tbody data-baris-wadah> ... baris dengan input data-field="MaterialId" / data-field="Tonase" ... </tbody>
//     <template data-baris-template> ... satu baris kosong ... </template>
//     <button type="button" data-baris-tambah>Tambah baris</button>
//   </div>
// Setiap baris punya tombol [data-baris-hapus].
(function () {
    const formatAngka = new Intl.NumberFormat('id-ID', { minimumFractionDigits: 2, maximumFractionDigits: 2 });

    function angka(input) {
        const nilai = parseFloat(input && input.value);
        return isNaN(nilai) ? 0 : nilai;
    }

    document.querySelectorAll('[data-baris-dinamis]').forEach(function (blok) {
        const prefix = blok.dataset.prefix;
        const wadah = blok.querySelector('[data-baris-wadah]');
        const template = blok.querySelector('[data-baris-template]');
        const target = document.getElementById(blok.dataset.target);
        const total = document.getElementById(blok.dataset.total);
        const selisih = document.getElementById(blok.dataset.selisih);

        // Nama input disusun ulang agar model binding menerima Detail[0], Detail[1], ...
        function urutkanNama() {
            wadah.querySelectorAll('tr').forEach(function (baris, i) {
                baris.querySelectorAll('[data-field]').forEach(function (input) {
                    input.name = prefix + '[' + i + '].' + input.dataset.field;
                });
                const nomor = baris.querySelector('[data-baris-nomor]');
                if (nomor) {
                    nomor.textContent = i + 1;
                }
            });
        }

        function hitung() {
            let jumlah = 0;
            wadah.querySelectorAll('[data-field="Tonase"]').forEach(function (input) {
                jumlah += angka(input);
            });
            // Pembulatan 2 desimal seperti di server
            jumlah = Math.round(jumlah * 100) / 100;
            const beda = Math.round((jumlah - angka(target)) * 100) / 100;

            total.textContent = formatAngka.format(jumlah);
            // Tugas 12.2: tulis apa yang harus dilakukan, bukan angka selisih bertanda
            if (angka(target) === 0 && jumlah === 0) {
                selisih.textContent = '';
                selisih.className = '';
            } else if (beda === 0) {
                selisih.textContent = 'Sudah sesuai';
                selisih.className = 'badge text-bg-success';
            } else {
                selisih.textContent = (beda < 0 ? blok.dataset.teksKurang : blok.dataset.teksLebih) + ' ' + formatAngka.format(Math.abs(beda)) + ' ton';
                selisih.className = 'badge text-bg-warning';
            }
        }

        blok.querySelector('[data-baris-tambah]').addEventListener('click', function () {
            wadah.appendChild(template.content.cloneNode(true));
            urutkanNama();
            hitung();
        });

        wadah.addEventListener('click', function (e) {
            const tombol = e.target.closest('[data-baris-hapus]');
            if (!tombol) {
                return;
            }
            // Minimal satu baris tetap ada di form
            if (wadah.querySelectorAll('tr').length > 1) {
                tombol.closest('tr').remove();
            } else {
                tombol.closest('tr').querySelectorAll('[data-field]').forEach(function (input) { input.value = ''; });
            }
            urutkanNama();
            hitung();
        });

        wadah.addEventListener('input', hitung);
        target.addEventListener('input', hitung);

        urutkanNama();
        hitung();
    });
})();
