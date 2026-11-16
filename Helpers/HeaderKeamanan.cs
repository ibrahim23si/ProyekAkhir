namespace ProyekAkhir.Helpers;

// Header keamanan untuk semua respons (Fase 14 – Security Testing, temuan OWASP ZAP baseline 16/11/2026).
// Semua nilai ada di satu tempat, sehingga test dan dokumen laporan mengutip sumber yang sama.
public static class HeaderKeamanan
{
    // CSP tanpa 'unsafe-inline': semua skrip dan gaya berasal dari file di wwwroot (Tugas 14.1–14.2).
    // img-src data: dibutuhkan ikon SVG bawaan Bootstrap (select, checkbox) di bootstrap.min.css.
    public const string ContentSecurityPolicy =
        "default-src 'self'; script-src 'self'; style-src 'self'; img-src 'self' data:; " +
        "frame-ancestors 'none'; form-action 'self'; base-uri 'self'; object-src 'none'";

    // Daftar header dan nilainya, urutan sama dengan tabel di docs/PESAN_PROGRES_SECURITY.md
    public static readonly IReadOnlyList<KeyValuePair<string, string>> Daftar =
    [
        new("Content-Security-Policy", ContentSecurityPolicy),
        // Anti-clickjacking untuk browser lama yang belum mengenal frame-ancestors
        new("X-Frame-Options", "DENY"),
        new("X-Content-Type-Options", "nosniff"),
        // Aplikasi tidak memakai kamera, mikrofon, lokasi, sensor, pembayaran, maupun USB
        new("Permissions-Policy",
            "accelerometer=(), camera=(), geolocation=(), gyroscope=(), magnetometer=(), microphone=(), payment=(), usb=()"),
        new("Cross-Origin-Opener-Policy", "same-origin"),
        new("Cross-Origin-Resource-Policy", "same-origin"),
        new("Cross-Origin-Embedder-Policy", "require-corp"),
        // Alamat lengkap (beserta query pencarian) tidak dikirim ke situs lain
        new("Referrer-Policy", "strict-origin-when-cross-origin"),
    ];

    // Dipasang paling awal di Program.cs. Header ditulis tepat sebelum respons dikirim (OnStarting),
    // jadi tetap ada walaupun middleware lain mengosongkan respons, mis. halaman error dan halaman status 404.
    public static IApplicationBuilder UseHeaderKeamanan(this IApplicationBuilder app) =>
        app.Use(async (context, next) =>
        {
            context.Response.OnStarting(() =>
            {
                foreach (var (nama, nilai) in Daftar)
                {
                    context.Response.Headers[nama] = nilai;
                }

                return Task.CompletedTask;
            });

            await next(context);
        });
}
