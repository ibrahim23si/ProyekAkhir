// Mikrointeraksi: gelombang tombol dan skeleton shimmer saat pindah halaman.
// Gaya ada di site.css; skrip ini hanya menambah/menghapus elemen dan kelas (aman untuk CSP style-src 'self').
// Tanpa JavaScript aplikasi tetap berjalan biasa, hanya tanpa animasi.
(function () {
    const kurangiGerak = window.matchMedia('(prefers-reduced-motion: reduce)');

    // Gelombang (ripple) dari titik tombol ditekan
    document.addEventListener('pointerdown', function (e) {
        const tombol = e.target.closest('.btn');
        if (!tombol || tombol.disabled || tombol.classList.contains('disabled') || kurangiGerak.matches) {
            return;
        }

        const kotak = tombol.getBoundingClientRect();
        const ukuran = Math.max(kotak.width, kotak.height) * 2;
        const riak = document.createElement('span');
        riak.className = 'riak';
        riak.setAttribute('aria-hidden', 'true');
        riak.style.width = riak.style.height = ukuran + 'px';
        riak.style.left = (e.clientX - kotak.left - ukuran / 2) + 'px';
        riak.style.top = (e.clientY - kotak.top - ukuran / 2) + 'px';
        riak.addEventListener('animationend', function () { riak.remove(); });
        tombol.appendChild(riak);
    });
})();

// Skeleton shimmer saat server sedang memproses halaman berikutnya.
// Muncul setelah jeda singkat agar halaman yang cepat tidak berkedip.
// Tautan/form bisa dikecualikan dengan atribut data-tanpa-skeleton (mis. Ekspor Excel yang hanya mengunduh file).
(function () {
    const main = document.querySelector('main[role="main"]');
    if (!main) {
        return;
    }

    const JEDA_MS = 200;
    const BATAS_MS = 15000; // pengaman bila ternyata tidak ada halaman baru (mis. unduhan)
    let jeda = null;
    let batas = null;
    let skeleton = null;

    function buatSkeleton() {
        const wadah = document.createElement('div');
        wadah.className = 'skeleton-halaman';
        wadah.hidden = true;
        wadah.setAttribute('role', 'status');

        const teks = document.createElement('span');
        teks.className = 'visually-hidden';
        teks.textContent = 'Memuat halaman…';
        wadah.appendChild(teks);

        function baris(kelas) {
            const el = document.createElement('span');
            el.className = 'skeleton-baris ' + kelas;
            el.setAttribute('aria-hidden', 'true');
            return el;
        }

        wadah.appendChild(baris('skeleton-judul'));
        wadah.appendChild(baris('skeleton-pendek'));

        const kartu = document.createElement('div');
        kartu.className = 'row g-3 my-3';
        for (let i = 0; i < 3; i++) {
            const kolom = document.createElement('div');
            kolom.className = 'col-md-4';
            kolom.appendChild(baris('skeleton-kartu'));
            kartu.appendChild(kolom);
        }
        wadah.appendChild(kartu);

        for (let i = 0; i < 6; i++) {
            wadah.appendChild(baris('skeleton-tabel'));
        }

        main.insertAdjacentElement('afterend', wadah);
        return wadah;
    }

    function tampilkan() {
        clearTimeout(jeda);
        jeda = setTimeout(function () {
            skeleton = skeleton || buatSkeleton();
            main.hidden = true;
            skeleton.hidden = false;
            batas = setTimeout(sembunyikan, BATAS_MS);
        }, JEDA_MS);
    }

    function sembunyikan() {
        clearTimeout(jeda);
        clearTimeout(batas);
        main.hidden = false;
        if (skeleton) {
            skeleton.hidden = true;
        }
    }

    // Tautan ke halaman lain di aplikasi ini
    document.addEventListener('click', function (e) {
        const tautan = e.target.closest('a[href]');
        if (!tautan || e.defaultPrevented || e.button !== 0 || e.metaKey || e.ctrlKey || e.shiftKey || e.altKey) {
            return;
        }
        if (tautan.target && tautan.target !== '_self') {
            return;
        }
        if (tautan.hasAttribute('download') || tautan.hasAttribute('data-tanpa-skeleton') || tautan.hasAttribute('data-bs-toggle')) {
            return;
        }

        const tujuan = new URL(tautan.href, location.href);
        if (tujuan.origin !== location.origin || tautan.getAttribute('href').startsWith('#')) {
            return;
        }
        // Hanya pindah jangkar di halaman yang sama
        if (tujuan.pathname === location.pathname && tujuan.search === location.search && tujuan.hash) {
            return;
        }
        tampilkan();
    });

    // Form yang benar-benar dikirim (validasi jQuery yang gagal membatalkan submit, jadi dilewati)
    document.addEventListener('submit', function (e) {
        const form = e.target;
        if (e.defaultPrevented || form.hasAttribute('data-tanpa-skeleton') || (form.target && form.target !== '_self')) {
            return;
        }
        tampilkan();
    });

    // Kembali lewat tombol Back: browser bisa memakai halaman lama dari cache, jadi isi asli dimunculkan lagi
    window.addEventListener('pageshow', sembunyikan);
})();
