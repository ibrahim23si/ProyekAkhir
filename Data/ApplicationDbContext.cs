using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using ProyekAkhir.Models.Entities;
using ProyekAkhir.Services;
using ProyekAkhir.Models.Enums;

namespace ProyekAkhir.Data;

public class ApplicationDbContext : DbContext
{
    // Untuk membaca pengguna yang sedang login. Null di luar request web (seed, dotnet ef).
    private readonly IHttpContextAccessor? _httpContextAccessor;

    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        IHttpContextAccessor? httpContextAccessor = null
    ) : base(options)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    // Pengguna dan data master
    public DbSet<User> Users => Set<User>();
    public DbSet<Material> Materials => Set<Material>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Transporter> Transporters => Set<Transporter>();
    public DbSet<Target> Targets => Set<Target>();

    // Produksi dan stok
    public DbSet<ProduksiRaw> ProduksiRaw => Set<ProduksiRaw>();
    public DbSet<ProduksiTanah> ProduksiTanah => Set<ProduksiTanah>();
    public DbSet<TerimaRaw> TerimaRaw => Set<TerimaRaw>();
    public DbSet<TerimaRawDetail> TerimaRawDetail => Set<TerimaRawDetail>();
    public DbSet<PembentukanBase> PembentukanBase => Set<PembentukanBase>();
    public DbSet<PembentukanBaseDetail> PembentukanBaseDetail => Set<PembentukanBaseDetail>();
    public DbSet<MutasiStok> MutasiStok => Set<MutasiStok>();

    // Timbangan, penjualan, dan kas
    public DbSet<Timbangan> Timbangan => Set<Timbangan>();
    public DbSet<JualMaterial> JualMaterial => Set<JualMaterial>();
    public DbSet<Piutang> Piutang => Set<Piutang>();
    public DbSet<AjuKas> AjuKas => Set<AjuKas>();
    public DbSet<LapKas> LapKas => Set<LapKas>();

    // Activity log Super Admin (Iterasi 5)
    public DbSet<ActivityLog> ActivityLogs => Set<ActivityLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Unique index (UQ di Lampiran B)
        modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
        modelBuilder.Entity<Material>().HasIndex(m => m.Kode).IsUnique();
        modelBuilder.Entity<Timbangan>().HasIndex(t => t.NomorTiket).IsUnique();

        // Penghitung nomor tiket otomatis (Tugas 12.5): tidak pernah mengulang angka, aman untuk simpan bersamaan
        modelBuilder.HasSequence<long>(TiketValidator.NamaUrutan);
        modelBuilder.Entity<JualMaterial>().HasIndex(j => j.NomorTransaksi).IsUnique();
        modelBuilder.Entity<AjuKas>().HasIndex(a => a.NomorPengajuan).IsUnique();
        modelBuilder.Entity<TerimaRawDetail>().HasIndex(d => new { d.TerimaRawId, d.MaterialId }).IsUnique();
        modelBuilder.Entity<PembentukanBaseDetail>().HasIndex(d => new { d.PembentukanBaseId, d.MaterialId }).IsUnique();

        // Index pencarian mutasi: saldo per material dan mutasi per transaksi asal
        modelBuilder.Entity<MutasiStok>().HasIndex(m => new { m.MaterialId, m.Tanggal });
        modelBuilder.Entity<MutasiStok>().HasIndex(m => new { m.SumberTipe, m.SumberId });

        // Index activity log: daftar terbaru dan filter pengguna (Iterasi 5)
        modelBuilder.Entity<ActivityLog>().HasIndex(a => a.CreatedAt);
        modelBuilder.Entity<ActivityLog>().HasIndex(a => a.UserId);

        // Relasi satu ke nol-atau-satu. EF otomatis membuat unique index pada kolom FK-nya
        // (jual_material.timbangan_id, piutang.jual_material_id, lap_kas.jual_material_id, lap_kas.aju_kas_id)
        modelBuilder.Entity<Timbangan>()
            .HasOne(t => t.JualMaterial).WithOne(j => j.Timbangan)
            .HasForeignKey<JualMaterial>(j => j.TimbanganId);
        modelBuilder.Entity<JualMaterial>()
            .HasOne(j => j.Piutang).WithOne(p => p.JualMaterial)
            .HasForeignKey<Piutang>(p => p.JualMaterialId);
        modelBuilder.Entity<JualMaterial>()
            .HasOne(j => j.LapKas).WithOne(k => k.JualMaterial)
            .HasForeignKey<LapKas>(k => k.JualMaterialId);
        modelBuilder.Entity<AjuKas>()
            .HasOne(a => a.LapKas).WithOne(k => k.AjuKas)
            .HasForeignKey<LapKas>(k => k.AjuKasId);

        // Detail ke header: hapus berantai
        modelBuilder.Entity<TerimaRaw>()
            .HasMany(t => t.Detail).WithOne(d => d.TerimaRaw)
            .HasForeignKey(d => d.TerimaRawId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<PembentukanBase>()
            .HasMany(p => p.Detail).WithOne(d => d.PembentukanBase)
            .HasForeignKey(d => d.PembentukanBaseId)
            .OnDelete(DeleteBehavior.Cascade);

        // Default kolom sesuai Lampiran B
        DefaultDatabase(modelBuilder.Entity<User>().Property(u => u.IsActive), true);
        DefaultDatabase(modelBuilder.Entity<User>().Property(u => u.FailedLoginCount), 0);
        DefaultDatabase(modelBuilder.Entity<Material>().Property(m => m.IsActive), true);
        DefaultDatabase(modelBuilder.Entity<Customer>().Property(c => c.IsActive), true);
        DefaultDatabase(modelBuilder.Entity<Supplier>().Property(s => s.IsActive), true);
        DefaultDatabase(modelBuilder.Entity<Transporter>().Property(t => t.IsActive), true);
        DefaultDatabase(modelBuilder.Entity<JualMaterial>().Property(j => j.Status), StatusApproval.Pending);
        DefaultDatabase(modelBuilder.Entity<AjuKas>().Property(a => a.Status), StatusApproval.Pending);
        DefaultDatabase(modelBuilder.Entity<Piutang>().Property(p => p.Status), StatusPiutang.BelumLunas);

        // Dijalankan terakhir agar berlaku untuk semua entity dan relasi di atas
        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entity.GetProperties())
            {
                // Nama kolom snake_case: TonaseRaw -> tonase_raw
                property.SetColumnName(NamaSnakeCase.ToSnakeCase(property.Name));

                // Enum disimpan sebagai varchar(20) berisi teks snake_case
                var tipe = Nullable.GetUnderlyingType(property.ClrType) ?? property.ClrType;
                if (tipe.IsEnum)
                {
                    var converterType = typeof(EnumSnakeCaseConverter<>).MakeGenericType(tipe);
                    property.SetValueConverter((ValueConverter)Activator.CreateInstance(converterType)!);
                    property.SetMaxLength(20);
                }
            }

            // Semua FK Restrict, kecuali detail ke header yang Cascade
            foreach (var foreignKey in entity.GetForeignKeys())
            {
                var detailKeHeader =
                    (entity.ClrType == typeof(TerimaRawDetail) && foreignKey.PrincipalEntityType.ClrType == typeof(TerimaRaw)) ||
                    (entity.ClrType == typeof(PembentukanBaseDetail) && foreignKey.PrincipalEntityType.ClrType == typeof(PembentukanBase));

                if (!detailKeHeader)
                {
                    foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
                }
            }
        }
    }

    // Audit otomatis (F-19, NF-04) dan activity log (Iterasi 5, BR-38). SaveChangesAsync(CancellationToken)
    // dan SaveChanges() tanpa parameter juga berakhir di dua method ini.
    // Log ditulis setelah simpan pertama (id data baru baru ada sesudah disimpan), dalam transaksi yang sama:
    // bila log gagal disimpan, perubahan datanya ikut batal.
    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        IsiAudit();
        var calon = KumpulkanCalonLog();
        if (calon.Count == 0)
        {
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        using var trx = Database.CurrentTransaction is null ? Database.BeginTransaction() : null;
        var hasil = base.SaveChanges(acceptAllChangesOnSuccess);
        TambahLog(calon);
        base.SaveChanges(acceptAllChangesOnSuccess);
        trx?.Commit();
        return hasil;
    }

    public override async Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        IsiAudit();
        var calon = KumpulkanCalonLog();
        if (calon.Count == 0)
        {
            return await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        await using var trx = Database.CurrentTransaction is null ? await Database.BeginTransactionAsync(cancellationToken) : null;
        var hasil = await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        TambahLog(calon);
        await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        if (trx is not null)
        {
            await trx.CommitAsync(cancellationToken);
        }

        return hasil;
    }

    // Perubahan yang akan dicatat. Ubah dan hapus dibaca sebelum disimpan (nilai lama hilang setelah simpan).
    // Tambah dibaca setelah simpan: sebelum itu id dan FK ke data baru lain (mis. detail ke header) masih sementara.
    private sealed record CalonLog(EntityEntry Entry, AksiLog Aksi, string Modul, IsiLog? Isi, long? DataId);

    private List<CalonLog> KumpulkanCalonLog()
    {
        var hasil = new List<CalonLog>();

        // Tanpa pengguna login (seed, data demo, proses login) tidak dicatat
        if (IdPenggunaLogin() is null || RoleLogin() is null)
        {
            return hasil;
        }

        foreach (var entry in ChangeTracker.Entries())
        {
            AksiLog? aksi = entry.State switch
            {
                EntityState.Added => AksiLog.Tambah,
                EntityState.Modified => AksiLog.Ubah,
                EntityState.Deleted => AksiLog.Hapus,
                _ => null,
            };
            var modul = entry.Metadata.GetTableName();
            var saldoAwal = entry.Entity is MutasiStok { SumberTipe: SumberTipe.SaldoAwal };
            if (aksi is null || modul is null || !ActivityLogBuilder.DicatatModul(modul, saldoAwal))
            {
                continue;
            }

            if (aksi == AksiLog.Tambah)
            {
                hasil.Add(new CalonLog(entry, AksiLog.Tambah, modul, null, null));
                continue;
            }

            var isi = IsiLogDari(entry, aksi.Value);
            if (isi is not null)
            {
                hasil.Add(new CalonLog(entry, aksi.Value, modul, isi, IdData(entry)));
            }
        }

        return hasil;
    }

    private void TambahLog(List<CalonLog> calon)
    {
        var sekarang = DateTime.UtcNow;
        foreach (var c in calon)
        {
            var isi = (c.Isi ?? IsiLogDari(c.Entry, c.Aksi))!.Value;
            ActivityLogs.Add(new ActivityLog
            {
                UserId = IdPenggunaLogin()!.Value,
                Role = RoleLogin()!,
                Aksi = c.Aksi,
                Modul = c.Modul,
                DataId = c.DataId ?? IdData(c.Entry),
                NilaiSebelum = isi.Sebelum,
                NilaiSesudah = isi.Sesudah,
                CreatedAt = sekarang,
            });
        }
    }

    private static IsiLog? IsiLogDari(EntityEntry entry, AksiLog aksi) =>
        ActivityLogBuilder.Susun(aksi, entry.Properties.Select(p => new KolomData(
            p.Metadata.GetColumnName(),
            aksi == AksiLog.Tambah ? null : p.OriginalValue,
            aksi == AksiLog.Hapus ? null : p.CurrentValue)));

    // Mencatat aktivitas yang tidak lewat ChangeTracker, mis. approve/tolak dan tandai lunas yang memakai
    // update bersyarat (ExecuteUpdate). Baris log ikut tersimpan pada SaveChanges berikutnya, jadi pemanggil
    // menjalankannya di dalam transaksi yang sama dengan perubahannya (BR-38).
    public void CatatAktivitas<TEntity>(AksiLog aksi, long dataId,
        IReadOnlyDictionary<string, object?>? sebelum, IReadOnlyDictionary<string, object?>? sesudah)
    {
        var idPengguna = IdPenggunaLogin();
        var role = RoleLogin();
        if (idPengguna is null || role is null)
        {
            return;
        }

        ActivityLogs.Add(new ActivityLog
        {
            UserId = idPengguna.Value,
            Role = role,
            Aksi = aksi,
            Modul = Model.FindEntityType(typeof(TEntity))!.GetTableName()!,
            DataId = dataId,
            NilaiSebelum = sebelum is null ? null : ActivityLogBuilder.Json(sebelum),
            NilaiSesudah = sesudah is null ? null : ActivityLogBuilder.Json(sesudah),
            CreatedAt = DateTime.UtcNow,
        });
    }

    // Semua tabel memakai kolom id BIGINT
    private static long IdData(EntityEntry entry) => Convert.ToInt64(entry.Property("Id").CurrentValue);

    // Role saat aktivitas dilakukan (claim Role, mis. "super_admin")
    private string? RoleLogin() => _httpContextAccessor?.HttpContext?.User.FindFirstValue(ClaimTypes.Role);

    // Kolom audit tiap tabel berbeda (mis. piutang hanya punya updated_by),
    // jadi setiap kolom hanya diisi jika entity tersebut memilikinya.
    private void IsiAudit()
    {
        var sekarang = DateTime.UtcNow;
        var idPengguna = IdPenggunaLogin();

        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.State == EntityState.Added)
            {
                IsiJikaAda(entry, "CreatedAt", sekarang);
                if (idPengguna.HasValue)
                {
                    IsiJikaAda(entry, "CreatedBy", idPengguna.Value);
                }
            }
            else if (entry.State == EntityState.Modified)
            {
                IsiJikaAda(entry, "UpdatedAt", sekarang);
                if (idPengguna.HasValue)
                {
                    IsiJikaAda(entry, "UpdatedBy", idPengguna.Value);
                }

                // Data pembuatan tidak boleh berubah saat edit
                JanganUbahJikaAda(entry, "CreatedAt");
                JanganUbahJikaAda(entry, "CreatedBy");
            }
        }
    }

    // Id dari claim NameIdentifier, diisi saat login (Fase 2)
    private long? IdPenggunaLogin()
    {
        var klaim = _httpContextAccessor?.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
        return long.TryParse(klaim, out var id) ? id : null;
    }

    private static void IsiJikaAda(EntityEntry entry, string namaProperti, object nilai)
    {
        if (entry.Metadata.FindProperty(namaProperti) is not null)
        {
            entry.Property(namaProperti).CurrentValue = nilai;
        }
    }

    private static void JanganUbahJikaAda(EntityEntry entry, string namaProperti)
    {
        if (entry.Metadata.FindProperty(namaProperti) is not null)
        {
            entry.Property(namaProperti).IsModified = false;
        }
    }

    // Memasang DEFAULT di database, tetapi EF tetap selalu mengirim nilai dari aplikasi.
    // Tanpa ValueGeneratedNever, IsActive = false (nilai bawaan bool) tidak dikirim
    // sehingga database mengisinya dengan TRUE.
    private static void DefaultDatabase<T>(PropertyBuilder<T> property, T nilai)
    {
        property.HasDefaultValue(nilai).ValueGeneratedNever();
    }
}
