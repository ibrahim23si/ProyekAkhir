using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProyekAkhir.Migrations
{
    /// <inheritdoc />
    public partial class TambahGrossTaraDetail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "gross",
                table: "terima_raw_detail",
                type: "numeric(12,2)",
                precision: 12,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "tara",
                table: "terima_raw_detail",
                type: "numeric(12,2)",
                precision: 12,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "gross",
                table: "pembentukan_base_detail",
                type: "numeric(12,2)",
                precision: 12,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "tara",
                table: "pembentukan_base_detail",
                type: "numeric(12,2)",
                precision: 12,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            // Data lama hanya punya tonase: anggap gross = tonase dan tara = 0, sehingga netto (tonase) dan stok tidak berubah
            migrationBuilder.Sql("UPDATE terima_raw_detail SET gross = tonase, tara = 0;");
            migrationBuilder.Sql("UPDATE pembentukan_base_detail SET gross = tonase, tara = 0;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "gross",
                table: "terima_raw_detail");

            migrationBuilder.DropColumn(
                name: "tara",
                table: "terima_raw_detail");

            migrationBuilder.DropColumn(
                name: "gross",
                table: "pembentukan_base_detail");

            migrationBuilder.DropColumn(
                name: "tara",
                table: "pembentukan_base_detail");
        }
    }
}
