using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class InitialMigrate : Migration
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
                    business_dt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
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
                    debtor_no = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    full_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    id_no = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    address = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    city = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    zip_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    income = table.Column<decimal>(type: "numeric", nullable: false),
                    phone_number = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    email = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    rt = table.Column<int>(type: "integer", nullable: false),
                    rw = table.Column<int>(type: "integer", nullable: false),
                    kelurahan = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    kecamatan = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    birth_dt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    gender = table.Column<string>(type: "text", nullable: true),
                    occupation = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_debtor", x => x.debtor_id);
                });

            migrationBuilder.CreateTable(
                name: "general_setting_rows",
                columns: table => new
                {
                    general_setting_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    lc_rate = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_general_setting_rows", x => x.general_setting_id);
                });

            migrationBuilder.CreateTable(
                name: "master_sequence_rows",
                columns: table => new
                {
                    master_sequence_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    master_seq_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    seq_no = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_master_sequence_rows", x => x.master_sequence_id);
                });

            migrationBuilder.CreateTable(
                name: "ref_asset_master_rows",
                columns: table => new
                {
                    ref_asset_master_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    asset_name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    asset_category = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    asset_price = table.Column<decimal>(type: "numeric", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ref_asset_master_rows", x => x.ref_asset_master_id);
                });

            migrationBuilder.CreateTable(
                name: "sales_person_rows",
                columns: table => new
                {
                    sales_person_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    sales_person_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    sales_nik = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_sales_person_rows", x => x.sales_person_id);
                });

            migrationBuilder.CreateTable(
                name: "agrmnt",
                columns: table => new
                {
                    agreement_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    debtor_id = table.Column<long>(type: "bigint", nullable: false),
                    sales_person_id = table.Column<long>(type: "bigint", nullable: false),
                    agreement_no = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    ntf_amt = table.Column<decimal>(type: "numeric", nullable: false),
                    down_payment_amt = table.Column<decimal>(type: "numeric", nullable: false),
                    tenor = table.Column<int>(type: "integer", nullable: false),
                    interest_rate = table.Column<decimal>(type: "numeric", nullable: false),
                    installment_amt = table.Column<decimal>(type: "numeric", nullable: false),
                    agreement_dt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    contract_stat = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    otr_amt = table.Column<decimal>(type: "numeric", nullable: false),
                    os_principal_amt = table.Column<decimal>(type: "numeric", nullable: false),
                    os_interest_amt = table.Column<decimal>(type: "numeric", nullable: false),
                    grace_period = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_agrmnt", x => x.agreement_id);
                    table.ForeignKey(
                        name: "FK_Agreement_DEBTOR",
                        column: x => x.debtor_id,
                        principalTable: "debtor",
                        principalColumn: "debtor_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Agreement_SALES_PERSON",
                        column: x => x.sales_person_id,
                        principalTable: "sales_person_rows",
                        principalColumn: "sales_person_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "agrmnt_asset",
                columns: table => new
                {
                    agreement_asset_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    agreement_id = table.Column<long>(type: "bigint", nullable: false),
                    ref_asset_master_id = table.Column<long>(type: "bigint", nullable: false),
                    asset_detail_info = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_agrmnt_asset", x => x.agreement_asset_id);
                    table.ForeignKey(
                        name: "FK_Agreement_ASSET_Agreement",
                        column: x => x.agreement_id,
                        principalTable: "agrmnt",
                        principalColumn: "agreement_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Agreement_ASSET_REF_ASSET_MASTER",
                        column: x => x.ref_asset_master_id,
                        principalTable: "ref_asset_master_rows",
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
                    notes = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    lc_amt = table.Column<decimal>(type: "numeric", nullable: true),
                    total_paid_amt = table.Column<decimal>(type: "numeric", nullable: true),
                    inst_paid_amt = table.Column<decimal>(type: "numeric", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_col_activity", x => x.activity_id);
                    table.ForeignKey(
                        name: "FK_COL_ACTIVITY_Agreement",
                        column: x => x.agrmnt_id,
                        principalTable: "agrmnt",
                        principalColumn: "agreement_id",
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
                    principal_amt = table.Column<decimal>(type: "numeric", nullable: false),
                    interest_amt = table.Column<decimal>(type: "numeric", nullable: false),
                    inst_amt = table.Column<decimal>(type: "numeric", nullable: false),
                    inst_paid_amt = table.Column<decimal>(type: "numeric", nullable: false),
                    lc_amt = table.Column<decimal>(type: "numeric", nullable: false),
                    inst_due_dt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_inst_schdl", x => x.inst_schdl_id);
                    table.ForeignKey(
                        name: "FK_INST_SCHDL_Agreement",
                        column: x => x.agrmnt_id,
                        principalTable: "agrmnt",
                        principalColumn: "agreement_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "pay_hist_h",
                columns: table => new
                {
                    pay_hist_h_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    agrmnt_id = table.Column<long>(type: "bigint", nullable: false),
                    post_dt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    value_dt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    total_paid_amt = table.Column<decimal>(type: "numeric", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_pay_hist_h", x => x.pay_hist_h_id);
                    table.ForeignKey(
                        name: "FK_PAY_HIST_H_Agreement",
                        column: x => x.agrmnt_id,
                        principalTable: "agrmnt",
                        principalColumn: "agreement_id",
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
                    amt = table.Column<decimal>(type: "numeric", nullable: false)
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
                name: "ix_agrmnt_asset_agreement_id",
                table: "agrmnt_asset",
                column: "agreement_id");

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
                name: "general_setting_rows");

            migrationBuilder.DropTable(
                name: "inst_schdl");

            migrationBuilder.DropTable(
                name: "master_sequence_rows");

            migrationBuilder.DropTable(
                name: "pay_hist_d");

            migrationBuilder.DropTable(
                name: "ref_asset_master_rows");

            migrationBuilder.DropTable(
                name: "pay_hist_h");

            migrationBuilder.DropTable(
                name: "agrmnt");

            migrationBuilder.DropTable(
                name: "debtor");

            migrationBuilder.DropTable(
                name: "sales_person_rows");
        }
    }
}
