using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class InitialMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "business_dt",
                columns: table => new
                {
                    business_dt_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    business_dt = table.Column<DateTime>(type: "date", nullable: false),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_business_dt", x => x.business_dt_id);
                });

            migrationBuilder.CreateTable(
                name: "debtor",
                columns: table => new
                {
                    debtor_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    debtor_no = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    full_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    id_no = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    address = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    city = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    zip_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    income = table.Column<decimal>(type: "numeric(17,2)", nullable: false),
                    phone_number = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: false),
                    email = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    rt = table.Column<int>(type: "integer", nullable: false),
                    rw = table.Column<int>(type: "integer", nullable: false),
                    kelurahan = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    kecamatan = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    birth_dt = table.Column<DateTime>(type: "date", nullable: false),
                    gender = table.Column<string>(type: "char(1)", maxLength: 1, nullable: false),
                    occupation = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_debtor", x => x.debtor_id);
                });

            migrationBuilder.CreateTable(
                name: "general_settings",
                columns: table => new
                {
                    general_setting_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    lc_rate = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_general_settings", x => x.general_setting_id);
                });

            migrationBuilder.CreateTable(
                name: "master_sequence",
                columns: table => new
                {
                    master_sequence_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    master_seq_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    seq_no = table.Column<int>(type: "integer", nullable: false),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_master_sequence", x => x.master_sequence_id);
                });

            migrationBuilder.CreateTable(
                name: "ref_asset_master",
                columns: table => new
                {
                    ref_asset_master_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    asset_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    asset_category = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    asset_price = table.Column<decimal>(type: "numeric(17,2)", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ref_asset_master", x => x.ref_asset_master_id);
                });

            migrationBuilder.CreateTable(
                name: "sales_person",
                columns: table => new
                {
                    sales_person_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    sales_person_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    sales_nik = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_sales_person", x => x.sales_person_id);
                });

            migrationBuilder.CreateTable(
                name: "agrmnt",
                columns: table => new
                {
                    agrmnt_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    debtor_id = table.Column<long>(type: "bigint", nullable: true),
                    sales_person_id = table.Column<long>(type: "bigint", nullable: false),
                    agrmnt_no = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ntf_amt = table.Column<decimal>(type: "numeric(17,2)", nullable: true),
                    downpayment_amt = table.Column<decimal>(type: "numeric(17,2)", nullable: true),
                    tenor = table.Column<int>(type: "integer", nullable: true),
                    interest_rate = table.Column<decimal>(type: "numeric(9,6)", nullable: true),
                    inst_amt = table.Column<decimal>(type: "numeric(17,2)", nullable: true),
                    agrmnt_dt = table.Column<DateTime>(type: "date", nullable: false),
                    contract_stat = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: false),
                    otr_amt = table.Column<decimal>(type: "numeric(17,2)", nullable: true),
                    os_principal_amt = table.Column<decimal>(type: "numeric(17,2)", nullable: false),
                    os_interest_amt = table.Column<decimal>(type: "numeric(17,2)", nullable: false),
                    grace_period = table.Column<int>(type: "integer", nullable: false),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_agrmnt", x => x.agrmnt_id);
                    table.ForeignKey(
                        name: "FK_AGRMNT_DEBTOR",
                        column: x => x.debtor_id,
                        principalTable: "debtor",
                        principalColumn: "debtor_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AGRMNT_SALES_PERSON",
                        column: x => x.sales_person_id,
                        principalTable: "sales_person",
                        principalColumn: "sales_person_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "agrmnt_asset",
                columns: table => new
                {
                    agrmnt_asset_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    agrmnt_id = table.Column<long>(type: "bigint", nullable: false),
                    ref_asset_master_id = table.Column<long>(type: "bigint", nullable: false),
                    asset_detail_info = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_agrmnt_asset", x => x.agrmnt_asset_id);
                    table.ForeignKey(
                        name: "FK_AGRMNT_ASSET_AGRMNT",
                        column: x => x.agrmnt_id,
                        principalTable: "agrmnt",
                        principalColumn: "agrmnt_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AGRMNT_ASSET_REF_ASSET_MASTER",
                        column: x => x.ref_asset_master_id,
                        principalTable: "ref_asset_master",
                        principalColumn: "ref_asset_master_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "col_activity",
                columns: table => new
                {
                    activity_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    agrmnt_id = table.Column<long>(type: "bigint", nullable: false),
                    activity_dt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    activity_result = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: false),
                    notes = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    lc_amt = table.Column<decimal>(type: "numeric(17,2)", nullable: true),
                    total_paid_amt = table.Column<decimal>(type: "numeric(17,2)", nullable: true),
                    inst_paid_amt = table.Column<decimal>(type: "numeric(17,2)", nullable: true),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_col_activity", x => x.activity_id);
                    table.ForeignKey(
                        name: "FK_COL_ACTIVITY_AGRMNT",
                        column: x => x.agrmnt_id,
                        principalTable: "agrmnt",
                        principalColumn: "agrmnt_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "inst_schdl",
                columns: table => new
                {
                    inst_schdl_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    agrmnt_id = table.Column<long>(type: "bigint", nullable: false),
                    inst_seq_no = table.Column<int>(type: "integer", nullable: false),
                    principal_amt = table.Column<decimal>(type: "numeric(17,2)", nullable: false),
                    interest_amt = table.Column<decimal>(type: "numeric(17,2)", nullable: false),
                    inst_amt = table.Column<decimal>(type: "numeric(17,2)", nullable: false),
                    inst_paid_amt = table.Column<decimal>(type: "numeric(17,2)", nullable: false),
                    lc_amt = table.Column<decimal>(type: "numeric(17,2)", nullable: false),
                    inst_due_dt = table.Column<DateTime>(type: "date", nullable: false),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_inst_schdl", x => x.inst_schdl_id);
                    table.ForeignKey(
                        name: "FK_INST_SCHDL_AGRMNT",
                        column: x => x.agrmnt_id,
                        principalTable: "agrmnt",
                        principalColumn: "agrmnt_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "pay_hist_h",
                columns: table => new
                {
                    pay_hist_h_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    agrmnt_id = table.Column<long>(type: "bigint", nullable: false),
                    post_dt = table.Column<DateTime>(type: "date", nullable: false),
                    value_dt = table.Column<DateTime>(type: "date", nullable: false),
                    total_paid_amt = table.Column<decimal>(type: "numeric(17,2)", nullable: false),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_pay_hist_h", x => x.pay_hist_h_id);
                    table.ForeignKey(
                        name: "FK_PAY_HIST_H_AGRMNT",
                        column: x => x.agrmnt_id,
                        principalTable: "agrmnt",
                        principalColumn: "agrmnt_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "pay_hist_d",
                columns: table => new
                {
                    pay_hist_d_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    pay_hist_h_id = table.Column<long>(type: "bigint", nullable: false),
                    inst_seq_no = table.Column<int>(type: "integer", nullable: false),
                    payment_allocation = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    amt = table.Column<decimal>(type: "numeric(17,2)", nullable: false),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_pay_hist_d", x => x.pay_hist_d_id);
                    table.ForeignKey(
                        name: "FK_PAY_HIST_D_PAY_HIST_H",
                        column: x => x.pay_hist_h_id,
                        principalTable: "pay_hist_h",
                        principalColumn: "pay_hist_h_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_agrmnt_debtor_id",
                table: "agrmnt",
                column: "debtor_id");

            migrationBuilder.CreateIndex(
                name: "ix_agrmnt_sales_person_id",
                table: "agrmnt",
                column: "sales_person_id");

            migrationBuilder.CreateIndex(
                name: "ix_agrmnt_asset_agrmnt_id",
                table: "agrmnt_asset",
                column: "agrmnt_id");

            migrationBuilder.CreateIndex(
                name: "ix_agrmnt_asset_ref_asset_master_id",
                table: "agrmnt_asset",
                column: "ref_asset_master_id");

            migrationBuilder.CreateIndex(
                name: "ix_col_activity_agrmnt_id",
                table: "col_activity",
                column: "agrmnt_id");

            migrationBuilder.CreateIndex(
                name: "ix_inst_schdl_agrmnt_id",
                table: "inst_schdl",
                column: "agrmnt_id");

            migrationBuilder.CreateIndex(
                name: "ix_pay_hist_d_pay_hist_h_id",
                table: "pay_hist_d",
                column: "pay_hist_h_id");

            migrationBuilder.CreateIndex(
                name: "ix_pay_hist_h_agrmnt_id",
                table: "pay_hist_h",
                column: "agrmnt_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "agrmnt_asset");

            migrationBuilder.DropTable(
                name: "business_dt");

            migrationBuilder.DropTable(
                name: "col_activity");

            migrationBuilder.DropTable(
                name: "general_settings");

            migrationBuilder.DropTable(
                name: "inst_schdl");

            migrationBuilder.DropTable(
                name: "master_sequence");

            migrationBuilder.DropTable(
                name: "pay_hist_d");

            migrationBuilder.DropTable(
                name: "ref_asset_master");

            migrationBuilder.DropTable(
                name: "pay_hist_h");

            migrationBuilder.DropTable(
                name: "agrmnt");

            migrationBuilder.DropTable(
                name: "debtor");

            migrationBuilder.DropTable(
                name: "sales_person");
        }
    }
}
