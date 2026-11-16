// Isian rupiah dengan titik ribuan (Tugas 12.1).
// Pemakaian di view: <input ... type="number" data-rupiah />
// Isian asli disembunyikan dan tetap dikirim ke server sebagai angka biasa (1250000.50);
// yang diketik pengguna adalah isian teks bertitik ribuan (1.250.000,50). Tanpa JavaScript isian asli tetap dipakai.
(function () {
    // "1250000.5" -> "1.250.000,5"
    function tampil(bulat, desimal) {
        const ribuan = bulat.replace(/\B(?=(\d{3})+(?!\d))/g, '.');
        return desimal === null ? ribuan : ribuan + ',' + desimal;
    }

    // Teks yang diketik -> { bulat, desimal }: titik diabaikan, koma = desimal (maks. 2 angka)
    function urai(teks) {
        const koma = teks.indexOf(',');
        const bulat = (koma < 0 ? teks : teks.slice(0, koma)).replace(/\D/g, '').replace(/^0+(?=\d)/, '');
        const desimal = koma < 0 ? null : teks.slice(koma + 1).replace(/\D/g, '').slice(0, 2);
        return { bulat: bulat, desimal: desimal };
    }

    document.querySelectorAll('input[data-rupiah]').forEach(function (asli) {
        const teks = document.createElement('input');
        teks.type = 'text';
        teks.inputMode = 'decimal';
        teks.autocomplete = 'off';
        teks.className = asli.className;
        teks.readOnly = asli.readOnly;
        teks.placeholder = 'contoh: 1.250.000';

        // Nilai awal dari server memakai titik desimal (InvariantCulture)
        if (asli.value !== '') {
            const [b, d] = asli.value.split('.');
            teks.value = tampil(b, d && Number(d) !== 0 ? d : null);
        }

        // Label tetap mengarah ke isian yang diketik
        teks.id = asli.id + '-tampil';
        document.querySelectorAll('label[for="' + asli.id + '"]').forEach(function (l) { l.htmlFor = teks.id; });

        asli.type = 'hidden';
        asli.insertAdjacentElement('afterend', teks);

        teks.addEventListener('input', function () {
            // Posisi kursor dihitung dari jumlah angka/koma di sebelah kirinya
            const kiri = teks.value.slice(0, teks.selectionStart).replace(/[^\d,]/g, '').length;
            const u = urai(teks.value);
            teks.value = u.bulat === '' && u.desimal === null ? '' : tampil(u.bulat || '0', u.desimal);

            let pos = 0;
            for (let hitung = 0; pos < teks.value.length && hitung < kiri; pos++) {
                if (/[\d,]/.test(teks.value[pos])) {
                    hitung++;
                }
            }
            teks.setSelectionRange(pos, pos);

            asli.value = u.bulat === '' && u.desimal === null ? '' : (u.bulat || '0') + (u.desimal ? '.' + u.desimal : '');
            // Skrip halaman (mis. total Jual Material) mendengarkan isian asli
            asli.dispatchEvent(new Event('input', { bubbles: true }));
        });
    });
})();

// Netto berjalan Produksi Raw/Tanah (Tugas 12.6).
// Pemakaian di view: <input id="netto" readonly data-netto-gross="Gross" data-netto-tara="Tara" />
// Hanya tampilan; netto final dihitung server.
(function () {
    const formatAngka = new Intl.NumberFormat('id-ID', { minimumFractionDigits: 2, maximumFractionDigits: 2 });

    document.querySelectorAll('input[data-netto-gross]').forEach(function (netto) {
        const gross = document.getElementById(netto.dataset.nettoGross);
        const tara = document.getElementById(netto.dataset.nettoTara);

        function hitung() {
            const g = parseFloat(gross.value);
            const t = parseFloat(tara.value);
            if (isNaN(g) || isNaN(t)) {
                netto.value = '';
                netto.classList.remove('is-invalid');
                return;
            }
            const n = Math.round((g - t) * 100) / 100;
            netto.value = formatAngka.format(n);
            netto.classList.toggle('is-invalid', n < 0);
        }

        gross.addEventListener('input', hitung);
        tara.addEventListener('input', hitung);
        hitung();
    });
})();

// Tampilkan/sembunyikan password (Tugas 13.1).
// Pemakaian di view: <button type="button" data-tampil-password="IdIsianPassword" hidden>…</button>
// Tombol disembunyikan di HTML dan baru dimunculkan di sini, jadi tanpa JavaScript tidak ada tombol mati.
(function () {
    document.querySelectorAll('button[data-tampil-password]').forEach(function (tombol) {
        const isian = document.getElementById(tombol.dataset.tampilPassword);
        const mata = tombol.querySelector('[data-ikon="mata"]');
        const mataCoret = tombol.querySelector('[data-ikon="mata-coret"]');
        if (!isian) {
            return;
        }

        tombol.hidden = false;
        tombol.addEventListener('click', function () {
            const tampil = isian.type === 'password';
            isian.type = tampil ? 'text' : 'password';
            const label = tampil ? 'Sembunyikan password' : 'Tampilkan password';
            tombol.setAttribute('aria-pressed', tampil ? 'true' : 'false');
            tombol.setAttribute('aria-label', label);
            tombol.title = label;
            mata.classList.toggle('d-none', tampil);
            mataCoret.classList.toggle('d-none', !tampil);
            isian.focus();
        });
    });
})();

// Ganti gambar CAPTCHA tanpa memuat ulang halaman (Tugas 13.5).
// Pemakaian di view: <a href="(halaman login)" data-ganti-captcha="IdGambar" data-isian-captcha="IdIsian">Ganti kode</a>
(function () {
    document.querySelectorAll('a[data-ganti-captcha]').forEach(function (tautan) {
        const gambar = document.getElementById(tautan.dataset.gantiCaptcha);
        const isian = document.getElementById(tautan.dataset.isianCaptcha);
        if (!gambar) {
            return;
        }

        tautan.addEventListener('click', function (e) {
            e.preventDefault();
            // Parameter waktu agar browser tidak memakai gambar lama dari cache
            gambar.src = gambar.src.split('?')[0] + '?t=' + Date.now();
            if (isian) {
                isian.value = '';
                isian.focus();
            }
        });
    });
})();

// Lebar progress bar dari atribut data-persen (Tugas 14.2).
// Pemakaian di view: <div class="progress-bar" data-persen="42.5"></div>
// Atribut style="width: …" diblokir CSP style-src 'self', sedangkan gaya yang diatur JavaScript tidak.
// Tanpa JavaScript bar kosong, tetapi persentase tetap tampil sebagai teks di atasnya.
(function () {
    document.querySelectorAll('[data-persen]').forEach(function (bar) {
        const persen = Math.min(Math.max(parseFloat(bar.dataset.persen) || 0, 0), 100);
        bar.style.width = persen + '%';
    });
})();
