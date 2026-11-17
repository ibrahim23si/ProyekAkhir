
using System.Globalization;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using ProyekAkhir.Data;
using ProyekAkhir.Helpers;
using ProyekAkhir.Services;

var builder = WebApplication.CreateBuilder(args);

// MVC. Semua halaman wajib login, kecuali yang diberi [AllowAnonymous]
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AuthorizeFilter());

    // Pesan model binding bawaan ASP.NET dalam Bahasa Indonesia (Tugas 15.6), mis. isian angka berisi huruf.
    // Pesan ini juga dipakai validasi di browser (atribut data-val-number).
    var pesan = options.ModelBindingMessageProvider;
    pesan.SetValueMustBeANumberAccessor(nama => $"{nama} harus berupa angka.");
    pesan.SetAttemptedValueIsInvalidAccessor((nilai, nama) => $"Nilai '{nilai}' tidak valid untuk {nama}.");
    pesan.SetUnknownValueIsInvalidAccessor(nama => $"Nilai yang diisi untuk {nama} tidak valid.");
    pesan.SetValueIsInvalidAccessor(nilai => $"Nilai '{nilai}' tidak valid.");
    pesan.SetValueMustNotBeNullAccessor(_ => "Isian ini wajib diisi.");
    pesan.SetMissingBindRequiredValueAccessor(nama => $"{nama} wajib diisi.");
    pesan.SetMissingKeyOrValueAccessor(() => "Isian ini wajib diisi.");
    pesan.SetMissingRequestBodyRequiredValueAccessor(() => "Data yang dikirim tidak lengkap.");
    pesan.SetNonPropertyAttemptedValueIsInvalidAccessor(nilai => $"Nilai '{nilai}' tidak valid.");
    pesan.SetNonPropertyUnknownValueIsInvalidAccessor(() => "Nilai yang diisi tidak valid.");
    pesan.SetNonPropertyValueMustBeANumberAccessor(() => "Isian ini harus berupa angka.");
});

// Login dengan cookie
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Akun/Login";
        options.LogoutPath = "/Akun/Logout";
        options.AccessDeniedPath = "/Akun/AksesDitolak";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        // Akun nonaktif / role berubah langsung keluar
        options.Events.OnValidatePrincipal = ValidasiSesi.PeriksaAsync;
    });

// Session menyimpan jawaban CAPTCHA login (Iterasi 5, BR-37). Disimpan di memori server:
// bila aplikasi restart, kode yang sedang tampil kedaluwarsa dan pengguna mengetik kode baru.
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.Cookie.Name = ".ProyekAkhir.Sesi";
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.IdleTimeout = TimeSpan.FromMinutes(20);
});

// Dipakai ApplicationDbContext untuk mengisi created_by / updated_by
builder.Services.AddHttpContextAccessor();

// Koneksi PostgreSQL
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// Services berisi aturan bisnis (spesifikasi bagian 4)
builder.Services.AddScoped<TargetService>();
builder.Services.AddScoped<StokService>();
builder.Services.AddScoped<ProduksiRawService>();
builder.Services.AddScoped<ProduksiTanahService>();
builder.Services.AddScoped<TerimaRawService>();
builder.Services.AddScoped<PembentukanBaseService>();
builder.Services.AddScoped<TimbanganService>();
builder.Services.AddScoped<NomorTransaksiService>();
builder.Services.AddScoped<JualMaterialService>();
builder.Services.AddScoped<ApprovalService>();
builder.Services.AddScoped<PiutangService>();
builder.Services.AddScoped<AjuKasService>();
builder.Services.AddScoped<KasService>();
builder.Services.AddScoped<DashboardService>();
builder.Services.AddScoped<LaporanService>();
// Kode CAPTCHA acak; integration test menggantinya dengan kode tetap (Fase 14)
builder.Services.AddSingleton<PembuatKodeCaptcha>();

var app = builder.Build();

// Isi data awal (material dan Super Admin) jika belum ada
await SeedData.JalankanAsync(app.Services);

// Data demo sidang: "dotnet run -- demo isi" / "dotnet run -- demo hapus", lalu berhenti tanpa menyalakan web
if (args.Length >= 2 && args[0] == "demo")
{
    await DemoData.JalankanAsync(app.Services, args[1]);
    return;
}

// Header keamanan (CSP, anti-clickjacking, dll.) untuk semua respons, termasuk file statis dan halaman error.
// Dipasang paling awal agar berlaku untuk semua middleware sesudahnya (Fase 14, Helpers/HeaderKeamanan.cs).
app.UseHeaderKeamanan();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Respons 4xx tanpa isi (404 alamat salah, 400 dari BadRequest) ditampilkan sebagai halaman berbahasa Indonesia
app.UseStatusCodePagesWithReExecute("/Home/Status", "?kode={0}");

app.UseHttpsRedirection();

// Model binding selalu memakai InvariantCulture (titik = desimal), sesuai input type="number".
// Tanpa ini, server berbahasa Indonesia membaca "5000.50" sebagai 500050.
// Tampilan angka tetap format Indonesia lewat Helpers/Format.cs.
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(CultureInfo.InvariantCulture),
    SupportedCultures = new[] { CultureInfo.InvariantCulture },
    SupportedUICultures = new[] { CultureInfo.InvariantCulture },
});

app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();

// Agar project ProyekAkhir.Tests bisa menjalankan aplikasi lewat WebApplicationFactory<Program> (Fase 14)
public partial class Program;
