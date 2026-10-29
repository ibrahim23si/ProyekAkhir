using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProyekAkhir.Migrations
{
    /// <inheritdoc />
    public partial class HapusMaterialBatuKotor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Keputusan Baim 2026-10-29: Raw = Batu Kotor, dijual langsung dari Main Stok RAW.
            // Material BTK (kelompok non_stok) dihapus; dibatalkan bila masih dipakai tiket agar data tidak hilang.
            migrationBuilder.Sql("""
                DO $$
                BEGIN
                    IF EXISTS (SELECT 1 FROM timbangan t JOIN materials m ON m.id = t.material_id WHERE m.kelompok = 'non_stok') THEN
                        RAISE EXCEPTION 'Masih ada tiket Timbangan bermaterial Batu Kotor (non_stok). Ubah materialnya ke RAW atau hapus tiketnya dulu.';
                    END IF;
                END $$;
                """);
            migrationBuilder.Sql("DELETE FROM materials WHERE kelompok = 'non_stok';");
            migrationBuilder.Sql("UPDATE materials SET nama = 'Raw (Batu Kotor)' WHERE kode = 'RAW' AND nama = 'Raw';");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Material BTK tidak dibuat ulang karena kelompok non_stok sudah tidak ada di kode
            migrationBuilder.Sql("UPDATE materials SET nama = 'Raw' WHERE kode = 'RAW' AND nama = 'Raw (Batu Kotor)';");
        }
    }
}
