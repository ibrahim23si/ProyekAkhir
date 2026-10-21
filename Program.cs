
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using ProyekAkhir.Data;
using ProyekAkhir.Helpers;

var builder = WebApplication.CreateBuilder(args);

// MVC. Semua halaman wajib login, kecuali yang diberi [AllowAnonymous]
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AuthorizeFilter());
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

// Dipakai ApplicationDbContext untuk mengisi created_by / updated_by
builder.Services.AddHttpContextAccessor();

// Koneksi PostgreSQL
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

var app = builder.Build();

// Isi data awal (material dan Super Admin) jika belum ada
await SeedData.JalankanAsync(app.Services);

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
