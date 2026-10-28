using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProyekAkhir.Migrations
{
    /// <inheritdoc />
    public partial class TambahGrossTaraProduksi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "gross",
                table: "produksi_tanah",
                type: "numeric(12,2)",
                precision: 12,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "tara",
                table: "produksi_tanah",
                type: "numeric(12,2)",
                precision: 12,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "gross",
                table: "produksi_raw",
                type: "numeric(12,2)",
                precision: 12,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "tara",
                table: "produksi_raw",
                type: "numeric(12,2)",
                precision: 12,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            // Data lama hanya punya tonase: anggap gross = tonase dan tara = 0, sehingga netto (tonase) dan stok tidak berubah
            migrationBuilder.Sql("UPDATE produksi_raw SET gross = tonase, tara = 0;");
            migrationBuilder.Sql("UPDATE produksi_tanah SET gross = tonase, tara = 0;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "gross",
                table: "produksi_tanah");

            migrationBuilder.DropColumn(
                name: "tara",
                table: "produksi_tanah");

            migrationBuilder.DropColumn(
                name: "gross",
                table: "produksi_raw");

            migrationBuilder.DropColumn(
                name: "tara",
                table: "produksi_raw");
        }
    }
}
