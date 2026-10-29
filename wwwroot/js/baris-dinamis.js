// Form dengan baris dinamis (Terima Raw, Pembentukan Base).
// Hanya membantu tampilan: tambah/hapus baris, netto per baris, dan total. Validasi final tetap di server.
//
// Pemakaian di view (Tugas 12.7: setiap baris diisi gross dan tara):
//   <div data-baris-dinamis data-prefix="Detail" data-target="TonaseRaw" data-total="total-olahan">
//     <tbody data-baris-wadah> ... baris dengan input data-field="MaterialId" / "Gross" / "Tara" dan sel [data-baris-netto] ... </tbody>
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

        // Netto per baris = gross − tara; isian utama (target) = total netto, seperti dihitung server
        function hitung() {
            let jumlah = 0;
            wadah.querySelectorAll('tr').forEach(function (baris) {
                const gross = baris.querySelector('[data-field="Gross"]');
                const tara = baris.querySelector('[data-field="Tara"]');
                const sel = baris.querySelector('[data-baris-netto]');
                if (gross.value === '' && tara.value === '') {
                    sel.textContent = '';
                    return;
                }
                const netto = Math.round((angka(gross) - angka(tara)) * 100) / 100;
                sel.textContent = formatAngka.format(netto);
                sel.classList.toggle('text-danger', netto < 0);
                jumlah += netto;
            });
            jumlah = Math.round(jumlah * 100) / 100;

            total.textContent = formatAngka.format(jumlah);
            target.value = formatAngka.format(jumlah);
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

        urutkanNama();
        hitung();
    });
})();
