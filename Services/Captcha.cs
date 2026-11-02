using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace ProyekAkhir.Services;

// CAPTCHA buatan sendiri di form login (Iterasi 5, BR-37), tanpa internet dan tanpa akun Google.
// Angka digambar sebagai garis SVG (bukan teks), sehingga kode tidak bisa dibaca langsung dari HTML.
// Kelas murni agar bisa diuji tanpa server.
public static class Captcha
{
    public const int PanjangKode = 5;
    public const int Lebar = 170;
    public const int Tinggi = 56;

    // Goresan tiap angka dalam kotak 10 x 16 (y ke bawah). Satu angka bisa punya beberapa goresan.
    private static readonly Dictionary<char, double[][]> Goresan = new()
    {
        ['0'] = [[2, 1, 8, 1, 9, 4, 9, 12, 8, 15, 2, 15, 1, 12, 1, 4, 2, 1]],
        ['1'] = [[3, 4, 6, 1, 6, 15], [3, 15, 9, 15]],
        ['2'] = [[1, 4, 3, 1, 7, 1, 9, 4, 9, 6, 1, 15, 9, 15]],
        ['3'] = [[1, 2, 8, 1, 4, 7, 8, 8, 9, 12, 7, 15, 1, 14]],
        ['4'] = [[7, 15, 7, 1, 1, 10, 9, 10]],
        ['5'] = [[9, 1, 2, 1, 1, 7, 6, 6, 9, 9, 9, 12, 6, 15, 1, 14]],
        ['6'] = [[8, 1, 4, 2, 1, 8, 1, 13, 3, 15, 7, 15, 9, 12, 8, 9, 5, 8, 1, 10]],
        ['7'] = [[1, 1, 9, 1, 4, 15]],
        ['8'] = [[5, 8, 2, 6, 2, 3, 4, 1, 6, 1, 8, 3, 8, 6, 5, 8, 1, 11, 1, 13, 3, 15, 7, 15, 9, 13, 9, 11, 5, 8]],
        ['9'] = [[9, 6, 5, 8, 2, 7, 1, 4, 3, 1, 7, 1, 9, 4, 9, 9, 6, 15, 2, 15]],
    };

    private static readonly string[] Warna = ["#1f3a93", "#7a1f1f", "#1e5631", "#5b2c6f", "#333333", "#7d4e00"];

    // Kode acak dari generator kriptografis (tidak bisa ditebak dari kode sebelumnya)
    public static string BuatKode()
    {
        var angka = new char[PanjangKode];
        for (var i = 0; i < angka.Length; i++)
        {
            angka[i] = (char)('0' + RandomNumberGenerator.GetInt32(10));
        }

        return new string(angka);
    }

    // Jawaban dibandingkan setelah spasi dibuang; perbandingan waktu-tetap agar tidak bisa ditebak per karakter
    public static bool Cocok(string? jawaban, string? kode)
    {
        if (string.IsNullOrEmpty(kode) || jawaban is null)
        {
            return false;
        }

        var bersih = string.Concat(jawaban.Where(c => !char.IsWhiteSpace(c)));
        return CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(bersih), Encoding.UTF8.GetBytes(kode));
    }

    // Gambar SVG kode. Random dipisah agar unit test bisa memakai seed tetap.
    public static string GambarSvg(string kode, Random acak)
    {
        var svg = new StringBuilder();
        svg.Append($"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{Lebar}\" height=\"{Tinggi}\" viewBox=\"0 0 {Lebar} {Tinggi}\">");
        svg.Append($"<rect width=\"{Lebar}\" height=\"{Tinggi}\" fill=\"#f4f1e8\"/>");

        // Titik dan garis pengganggu di belakang angka
        for (var i = 0; i < 40; i++)
        {
            svg.Append($"<circle cx=\"{A(acak.NextDouble() * Lebar)}\" cy=\"{A(acak.NextDouble() * Tinggi)}\" r=\"{A(0.6 + acak.NextDouble())}\" fill=\"#9a9a9a\"/>");
        }

        for (var i = 0; i < 4; i++)
        {
            svg.Append(Kurva(acak, "#b0b0b0", 1.2));
        }

        var lebarKotak = (Lebar - 20) / (double)kode.Length;
        for (var i = 0; i < kode.Length; i++)
        {
            var skala = 2.0 + acak.NextDouble() * 0.4;
            var sudut = (acak.NextDouble() - 0.5) * 0.5;
            var pusatX = 10 + lebarKotak * (i + 0.5) + (acak.NextDouble() - 0.5) * 6;
            var pusatY = Tinggi / 2.0 + (acak.NextDouble() - 0.5) * 5;
            var warna = Warna[acak.Next(Warna.Length)];
            var tebal = 2.4 + acak.NextDouble() * 0.9;

            foreach (var garis in Goresan[kode[i]])
            {
                var titik = new List<string>();
                for (var j = 0; j < garis.Length; j += 2)
                {
                    // Titik digeser sedikit acak, diskalakan, diputar terhadap pusat angka
                    var x = (garis[j] - 5 + (acak.NextDouble() - 0.5) * 0.8) * skala;
                    var y = (garis[j + 1] - 8 + (acak.NextDouble() - 0.5) * 0.8) * skala;
                    titik.Add($"{A(pusatX + x * Math.Cos(sudut) - y * Math.Sin(sudut))},{A(pusatY + x * Math.Sin(sudut) + y * Math.Cos(sudut))}");
                }

                svg.Append($"<polyline points=\"{string.Join(' ', titik)}\" fill=\"none\" stroke=\"{warna}\" stroke-width=\"{A(tebal)}\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>");
            }
        }

        // Garis pengganggu di depan angka
        for (var i = 0; i < 2; i++)
        {
            svg.Append(Kurva(acak, Warna[acak.Next(Warna.Length)], 1.5));
        }

        svg.Append("</svg>");
        return svg.ToString();
    }

    private static string Kurva(Random acak, string warna, double tebal) =>
        $"<path d=\"M{A(0)},{A(acak.NextDouble() * Tinggi)} Q{A(acak.NextDouble() * Lebar)},{A(acak.NextDouble() * Tinggi)} {A(Lebar)},{A(acak.NextDouble() * Tinggi)}\" fill=\"none\" stroke=\"{warna}\" stroke-width=\"{A(tebal)}\"/>";

    // Angka SVG selalu memakai titik desimal, satu angka di belakang koma
    private static string A(double nilai) => nilai.ToString("0.#", CultureInfo.InvariantCulture);
}
