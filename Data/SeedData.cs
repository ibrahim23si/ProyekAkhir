using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProyekAkhir.Models.Entities;
using ProyekAkhir.Models.Enums;

namespace ProyekAkhir.Data;

// Data awal yang wajib ada (spesifikasi bagian 5, "Seed data").
// Aman dijalankan setiap kali aplikasi start: data yang sudah ada tidak dibuat ulang.
public static class SeedData
{
    private static readonly (string Kode, string Nama, KelompokMaterial Kelompok, KategoriMaterial Kategori)[] MaterialAwal =
    {
        ("RAW", "Raw", KelompokMaterial.Main, KategoriMaterial.Raw),
        ("TNH", "Tanah", KelompokMaterial.Main, KategoriMaterial.Tanah),
        ("BAY", "Base Ayakan", KelompokMaterial.Sub, KategoriMaterial.Olahan),
        ("ABU", "Batu Abu", KelompokMaterial.Sub, KategoriMaterial.Olahan),
        ("BRJ", "Bronjong", KelompokMaterial.Sub, KategoriMaterial.Olahan),
        ("KLS", "Kelas S", KelompokMaterial.Sub, KategoriMaterial.Olahan),
        ("SPL", "Split", KelompokMaterial.Sub, KategoriMaterial.Olahan),
        ("RHL", "Raw Halus", KelompokMaterial.Sub, KategoriMaterial.Olahan),
        ("BSA", "Base A", KelompokMaterial.Sub, KategoriMaterial.Base),
        ("BSB", "Base B", KelompokMaterial.Sub, KategoriMaterial.Base),
        // Draf 23: dijual lewat Timbangan tanpa stok (BR-34)
        ("BTK", "Batu Kotor", KelompokMaterial.NonStok, KategoriMaterial.BatuKotor),
    };

    public static async Task JalankanAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(SeedData));

        await SeedMaterialAsync(db);
        await SeedSuperAdminAsync(db, config, logger);
    }

    // Material dicocokkan berdasarkan kode, hanya yang belum ada yang ditambahkan
    private static async Task SeedMaterialAsync(ApplicationDbContext db)
    {
        var kodeTersimpan = await db.Materials.Select(m => m.Kode).ToListAsync();

        foreach (var m in MaterialAwal.Where(m => !kodeTersimpan.Contains(m.Kode)))
        {
            db.Materials.Add(new Material
            {
                Kode = m.Kode,
                Nama = m.Nama,
                Kelompok = m.Kelompok,
                Kategori = m.Kategori,
                IsActive = true,
            });
        }

        await db.SaveChangesAsync();
    }

    // Email dan password dari user-secrets (Seed:SuperAdminEmail, Seed:SuperAdminPassword), tidak ditulis di kode
    private static async Task SeedSuperAdminAsync(ApplicationDbContext db, IConfiguration config, ILogger logger)
    {
        var email = config["Seed:SuperAdminEmail"]?.Trim().ToLowerInvariant();
        var password = config["Seed:SuperAdminPassword"];

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning("Seed Super Admin dilewati: Seed:SuperAdminEmail atau Seed:SuperAdminPassword belum diisi.");
            return;
        }

        if (await db.Users.AnyAsync(u => u.Email == email))
        {
            return;
        }

        var superAdmin = new User
        {
            Name = "Super Admin",
            Email = email,
            Role = Role.SuperAdmin,
            IsActive = true,
        };
        superAdmin.PasswordHash = new PasswordHasher<User>().HashPassword(superAdmin, password);

        db.Users.Add(superAdmin);
        await db.SaveChangesAsync();

        logger.LogInformation("Akun Super Admin awal dibuat: {Email}", email);
    }
}
