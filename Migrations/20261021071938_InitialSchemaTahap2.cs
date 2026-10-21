using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ProyekAkhir.Migrations
{
    /// <inheritdoc />
    public partial class InitialSchemaTahap2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "customers",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nama = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    telepon = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    alamat = table.Column<string>(type: "text", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_customers", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "materials",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    kode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    nama = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    kelompok = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    kategori = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_materials", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "suppliers",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nama = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    telepon = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    alamat = table.Column<string>(type: "text", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_suppliers", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "transporters",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nama = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    telepon = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_transporters", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    password_hash = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    role = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "mutasi_stok",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    tanggal = table.Column<DateOnly>(type: "date", nullable: false),
                    material_id = table.Column<long>(type: "bigint", nullable: false),
                    arah = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    tonase = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    sumber_tipe = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    sumber_id = table.Column<long>(type: "bigint", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_mutasi_stok", x => x.id);
                    table.ForeignKey(
                        name: "FK_mutasi_stok_materials_material_id",
                        column: x => x.material_id,
                        principalTable: "materials",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "aju_kas",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nomor_pengajuan = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    tanggal = table.Column<DateOnly>(type: "date", nullable: false),
                    keterangan = table.Column<string>(type: "text", nullable: false),
                    nominal = table.Column<decimal>(type: "numeric(15,2)", precision: 15, scale: 2, nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "pending"),
                    catatan_reject = table.Column<string>(type: "text", nullable: true),
                    tanggal_refund = table.Column<DateOnly>(type: "date", nullable: true),
                    nominal_refund = table.Column<decimal>(type: "numeric(15,2)", precision: 15, scale: 2, nullable: true),
                    created_by = table.Column<long>(type: "bigint", nullable: false),
                    approved_by = table.Column<long>(type: "bigint", nullable: true),
                    approved_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_aju_kas", x => x.id);
                    table.ForeignKey(
                        name: "FK_aju_kas_users_approved_by",
                        column: x => x.approved_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_aju_kas_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "pembentukan_base",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    tanggal = table.Column<DateOnly>(type: "date", nullable: false),
                    material_base_id = table.Column<long>(type: "bigint", nullable: false),
                    tonase_hasil = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    keterangan = table.Column<string>(type: "text", nullable: true),
                    created_by = table.Column<long>(type: "bigint", nullable: false),
                    updated_by = table.Column<long>(type: "bigint", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pembentukan_base", x => x.id);
                    table.ForeignKey(
                        name: "FK_pembentukan_base_materials_material_base_id",
                        column: x => x.material_base_id,
                        principalTable: "materials",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_pembentukan_base_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_pembentukan_base_users_updated_by",
                        column: x => x.updated_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "produksi_raw",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    tanggal = table.Column<DateOnly>(type: "date", nullable: false),
                    sumber = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    supplier_id = table.Column<long>(type: "bigint", nullable: true),
                    tonase = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    jam_mulai = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    jam_selesai = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    total_jam = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: true),
                    produktivitas_per_jam = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true),
                    keterangan = table.Column<string>(type: "text", nullable: true),
                    created_by = table.Column<long>(type: "bigint", nullable: false),
                    updated_by = table.Column<long>(type: "bigint", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_produksi_raw", x => x.id);
                    table.ForeignKey(
                        name: "FK_produksi_raw_suppliers_supplier_id",
                        column: x => x.supplier_id,
                        principalTable: "suppliers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_produksi_raw_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_produksi_raw_users_updated_by",
                        column: x => x.updated_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "produksi_tanah",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    tanggal = table.Column<DateOnly>(type: "date", nullable: false),
                    tonase = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    keterangan = table.Column<string>(type: "text", nullable: true),
                    created_by = table.Column<long>(type: "bigint", nullable: false),
                    updated_by = table.Column<long>(type: "bigint", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_produksi_tanah", x => x.id);
                    table.ForeignKey(
                        name: "FK_produksi_tanah_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_produksi_tanah_users_updated_by",
                        column: x => x.updated_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "targets",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    tonase_target = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    tanggal_mulai = table.Column<DateOnly>(type: "date", nullable: false),
                    tanggal_selesai = table.Column<DateOnly>(type: "date", nullable: false),
                    keterangan = table.Column<string>(type: "text", nullable: true),
                    created_by = table.Column<long>(type: "bigint", nullable: false),
                    updated_by = table.Column<long>(type: "bigint", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_targets", x => x.id);
                    table.ForeignKey(
                        name: "FK_targets_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_targets_users_updated_by",
                        column: x => x.updated_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "terima_raw",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    tanggal = table.Column<DateOnly>(type: "date", nullable: false),
                    tonase_raw = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    keterangan = table.Column<string>(type: "text", nullable: true),
                    created_by = table.Column<long>(type: "bigint", nullable: false),
                    updated_by = table.Column<long>(type: "bigint", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_terima_raw", x => x.id);
                    table.ForeignKey(
                        name: "FK_terima_raw_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_terima_raw_users_updated_by",
                        column: x => x.updated_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "timbangan",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nomor_tiket = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    tanggal = table.Column<DateOnly>(type: "date", nullable: false),
                    nopol = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    transporter_id = table.Column<long>(type: "bigint", nullable: true),
                    customer_id = table.Column<long>(type: "bigint", nullable: true),
                    material_id = table.Column<long>(type: "bigint", nullable: false),
                    gross = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    tara = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    netto = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    jenis_keluar = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    keterangan = table.Column<string>(type: "text", nullable: true),
                    created_by = table.Column<long>(type: "bigint", nullable: false),
                    updated_by = table.Column<long>(type: "bigint", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_timbangan", x => x.id);
                    table.ForeignKey(
                        name: "FK_timbangan_customers_customer_id",
                        column: x => x.customer_id,
                        principalTable: "customers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_timbangan_materials_material_id",
                        column: x => x.material_id,
                        principalTable: "materials",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_timbangan_transporters_transporter_id",
                        column: x => x.transporter_id,
                        principalTable: "transporters",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_timbangan_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_timbangan_users_updated_by",
                        column: x => x.updated_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "pembentukan_base_detail",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    pembentukan_base_id = table.Column<long>(type: "bigint", nullable: false),
                    material_id = table.Column<long>(type: "bigint", nullable: false),
                    tonase = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pembentukan_base_detail", x => x.id);
                    table.ForeignKey(
                        name: "FK_pembentukan_base_detail_materials_material_id",
                        column: x => x.material_id,
                        principalTable: "materials",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_pembentukan_base_detail_pembentukan_base_pembentukan_base_id",
                        column: x => x.pembentukan_base_id,
                        principalTable: "pembentukan_base",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "terima_raw_detail",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    terima_raw_id = table.Column<long>(type: "bigint", nullable: false),
                    material_id = table.Column<long>(type: "bigint", nullable: false),
                    tonase = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_terima_raw_detail", x => x.id);
                    table.ForeignKey(
                        name: "FK_terima_raw_detail_materials_material_id",
                        column: x => x.material_id,
                        principalTable: "materials",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_terima_raw_detail_terima_raw_terima_raw_id",
                        column: x => x.terima_raw_id,
                        principalTable: "terima_raw",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "jual_material",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nomor_transaksi = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    timbangan_id = table.Column<long>(type: "bigint", nullable: false),
                    harga_satuan = table.Column<decimal>(type: "numeric(15,2)", precision: 15, scale: 2, nullable: false),
                    total_harga = table.Column<decimal>(type: "numeric(15,2)", precision: 15, scale: 2, nullable: false),
                    metode_bayar = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    tanggal_jatuh_tempo = table.Column<DateOnly>(type: "date", nullable: true),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "pending"),
                    catatan_reject = table.Column<string>(type: "text", nullable: true),
                    created_by = table.Column<long>(type: "bigint", nullable: false),
                    approved_by = table.Column<long>(type: "bigint", nullable: true),
                    approved_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_jual_material", x => x.id);
                    table.ForeignKey(
                        name: "FK_jual_material_timbangan_timbangan_id",
                        column: x => x.timbangan_id,
                        principalTable: "timbangan",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_jual_material_users_approved_by",
                        column: x => x.approved_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_jual_material_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "lap_kas",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    tanggal = table.Column<DateOnly>(type: "date", nullable: false),
                    jenis = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    nominal = table.Column<decimal>(type: "numeric(15,2)", precision: 15, scale: 2, nullable: false),
                    keterangan = table.Column<string>(type: "text", nullable: false),
                    jual_material_id = table.Column<long>(type: "bigint", nullable: true),
                    aju_kas_id = table.Column<long>(type: "bigint", nullable: true),
                    created_by = table.Column<long>(type: "bigint", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lap_kas", x => x.id);
                    table.ForeignKey(
                        name: "FK_lap_kas_aju_kas_aju_kas_id",
                        column: x => x.aju_kas_id,
                        principalTable: "aju_kas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_lap_kas_jual_material_jual_material_id",
                        column: x => x.jual_material_id,
                        principalTable: "jual_material",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_lap_kas_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "piutang",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    jual_material_id = table.Column<long>(type: "bigint", nullable: false),
                    nominal = table.Column<decimal>(type: "numeric(15,2)", precision: 15, scale: 2, nullable: false),
                    tanggal_jatuh_tempo = table.Column<DateOnly>(type: "date", nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "belum_lunas"),
                    tanggal_lunas = table.Column<DateOnly>(type: "date", nullable: true),
                    updated_by = table.Column<long>(type: "bigint", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_piutang", x => x.id);
                    table.ForeignKey(
                        name: "FK_piutang_jual_material_jual_material_id",
                        column: x => x.jual_material_id,
                        principalTable: "jual_material",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_piutang_users_updated_by",
                        column: x => x.updated_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_aju_kas_approved_by",
                table: "aju_kas",
                column: "approved_by");

            migrationBuilder.CreateIndex(
                name: "IX_aju_kas_created_by",
                table: "aju_kas",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_aju_kas_nomor_pengajuan",
                table: "aju_kas",
                column: "nomor_pengajuan",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_jual_material_approved_by",
                table: "jual_material",
                column: "approved_by");

            migrationBuilder.CreateIndex(
                name: "IX_jual_material_created_by",
                table: "jual_material",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_jual_material_nomor_transaksi",
                table: "jual_material",
                column: "nomor_transaksi",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_jual_material_timbangan_id",
                table: "jual_material",
                column: "timbangan_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_lap_kas_aju_kas_id",
                table: "lap_kas",
                column: "aju_kas_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_lap_kas_created_by",
                table: "lap_kas",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_lap_kas_jual_material_id",
                table: "lap_kas",
                column: "jual_material_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_materials_kode",
                table: "materials",
                column: "kode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_mutasi_stok_material_id_tanggal",
                table: "mutasi_stok",
                columns: new[] { "material_id", "tanggal" });

            migrationBuilder.CreateIndex(
                name: "IX_mutasi_stok_sumber_tipe_sumber_id",
                table: "mutasi_stok",
                columns: new[] { "sumber_tipe", "sumber_id" });

            migrationBuilder.CreateIndex(
                name: "IX_pembentukan_base_created_by",
                table: "pembentukan_base",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_pembentukan_base_material_base_id",
                table: "pembentukan_base",
                column: "material_base_id");

            migrationBuilder.CreateIndex(
                name: "IX_pembentukan_base_updated_by",
                table: "pembentukan_base",
                column: "updated_by");

            migrationBuilder.CreateIndex(
                name: "IX_pembentukan_base_detail_material_id",
                table: "pembentukan_base_detail",
                column: "material_id");

            migrationBuilder.CreateIndex(
                name: "IX_pembentukan_base_detail_pembentukan_base_id_material_id",
                table: "pembentukan_base_detail",
                columns: new[] { "pembentukan_base_id", "material_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_piutang_jual_material_id",
                table: "piutang",
                column: "jual_material_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_piutang_updated_by",
                table: "piutang",
                column: "updated_by");

            migrationBuilder.CreateIndex(
                name: "IX_produksi_raw_created_by",
                table: "produksi_raw",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_produksi_raw_supplier_id",
                table: "produksi_raw",
                column: "supplier_id");

            migrationBuilder.CreateIndex(
                name: "IX_produksi_raw_updated_by",
                table: "produksi_raw",
                column: "updated_by");

            migrationBuilder.CreateIndex(
                name: "IX_produksi_tanah_created_by",
                table: "produksi_tanah",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_produksi_tanah_updated_by",
                table: "produksi_tanah",
                column: "updated_by");

            migrationBuilder.CreateIndex(
                name: "IX_targets_created_by",
                table: "targets",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_targets_updated_by",
                table: "targets",
                column: "updated_by");

            migrationBuilder.CreateIndex(
                name: "IX_terima_raw_created_by",
                table: "terima_raw",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_terima_raw_updated_by",
                table: "terima_raw",
                column: "updated_by");

            migrationBuilder.CreateIndex(
                name: "IX_terima_raw_detail_material_id",
                table: "terima_raw_detail",
                column: "material_id");

            migrationBuilder.CreateIndex(
                name: "IX_terima_raw_detail_terima_raw_id_material_id",
                table: "terima_raw_detail",
                columns: new[] { "terima_raw_id", "material_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_timbangan_created_by",
                table: "timbangan",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_timbangan_customer_id",
                table: "timbangan",
                column: "customer_id");

            migrationBuilder.CreateIndex(
                name: "IX_timbangan_material_id",
                table: "timbangan",
                column: "material_id");

            migrationBuilder.CreateIndex(
                name: "IX_timbangan_nomor_tiket",
                table: "timbangan",
                column: "nomor_tiket",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_timbangan_transporter_id",
                table: "timbangan",
                column: "transporter_id");

            migrationBuilder.CreateIndex(
                name: "IX_timbangan_updated_by",
                table: "timbangan",
                column: "updated_by");

            migrationBuilder.CreateIndex(
                name: "IX_users_email",
                table: "users",
                column: "email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "lap_kas");

            migrationBuilder.DropTable(
                name: "mutasi_stok");

            migrationBuilder.DropTable(
                name: "pembentukan_base_detail");

            migrationBuilder.DropTable(
                name: "piutang");

            migrationBuilder.DropTable(
                name: "produksi_raw");

            migrationBuilder.DropTable(
                name: "produksi_tanah");

            migrationBuilder.DropTable(
                name: "targets");

            migrationBuilder.DropTable(
                name: "terima_raw_detail");

            migrationBuilder.DropTable(
                name: "aju_kas");

            migrationBuilder.DropTable(
                name: "pembentukan_base");

            migrationBuilder.DropTable(
                name: "jual_material");

            migrationBuilder.DropTable(
                name: "suppliers");

            migrationBuilder.DropTable(
                name: "terima_raw");

            migrationBuilder.DropTable(
                name: "timbangan");

            migrationBuilder.DropTable(
                name: "customers");

            migrationBuilder.DropTable(
                name: "materials");

            migrationBuilder.DropTable(
                name: "transporters");

            migrationBuilder.DropTable(
                name: "users");
        }
    }
}
