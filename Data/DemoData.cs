using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using ProyekAkhir.Helpers;
using ProyekAkhir.Models.Entities;
using ProyekAkhir.Models.Enums;
using ProyekAkhir.Services;

namespace ProyekAkhir.Data;

// Data contoh untuk demo sidang (Fase 10.3), terpisah dari SeedData dan bisa dihapus.
//   dotnet run -- demo isi     mengisi data demo 1 Sep – 25 Okt 2026
//   dotnet run -- demo hapus   menghapus data demo saja; data lain tidak disentuh
// Penanda data demo: nomor tiket "DEMO-", keterangan diawali "[Demo]", dan nama mitra di daftar di bawah.
// Transaksi yang memengaruhi stok dibuat lewat service aplikasi agar mutasinya sama dengan input lewat form.
// Raw (Batu Kotor) dijual langsung: tiket Rabu & Sabtu, kebanyakan ke customer "Umum"; memakai pengacak sendiri
// agar data demo lain tetap sama dengan versi sebelumnya.
public static class DemoData
{
    private const string Penanda = "[Demo]";
    private const string AwalanTiket = "DEMO-";
    private static readonly DateOnly Mulai = new(2026, 9, 1);
    private static readonly DateOnly Selesai = new(2026, 10, 25);

    private static readonly (string Nama, string Telepon, string Alamat)[] Customers =
    {
        ("CV Maju Jaya Konstruksi", "0761 555 101", "Jl. Soekarno-Hatta No. 12, Pekanbaru"),
        ("PT Karya Beton Nusantara", "0761 555 202", "Jl. Arifin Achmad No. 45, Pekanbaru"),
        ("CV Sinar Bangun Mandiri", "0812 7000 303", "Jl. Raya Bangkinang Km 5, Kampar"),
        ("PT Lintas Jalan Andalas", "0761 555 404", "Jl. Tuanku Tambusai No. 8, Pekanbaru"),
        ("Toko Bangunan Sejahtera", "0813 7100 505", "Jl. Pasar Air Tiris, Kampar"),
    };

    // Pembeli perorangan Raw (Batu Kotor), seperti "UMUM" di rekap Excel perusahaan
    private const string CustomerUmum = "Umum";

    // Harga Raw (Batu Kotor) per ton (Rp), ditetapkan pimpinan
    private const decimal HargaRaw = 60_000;

    private static readonly (string Nama, string Telepon, string Alamat)[] Suppliers =
    {
        ("PT Sumber Batu Abadi", "0761 555 606", "Jl. Lintas Riau–Sumbar Km 70, Kampar"),
        ("CV Andesit Kampar Lestari", "0812 7000 707", "Desa Pulau Gadang, XIII Koto Kampar"),
    };

    private static readonly (string Nama, string Telepon)[] Transporters =
    {
        ("CV Angkutan Rimba Jaya", "0812 7000 808"),
        ("UD Truk Bersama", "0813 7100 909"),
    };

    // Harga jual per ton (Rp) per kode material
    private static readonly Dictionary<string, decimal> Harga = new()
    {
        ["BAY"] = 125_000, ["ABU"] = 95_000, ["SPL"] = 185_000, ["KLS"] = 165_000,
        ["BRJ"] = 150_000, ["RHL"] = 105_000, ["BSA"] = 135_000, ["BSB"] = 128_000,
    };

    // Pembagian hasil olahan Terima Raw (jumlah = 1)
    private static readonly (string Kode, decimal Porsi)[] PorsiOlahan =
    {
        ("BAY", 0.35m), ("ABU", 0.20m), ("SPL", 0.25m), ("KLS", 0.10m), ("BRJ", 0.05m), ("RHL", 0.05m),
    };

    private static readonly string[] KeperluanAjuKas =
    {
        "Solar alat berat", "Sparepart excavator", "Konsumsi lembur operator", "Oli dan pelumas", "Perbaikan conveyor crusher",
    };

    public static async Task JalankanAsync(IServiceProvider services, string perintah)
    {
        using var scope = services.CreateScope();
        var sp = scope.ServiceProvider;
        var db = sp.GetRequiredService<ApplicationDbContext>();

        switch (perintah)
        {
            case "isi":
                if (await db.Timbangan.AnyAsync(t => t.NomorTiket.StartsWith(AwalanTiket)))
                {
                    Console.WriteLine("Data demo sudah ada. Jalankan 'dotnet run -- demo hapus' dulu jika ingin mengisi ulang.");
                    return;
                }

                await new Pengisi(sp).IsiAsync();
                break;
            case "hapus":
                await HapusAsync(db);
                break;
            default:
                Console.WriteLine("Perintah demo: 'isi' atau 'hapus'.");
                break;
        }
    }

    // ---------- Hapus ----------

    private static async Task HapusAsync(ApplicationDbContext db)
    {
        await using var trx = await db.Database.BeginTransactionAsync();

        var tiket = await db.Timbangan.Where(t => t.NomorTiket.StartsWith(AwalanTiket)).Select(t => t.Id).ToListAsync();
        var jual = await db.JualMaterial.Where(j => tiket.Contains(j.TimbanganId)).Select(j => j.Id).ToListAsync();
        var ajuKas = await db.AjuKas.Where(a => a.Keterangan.StartsWith(Penanda)).Select(a => a.Id).ToListAsync();
        var raw = await db.ProduksiRaw.Where(p => p.Keterangan != null && p.Keterangan.StartsWith(Penanda)).Select(p => p.Id).ToListAsync();
        var tanah = await db.ProduksiTanah.Where(p => p.Keterangan != null && p.Keterangan.StartsWith(Penanda)).Select(p => p.Id).ToListAsync();
        var terima = await db.TerimaRaw.Where(t => t.Keterangan != null && t.Keterangan.StartsWith(Penanda)).Select(t => t.Id).ToListAsync();
        var bentuk = await db.PembentukanBase.Where(p => p.Keterangan != null && p.Keterangan.StartsWith(Penanda)).Select(p => p.Id).ToListAsync();

        var kas = await db.LapKas.Where(k =>
                (k.JualMaterialId != null && jual.Contains(k.JualMaterialId.Value)) ||
                (k.AjuKasId != null && ajuKas.Contains(k.AjuKasId.Value)) ||
                (k.JualMaterialId == null && k.AjuKasId == null && k.Keterangan.StartsWith(Penanda)))
            .ExecuteDeleteAsync();
        var piutang = await db.Piutang.Where(p => jual.Contains(p.JualMaterialId)).ExecuteDeleteAsync();
        await db.JualMaterial.Where(j => jual.Contains(j.Id)).ExecuteDeleteAsync();
        await db.AjuKas.Where(a => ajuKas.Contains(a.Id)).ExecuteDeleteAsync();

        var mutasi = await db.MutasiStok.Where(m => m.SumberId != null && (
                (m.SumberTipe == SumberTipe.Timbangan && tiket.Contains(m.SumberId.Value)) ||
                (m.SumberTipe == SumberTipe.ProduksiRaw && raw.Contains(m.SumberId.Value)) ||
                (m.SumberTipe == SumberTipe.ProduksiTanah && tanah.Contains(m.SumberId.Value)) ||
                (m.SumberTipe == SumberTipe.TerimaRaw && terima.Contains(m.SumberId.Value)) ||
                (m.SumberTipe == SumberTipe.PembentukanBase && bentuk.Contains(m.SumberId.Value))))
            .ExecuteDeleteAsync();

        // Detail Terima Raw dan Pembentukan Base ikut terhapus (cascade)
        await db.Timbangan.Where(t => tiket.Contains(t.Id)).ExecuteDeleteAsync();
        await db.PembentukanBase.Where(p => bentuk.Contains(p.Id)).ExecuteDeleteAsync();
        await db.TerimaRaw.Where(t => terima.Contains(t.Id)).ExecuteDeleteAsync();
        await db.ProduksiTanah.Where(p => tanah.Contains(p.Id)).ExecuteDeleteAsync();
        await db.ProduksiRaw.Where(p => raw.Contains(p.Id)).ExecuteDeleteAsync();
        var target = await db.Targets.Where(t => t.Keterangan != null && t.Keterangan.StartsWith(Penanda)).ExecuteDeleteAsync();

        // Mitra demo hanya dihapus jika tidak lagi dipakai data lain
        var namaCustomer = Customers.Select(c => c.Nama).Append(CustomerUmum).ToList();
        var namaSupplier = Suppliers.Select(s => s.Nama).ToList();
        var namaTransporter = Transporters.Select(t => t.Nama).ToList();
        var mitra = await db.Customers.Where(c => namaCustomer.Contains(c.Nama) && !db.Timbangan.Any(t => t.CustomerId == c.Id)).ExecuteDeleteAsync()
            + await db.Suppliers.Where(s => namaSupplier.Contains(s.Nama) && !db.ProduksiRaw.Any(p => p.SupplierId == s.Id)).ExecuteDeleteAsync()
            + await db.Transporters.Where(t => namaTransporter.Contains(t.Nama) && !db.Timbangan.Any(x => x.TransporterId == t.Id)).ExecuteDeleteAsync();

        await trx.CommitAsync();
        Console.WriteLine($"Data demo dihapus: {raw.Count} produksi Raw, {tanah.Count} produksi Tanah, {terima.Count} Terima Raw, " +
            $"{bentuk.Count} Pembentukan Base, {tiket.Count} tiket, {jual.Count} Jual Material, {piutang} piutang, {ajuKas.Count} aju kas, " +
            $"{kas} baris kas, {mutasi} mutasi stok, {target} target, {mitra} mitra.");
    }

    // ---------- Isi ----------

    private sealed class Pengisi
    {
        private readonly IServiceProvider _sp;
        private readonly ApplicationDbContext _db;
        private readonly IHttpContextAccessor _http;
        private readonly Random _acak = new(20261026); // tetap, agar data demo selalu sama
        private readonly Random _acakBtk = new(20261027); // Raw (Batu Kotor) terpisah agar urutan _acak tidak bergeser

        // Saldo dari transaksi demo saja, agar data demo sendiri tidak pernah membuat stok negatif
        private readonly Dictionary<string, decimal> _saldo = new();
        private readonly HashSet<string> _nomorJual = new();
        private readonly HashSet<string> _nomorAjuKas = new();
        private Dictionary<string, Material> _material = new();
        private List<Customer> _customers = new();
        private Customer _umum = null!;
        private List<Supplier> _suppliers = new();
        private List<Transporter> _transporters = new();
        private long _superAdmin, _admin, _kasir;
        private int _jumlahTiket, _jumlahJual, _jumlahAjuKas, _jumlahBatuKotor;

        public Pengisi(IServiceProvider sp)
        {
            _sp = sp;
            _db = sp.GetRequiredService<ApplicationDbContext>();
            _http = sp.GetRequiredService<IHttpContextAccessor>();
        }

        public async Task IsiAsync()
        {
            _superAdmin = await IdRoleAsync(Role.SuperAdmin);
            _admin = await IdRoleAsync(Role.AdminOperasional);
            _kasir = await IdRoleAsync(Role.Kasir);
            _material = await _db.Materials.ToDictionaryAsync(m => m.Kode);
            _nomorJual.UnionWith(await _db.JualMaterial.Select(j => j.NomorTransaksi).ToListAsync());
            _nomorAjuKas.UnionWith(await _db.AjuKas.Select(a => a.NomorPengajuan).ToListAsync());

            Sebagai(_admin);
            await MitraAsync();
            await TargetAsync();

            Sebagai(_kasir);
            await KasManualAsync(Mulai, JenisKas.Debit, 75_000_000, "Setoran modal kerja dari kantor pusat");

            for (var hari = Mulai; hari <= Selesai; hari = hari.AddDays(1))
            {
                if (hari.DayOfWeek == DayOfWeek.Sunday)
                {
                    continue;
                }

                await HariOperasionalAsync(hari);
                _db.ChangeTracker.Clear();
            }

            Sebagai(_kasir);
            await KasManualAsync(new DateOnly(2026, 9, 30), JenisKas.Kredit, 3_250_000, "Pembayaran listrik site September");
            await KasManualAsync(new DateOnly(2026, 10, 10), JenisKas.Kredit, 1_850_000, "Pembelian alat tulis dan tinta printer");
            await KasManualAsync(new DateOnly(2026, 10, 15), JenisKas.Debit, 25_000_000, "Tambahan modal kerja dari kantor pusat");

            _http.HttpContext = null;
            Console.WriteLine($"Data demo diisi ({Mulai:dd/MM/yyyy} – {Selesai:dd/MM/yyyy}): {_jumlahTiket} tiket Timbangan, " +
                $"{_jumlahJual} Jual Material, {_jumlahAjuKas} aju kas, {_jumlahBatuKotor} tiket Raw (Batu Kotor). Saldo demo per material: " +
                string.Join(", ", _saldo.OrderBy(s => s.Key).Select(s => $"{s.Key} {s.Value:0.00}")));
        }

        private async Task HariOperasionalAsync(DateOnly hari)
        {
            var dow = hari.DayOfWeek;

            // Produksi (Admin Operasional)
            Sebagai(_admin);
            await ProduksiRawTambangAsync(hari);
            if (dow is DayOfWeek.Tuesday or DayOfWeek.Friday)
            {
                await ProduksiRawSupplierAsync(hari);
            }

            if (dow is DayOfWeek.Monday or DayOfWeek.Wednesday or DayOfWeek.Friday)
            {
                await ProduksiTanahAsync(hari);
            }

            await TerimaRawAsync(hari);
            if (dow is DayOfWeek.Tuesday or DayOfWeek.Thursday)
            {
                await PembentukanBaseAsync(hari, "BSA", "BAY");
            }
            else if (dow == DayOfWeek.Saturday)
            {
                await PembentukanBaseAsync(hari, "BSB", "ABU");
            }

            // Material keluar; tiket jual langsung diproses Kasir lalu diputuskan Super Admin
            var jumlah = _acak.Next(2, 5);
            for (var i = 1; i <= jumlah; i++)
            {
                Sebagai(_admin);
                var tiket = await TiketAsync(hari, i);
                if (tiket?.JenisKeluar == JenisKeluar.Jual)
                {
                    await JualMaterialAsync(tiket, _acak);
                }
            }

            if (dow is DayOfWeek.Wednesday or DayOfWeek.Saturday)
            {
                await BatuKotorAsync(hari);
            }

            if (dow == DayOfWeek.Monday)
            {
                await AjuKasAsync(hari);
            }
        }

        // Tugas 12.6: gross/tara demo dari netto, tanpa pengacak: setiap rit truk memuat ±25 ton, berat kosong 9,5 ton
        private static (decimal Gross, decimal Tara) Timbang(decimal netto)
        {
            var tara = Math.Ceiling(netto / 25) * 9.5m;
            return (netto + tara, tara);
        }

        private async Task ProduksiRawTambangAsync(DateOnly hari)
        {
            var mulai = _acak.Next(2) == 0 ? new TimeOnly(7, 0) : new TimeOnly(7, 30);
            var data = new ProduksiRaw
            {
                Tanggal = hari,
                Sumber = SumberRaw.Tambang,
                Nopol = _acak.Next(2) == 0 ? "BM 9011 TB" : "BM 9012 TB",
                Gross = Ton(330, 520), // netto dulu; tara ditambahkan di bawah tanpa pengacak (data demo lama tetap)
                JamMulai = mulai,
                JamSelesai = mulai.AddMinutes(_acak.Next(16, 20) * 30),
                Keterangan = $"{Penanda} Produksi tambang shift pagi",
            };
            (data.Gross, data.Tara) = Timbang(data.Gross);
            await _sp.GetRequiredService<ProduksiRawService>().SimpanAsync(data);
            Tambah("RAW", data.Tonase);
        }

        private async Task ProduksiRawSupplierAsync(DateOnly hari)
        {
            var data = new ProduksiRaw
            {
                Tanggal = hari,
                Sumber = SumberRaw.Supplier,
                SupplierId = _suppliers[_acak.Next(_suppliers.Count)].Id,
                Nopol = Nopol(),
                Gross = Ton(150, 260),
                Keterangan = $"{Penanda} Pembelian Raw dari supplier",
            };
            (data.Gross, data.Tara) = Timbang(data.Gross);
            await _sp.GetRequiredService<ProduksiRawService>().SimpanAsync(data);
            Tambah("RAW", data.Tonase);
        }

        private async Task ProduksiTanahAsync(DateOnly hari)
        {
            var data = new ProduksiTanah { Tanggal = hari, Gross = Ton(90, 160), Keterangan = $"{Penanda} Pengupasan lapisan tanah" };
            (data.Gross, data.Tara) = Timbang(data.Gross);
            await _sp.GetRequiredService<ProduksiTanahService>().SimpanAsync(data);
            Tambah("TNH", data.Tonase);
        }

        // Sebagian besar Raw hari itu masuk Stone Crusher, dibagi ke enam material olahan
        private async Task TerimaRawAsync(DateOnly hari)
        {
            var tonaseRaw = Math.Min(Saldo("RAW"), Ton(300, 470));
            if (tonaseRaw < 50)
            {
                return;
            }

            var baris = new List<BarisDetail>();
            var sisa = tonaseRaw;
            for (var i = 0; i < PorsiOlahan.Length; i++)
            {
                var (kode, porsi) = PorsiOlahan[i];
                var ton = i == PorsiOlahan.Length - 1 ? sisa : PembulatanTonase.Bulatkan(tonaseRaw * porsi);
                sisa -= ton;
                baris.Add(BarisTimbang(kode, KategoriMaterial.Olahan, ton));
            }

            var header = new TerimaRaw { Tanggal = hari, TonaseRaw = tonaseRaw, Keterangan = $"{Penanda} Proses Stone Crusher" };
            await _sp.GetRequiredService<TerimaRawService>().SimpanAsync(header, baris);
            Tambah("RAW", -tonaseRaw);
            foreach (var (kode, _) in PorsiOlahan)
            {
                Tambah(kode, baris.Single(b => b.MaterialId == _material[kode].Id).Tonase);
            }
        }

        // Baris detail dengan gross/tara (Tugas 12.7); netto tetap sama sehingga saldo demo tidak berubah
        private BarisDetail BarisTimbang(string kode, KategoriMaterial kategori, decimal netto)
        {
            var (gross, tara) = Timbang(netto);
            return new BarisDetail(_material[kode].Id, kategori, netto, gross, tara);
        }

        // Base = Tanah + satu material olahan (BR-09, BR-10)
        private async Task PembentukanBaseAsync(DateOnly hari, string kodeBase, string kodeOlahan)
        {
            var tanah = Math.Min(PembulatanTonase.Bulatkan(Saldo("TNH") * 0.5m), Ton(40, 70));
            var olahan = Math.Min(PembulatanTonase.Bulatkan(Saldo(kodeOlahan) * 0.4m), Ton(50, 90));
            if (tanah < 10 || olahan < 10)
            {
                return;
            }

            var baris = new List<BarisDetail>
            {
                BarisTimbang("TNH", KategoriMaterial.Tanah, tanah),
                BarisTimbang(kodeOlahan, KategoriMaterial.Olahan, olahan),
            };
            var header = new PembentukanBase
            {
                Tanggal = hari,
                MaterialBaseId = _material[kodeBase].Id,
                TonaseHasil = tanah + olahan,
                Keterangan = $"{Penanda} Pencampuran {kodeBase}",
            };
            await _sp.GetRequiredService<PembentukanBaseService>().SimpanAsync(header, KategoriMaterial.Base, baris);
            Tambah("TNH", -tanah);
            Tambah(kodeOlahan, -olahan);
            Tambah(kodeBase, tanah + olahan);
        }

        // Jual 75%, Keluar 15%, UTM 10%; netto tidak melebihi separuh saldo demo material itu
        private async Task<Timbangan?> TiketAsync(DateOnly hari, int urut)
        {
            var pilihan = Harga.Keys.Where(k => Saldo(k) >= 30).ToList();
            if (pilihan.Count == 0)
            {
                return null;
            }

            var kode = pilihan[_acak.Next(pilihan.Count)];
            var peluang = _acak.Next(100);
            var jenis = peluang < 75 ? JenisKeluar.Jual : peluang < 90 ? JenisKeluar.Keluar : JenisKeluar.Utm;
            var netto = Math.Min(Ton(12, 30), PembulatanTonase.Bulatkan(Saldo(kode) * 0.5m));
            var tara = Ton(9, 12);

            var data = new Timbangan
            {
                NomorTiket = $"{AwalanTiket}{hari:yyMMdd}-{urut:00}",
                Tanggal = hari,
                Nopol = Nopol(),
                TransporterId = _acak.Next(3) == 0 ? null : _transporters[_acak.Next(_transporters.Count)].Id,
                CustomerId = jenis == JenisKeluar.Jual ? _customers[_acak.Next(_customers.Count)].Id : null,
                MaterialId = _material[kode].Id,
                Gross = tara + netto,
                Tara = tara,
                JenisKeluar = jenis,
                Keterangan = jenis switch
                {
                    JenisKeluar.Keluar => $"{Penanda} Perbaikan jalan tambang",
                    JenisKeluar.Utm => $"{Penanda} Pengiriman ke PT UTM",
                    _ => null,
                },
            };
            await _sp.GetRequiredService<TimbanganService>().SimpanAsync(data);
            Tambah(kode, -data.Netto);
            _jumlahTiket++;
            return data;
        }

        // Raw (Batu Kotor) dijual langsung dari Main Stok: 1–2 tiket; jual 80% (kebanyakan ke "Umum"), keluar 10%, UTM 10%.
        // Netto tidak melebihi separuh saldo demo RAW.
        private async Task BatuKotorAsync(DateOnly hari)
        {
            var jumlah = _acakBtk.Next(1, 3);
            for (var i = 1; i <= jumlah; i++)
            {
                Sebagai(_admin);
                var peluang = _acakBtk.Next(100);
                var jenis = peluang < 80 ? JenisKeluar.Jual : peluang < 90 ? JenisKeluar.Keluar : JenisKeluar.Utm;
                var netto = Math.Min(Ton(_acakBtk, 14, 26), PembulatanTonase.Bulatkan(Saldo("RAW") * 0.5m));
                if (netto < 5)
                {
                    return;
                }

                var tara = Ton(_acakBtk, 9, 12);
                var data = new Timbangan
                {
                    NomorTiket = $"{AwalanTiket}{hari:yyMMdd}-B{i}",
                    Tanggal = hari,
                    Nopol = Nopol(_acakBtk),
                    CustomerId = jenis == JenisKeluar.Jual
                        ? (_acakBtk.Next(100) < 70 ? _umum : _customers[_acakBtk.Next(_customers.Count)]).Id
                        : null,
                    MaterialId = _material["RAW"].Id,
                    Gross = tara + netto,
                    Tara = tara,
                    JenisKeluar = jenis,
                    Keterangan = jenis switch
                    {
                        JenisKeluar.Keluar => $"{Penanda} Timbunan jalan hauling",
                        JenisKeluar.Utm => $"{Penanda} Pengiriman ke PT UTM",
                        _ => $"{Penanda} Batu Kotor",
                    },
                };
                await _sp.GetRequiredService<TimbanganService>().SimpanAsync(data);
                Tambah("RAW", -data.Netto);
                _jumlahTiket++;
                _jumlahBatuKotor++;
                if (jenis == JenisKeluar.Jual)
                {
                    await JualMaterialAsync(data, _acakBtk);
                }
            }
        }

        // Kasir memproses tiket di hari yang sama; Super Admin memutuskan esok harinya.
        // Tiket 23–25 Okt dibiarkan menunggu agar dashboard dan halaman Approval berisi.
        // acak: _acak untuk tiket biasa, _acakBtk untuk Raw (Batu Kotor)
        private async Task JualMaterialAsync(Timbangan tiket, Random acak)
        {
            Sebagai(_kasir);
            var kode = _material.Values.Single(m => m.Id == tiket.MaterialId).Kode;
            var peluang = acak.Next(100);
            var metode = peluang < 40 ? MetodeBayar.Cash : peluang < 75 ? MetodeBayar.Transfer : peluang < 80 ? MetodeBayar.Deposito : MetodeBayar.Tempo;
            var harga = Harga.GetValueOrDefault(kode, HargaRaw);
            var data = new JualMaterial
            {
                NomorTransaksi = NomorBerikutnya(_nomorJual, NomorTransaksi.JualMaterial, tiket.Tanggal),
                TimbanganId = tiket.Id,
                HargaSatuan = harga,
                TotalHarga = JualMaterialValidator.HitungTotal(tiket.Netto, harga),
                MetodeBayar = metode,
                TanggalJatuhTempo = metode == MetodeBayar.Tempo ? tiket.Tanggal.AddDays(30) : null,
                Status = StatusApproval.Pending,
            };
            _db.JualMaterial.Add(data);
            await _db.SaveChangesAsync();
            await WaktuAsync(_db.JualMaterial.Where(j => j.Id == data.Id), tiket.Tanggal, 10);
            _jumlahJual++;

            if (tiket.Tanggal >= new DateOnly(2026, 10, 23))
            {
                return;
            }

            var putus = tiket.Tanggal.AddDays(1);
            Sebagai(_superAdmin);
            if (acak.Next(100) < 6)
            {
                data.Status = StatusApproval.Rejected;
                data.CatatanReject = "Harga satuan tidak sesuai daftar harga customer.";
                data.ApprovedBy = _superAdmin;
                data.ApprovedAt = Utc(putus, 9);
                await _db.SaveChangesAsync();
                return;
            }

            data.Status = StatusApproval.Approved;
            data.ApprovedBy = _superAdmin;
            data.ApprovedAt = Utc(putus, 9);
            if (metode == MetodeBayar.Tempo)
            {
                // Sebagian piutang yang sudah jatuh tempo dilunasi, sisanya dibiarkan agar ada yang tersorot
                var jatuhTempo = data.TanggalJatuhTempo!.Value;
                var lunas = jatuhTempo <= new DateOnly(2026, 10, 20) && acak.Next(100) < 70;
                _db.Piutang.Add(new Piutang
                {
                    JualMaterialId = data.Id,
                    Nominal = data.TotalHarga,
                    TanggalJatuhTempo = jatuhTempo,
                    Status = lunas ? StatusPiutang.Lunas : StatusPiutang.BelumLunas,
                    TanggalLunas = lunas ? jatuhTempo.AddDays(-acak.Next(0, 4)) : null,
                    UpdatedBy = lunas ? _kasir : null,
                });
            }
            else
            {
                _db.LapKas.Add(new LapKas
                {
                    Tanggal = putus,
                    Jenis = JenisKas.Debit,
                    Nominal = data.TotalHarga,
                    Keterangan = $"Penjualan {data.NomorTransaksi}",
                    JualMaterialId = data.Id,
                });
            }

            await _db.SaveChangesAsync();
        }

        // Satu pengajuan tiap Senin; disetujui esok harinya, satu ditolak, dua terakhir menunggu
        private async Task AjuKasAsync(DateOnly hari)
        {
            Sebagai(_kasir);
            var nominal = _acak.Next(15, 91) * 50_000m;
            var data = new AjuKas
            {
                NomorPengajuan = NomorBerikutnya(_nomorAjuKas, NomorTransaksi.AjuKas, hari),
                Tanggal = hari,
                Keterangan = $"{Penanda} {KeperluanAjuKas[_jumlahAjuKas % KeperluanAjuKas.Length]}",
                Nominal = nominal,
                Status = StatusApproval.Pending,
            };
            _db.AjuKas.Add(data);
            await _db.SaveChangesAsync();
            await WaktuAsync(_db.AjuKas.Where(a => a.Id == data.Id), hari, 8);
            _jumlahAjuKas++;

            if (hari >= new DateOnly(2026, 10, 19))
            {
                return;
            }

            var putus = hari.AddDays(1);
            Sebagai(_superAdmin);
            data.ApprovedBy = _superAdmin;
            data.ApprovedAt = Utc(putus, 9);
            if (_jumlahAjuKas == 3)
            {
                data.Status = StatusApproval.Rejected;
                data.CatatanReject = "Gunakan stok sparepart di gudang terlebih dahulu.";
                await _db.SaveChangesAsync();
                return;
            }

            data.Status = StatusApproval.Approved;
            _db.LapKas.Add(new LapKas
            {
                Tanggal = putus,
                Jenis = JenisKas.Kredit,
                Nominal = nominal,
                Keterangan = $"Aju kas {data.NomorPengajuan}: {data.Keterangan}",
                AjuKasId = data.Id,
            });
            await _db.SaveChangesAsync();

            // Sebagian dana dikembalikan (BR-25)
            if (_acak.Next(100) < 40)
            {
                Sebagai(_kasir);
                data.TanggalRefund = hari.AddDays(4);
                data.NominalRefund = Math.Round(nominal * _acak.Next(5, 21) / 100m / 1000m) * 1000m;
                await _db.SaveChangesAsync();
            }
        }

        private async Task KasManualAsync(DateOnly tanggal, JenisKas jenis, decimal nominal, string keterangan)
        {
            _db.LapKas.Add(new LapKas { Tanggal = tanggal, Jenis = jenis, Nominal = nominal, Keterangan = $"{Penanda} {keterangan}" });
            await _db.SaveChangesAsync();
        }

        private async Task MitraAsync()
        {
            foreach (var (nama, telepon, alamat) in Customers)
            {
                _customers.Add(await _db.Customers.FirstOrDefaultAsync(c => c.Nama == nama)
                    ?? _db.Customers.Add(new Customer { Nama = nama, Telepon = telepon, Alamat = alamat }).Entity);
            }

            _umum = await _db.Customers.FirstOrDefaultAsync(c => c.Nama == CustomerUmum)
                ?? _db.Customers.Add(new Customer { Nama = CustomerUmum }).Entity;

            foreach (var (nama, telepon, alamat) in Suppliers)
            {
                _suppliers.Add(await _db.Suppliers.FirstOrDefaultAsync(s => s.Nama == nama)
                    ?? _db.Suppliers.Add(new Supplier { Nama = nama, Telepon = telepon, Alamat = alamat }).Entity);
            }

            foreach (var (nama, telepon) in Transporters)
            {
                _transporters.Add(await _db.Transporters.FirstOrDefaultAsync(t => t.Nama == nama)
                    ?? _db.Transporters.Add(new Transporter { Nama = nama, Telepon = telepon }).Entity);
            }

            await _db.SaveChangesAsync();
        }

        // Target September dan Oktober, hanya jika rentangnya belum dipakai target lain (BR-27)
        private async Task TargetAsync()
        {
            Sebagai(_superAdmin);
            var targetService = _sp.GetRequiredService<TargetService>();
            foreach (var (mulai, selesai, ton) in new[]
            {
                (new DateOnly(2026, 9, 1), new DateOnly(2026, 9, 30), 10_000m),
                (new DateOnly(2026, 10, 1), new DateOnly(2026, 10, 31), 11_000m),
            })
            {
                if (await targetService.CekRentangAsync(mulai, selesai, null) is null)
                {
                    _db.Targets.Add(new Target { TanggalMulai = mulai, TanggalSelesai = selesai, TonaseTarget = ton, Keterangan = $"{Penanda} Target produksi Raw tambang" });
                }
            }

            await _db.SaveChangesAsync();
        }

        // ---------- Pembantu ----------

        // Menjalankan langkah berikutnya atas nama pengguna ini, agar created_by / updated_by terisi wajar
        private void Sebagai(long idPengguna)
        {
            _http.HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, idPengguna.ToString()) }, "Demo")),
            };
        }

        // created_at diisi otomatis dengan waktu sekarang; untuk demo disesuaikan dengan tanggal transaksi
        private static Task WaktuAsync<T>(IQueryable<T> baris, DateOnly tanggal, int jamWib) where T : class =>
            baris.ExecuteUpdateAsync(s => s.SetProperty(e => EF.Property<DateTime>(e, "CreatedAt"), Utc(tanggal, jamWib)));

        private static DateTime Utc(DateOnly tanggal, int jamWib) =>
            DateTime.SpecifyKind(tanggal.ToDateTime(new TimeOnly(jamWib, 0)).AddHours(-7), DateTimeKind.Utc);

        private static string NomorBerikutnya(HashSet<string> terpakai, string prefix, DateOnly tanggal)
        {
            var nomor = NomorTransaksi.Berikutnya(prefix, tanggal, terpakai);
            terpakai.Add(nomor);
            return nomor;
        }

        private async Task<long> IdRoleAsync(Role role) =>
            await _db.Users.Where(u => u.Role == role && u.IsActive).OrderBy(u => u.Id).Select(u => u.Id).FirstOrDefaultAsync() is var id and > 0
                ? id
                : throw new InvalidOperationException($"Belum ada akun aktif ber-role {role}. Buat akunnya dulu lewat halaman Pengguna.");

        private decimal Ton(int min, int max) => Ton(_acak, min, max);

        private static decimal Ton(Random acak, int min, int max) => PembulatanTonase.Bulatkan(min + (decimal)acak.NextDouble() * (max - min));

        private string Nopol() => Nopol(_acak);

        private static string Nopol(Random acak) => $"BM {acak.Next(8000, 9999)} {(char)('A' + acak.Next(26))}{(char)('A' + acak.Next(26))}";

        private decimal Saldo(string kode) => _saldo.GetValueOrDefault(kode);

        private void Tambah(string kode, decimal ton) => _saldo[kode] = Saldo(kode) + ton;
    }
}
