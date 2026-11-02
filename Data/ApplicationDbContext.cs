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

    // Audit otomatis (F-19, NF-04). SaveChangesAsync(CancellationToken) dan SaveChanges()
    // tanpa parameter juga berakhir di dua method ini.
    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        IsiAudit();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        IsiAudit();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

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
