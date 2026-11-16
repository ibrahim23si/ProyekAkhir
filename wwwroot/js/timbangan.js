// Form Timbangan (dipindah dari skrip inline, Tugas 14.1 agar lolos CSP script-src 'self').
// Tanda wajib customer: wajib untuk Jual Material, opsional untuk jenis lain. Validasi final tetap di server.
// Netto berjalan memakai skrip bersama di site.js (data-netto-gross / data-netto-tara).
// Pemakaian di view: <div id="info-customer" data-nilai-jual="Jual">
(function () {
    const infoCustomer = document.getElementById('info-customer');
    if (!infoCustomer) {
        return;
    }

    function aturCustomer() {
        // Saat tiket terkunci, radio dinonaktifkan dan jenis dikirim lewat input tersembunyi
        const terpilih = document.querySelector('input[name="JenisKeluar"]:checked')
            || document.querySelector('input[type="hidden"][name="JenisKeluar"]');
        const jual = terpilih !== null && terpilih.value === infoCustomer.dataset.nilaiJual;
        infoCustomer.textContent = jual ? 'Wajib untuk Jual Material.' : 'Opsional untuk jenis ini.';
    }

    document.querySelectorAll('input[name="JenisKeluar"]').forEach(function (r) { r.addEventListener('change', aturCustomer); });
    aturCustomer();
})();
