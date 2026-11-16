// Form Jual Material (dipindah dari skrip inline, Tugas 14.1 agar lolos CSP script-src 'self').
// Hanya tampilan: total berjalan dan isian jatuh tempo (BR-17). Validasi dan total final tetap di server.
// Pemakaian di view: <input id="total" data-netto="12.5"> (titik desimal) dan
// <div id="isian-jatuh-tempo" data-nilai-tempo="Tempo">
(function () {
    const harga = document.getElementById('HargaSatuan');
    const total = document.getElementById('total');
    const jatuhTempo = document.getElementById('isian-jatuh-tempo');
    if (!harga || !total || !jatuhTempo) {
        return;
    }

    const netto = parseFloat(total.dataset.netto);
    const formatRupiah = new Intl.NumberFormat('id-ID', { minimumFractionDigits: 2, maximumFractionDigits: 2 });

    function hitung() {
        const h = parseFloat(harga.value);
        total.value = isNaN(h) ? '' : 'Rp ' + formatRupiah.format(Math.round(netto * h * 100) / 100);
    }

    function aturJatuhTempo() {
        const terpilih = document.querySelector('input[name="MetodeBayar"]:checked');
        jatuhTempo.hidden = !(terpilih !== null && terpilih.value === jatuhTempo.dataset.nilaiTempo);
    }

    harga.addEventListener('input', hitung);
    document.querySelectorAll('input[name="MetodeBayar"]').forEach(function (r) { r.addEventListener('change', aturJatuhTempo); });
    hitung();
    aturJatuhTempo();
})();
