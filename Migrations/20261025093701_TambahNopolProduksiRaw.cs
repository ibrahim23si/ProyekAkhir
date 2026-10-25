using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProyekAkhir.Migrations
{
    /// <inheritdoc />
    public partial class TambahNopolProduksiRaw : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "nopol",
                table: "produksi_raw",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "nopol",
                table: "produksi_raw");
        }
    }
}
