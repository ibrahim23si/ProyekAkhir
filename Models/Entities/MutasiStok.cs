using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using ProyekAkhir.Models.Enums;

namespace ProyekAkhir.Models.Entities;

// Setiap pergerakan masuk/keluar material (Lampiran B: mutasi_stok).
// Satu-satunya sumber saldo stok (BR-30).
[Table("mutasi_stok")]
public class MutasiStok
{
    public long Id { get; set; }

    public DateOnly Tanggal { get; set; }

    public long MaterialId { get; set; }

    public Material? Material { get; set; }

    public ArahMutasi Arah { get; set; }

    [Precision(12, 2)]
    public decimal Tonase { get; set; }

    public SumberTipe SumberTipe { get; set; }

    // Id transaksi asal sesuai SumberTipe. Relasi logis tanpa FK,
    // karena bisa menunjuk ke tabel yang berbeda. Null untuk saldo_awal.
    public long? SumberId { get; set; }

    public DateTime CreatedAt { get; set; }
}
