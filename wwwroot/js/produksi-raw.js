// Form Produksi Raw (dipindah dari skrip inline, Tugas 14.1 agar lolos CSP script-src 'self').
// Isian supplier hanya untuk sumber supplier (BR-02), jam mulai/selesai hanya untuk tambang (BR-03).
// Hanya mengatur tampilan; aturan tetap divalidasi di server.
// Pemakaian di view: <div id="isian-supplier" data-nilai-supplier="Supplier"> dan <div id="isian-jam">
(function () {
    const supplier = document.getElementById('isian-supplier');
    const jam = document.getElementById('isian-jam');
    if (!supplier || !jam) {
        return;
    }

    function atur() {
        const terpilih = document.querySelector('input[name="Sumber"]:checked');
        const dariSupplier = terpilih !== null && terpilih.value === supplier.dataset.nilaiSupplier;
        supplier.hidden = !dariSupplier;
        jam.hidden = dariSupplier;
    }

    document.querySelectorAll('input[name="Sumber"]').forEach(function (r) { r.addEventListener('change', atur); });
    atur();
})();
