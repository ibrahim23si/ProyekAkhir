// Grafik dashboard (dipindah dari skrip inline, Tugas 14.1 agar lolos CSP script-src 'self').
// Data dari server dibaca dari blok <script type="application/json" id="data-dashboard">;
// blok itu hanya data (tidak dijalankan browser), angka sudah dihitung di DashboardService.
(function () {
    const sumber = document.getElementById('data-dashboard');
    if (!sumber || !window.Chart) {
        return;
    }
    const data = JSON.parse(sumber.textContent);

    const angka = new Intl.NumberFormat('id-ID', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
    const rupiah = v => 'Rp ' + angka.format(v);
    const biru = '#0d6efd', hijau = '#198754', oranye = '#fd7e14', merah = '#dc3545', abu = '#6c757d';
    const tooltip = format => ({ callbacks: { label: c => `${c.dataset.label ?? c.label}: ${format(c.parsed.y ?? c.parsed)}` } });

    new Chart(document.getElementById('grafik-raw'), {
        type: 'bar',
        data: {
            labels: data.hari,
            datasets: [
                { label: 'Tambang', data: data.rawTambang, backgroundColor: biru },
                { label: 'Supplier', data: data.rawSupplier, backgroundColor: oranye },
            ],
        },
        options: {
            scales: { x: { stacked: true }, y: { stacked: true, beginAtZero: true } },
            plugins: { tooltip: tooltip(v => angka.format(v) + ' ton') },
        },
    });

    new Chart(document.getElementById('grafik-penjualan'), {
        type: 'line',
        data: {
            labels: data.hari,
            datasets: [{ label: 'Penjualan', data: data.penjualan, borderColor: hijau, backgroundColor: hijau, tension: 0.2 }],
        },
        options: {
            scales: { y: { beginAtZero: true, ticks: { callback: v => rupiah(v) } } },
            plugins: { legend: { display: false }, tooltip: tooltip(rupiah) },
        },
    });

    // Saldo negatif diberi warna merah (BR-32)
    new Chart(document.getElementById('grafik-saldo'), {
        type: 'bar',
        data: {
            labels: data.material,
            datasets: [{ label: 'Saldo', data: data.saldo, backgroundColor: data.saldo.map(v => v < 0 ? merah : biru) }],
        },
        options: { plugins: { legend: { display: false }, tooltip: tooltip(v => angka.format(v) + ' ton') } },
    });

    new Chart(document.getElementById('grafik-keluar'), {
        type: 'doughnut',
        data: {
            labels: data.jenis,
            datasets: [{ data: data.keluar, backgroundColor: [hijau, abu, oranye] }],
        },
        options: { plugins: { tooltip: tooltip(v => angka.format(v) + ' ton') } },
    });
})();
