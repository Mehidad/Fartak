using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Fartak.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class AddSupplyRequests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "supply_requests",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    farmer_id = table.Column<long>(type: "bigint", nullable: false),
                    tracking_code = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    status_id = table.Column<long>(type: "bigint", nullable: false),
                    farmer_full_name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    national_id = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    mobile = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    region_id = table.Column<long>(type: "bigint", nullable: true),
                    total_area_ha = table.Column<decimal>(type: "decimal(9,2)", precision: 9, scale: 2, nullable: true),
                    wheat_area_ha = table.Column<decimal>(type: "decimal(9,2)", precision: 9, scale: 2, nullable: true),
                    land_ownership_id = table.Column<long>(type: "bigint", nullable: true),
                    variety_id = table.Column<long>(type: "bigint", nullable: true),
                    land_address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    soil_test_status_id = table.Column<long>(type: "bigint", nullable: true),
                    water_source_id = table.Column<long>(type: "bigint", nullable: true),
                    water_access_id = table.Column<long>(type: "bigint", nullable: true),
                    irrigation_type_id = table.Column<long>(type: "bigint", nullable: true),
                    extra_note = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    submitted_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    canceled_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_supply_requests", x => x.id);
                    table.CheckConstraint("ck_supply_requests_areas", "total_area_ha IS NULL OR wheat_area_ha IS NULL OR wheat_area_ha <= total_area_ha");
                    table.ForeignKey(
                        name: "FK_supply_requests_lookups_irrigation_type_id",
                        column: x => x.irrigation_type_id,
                        principalTable: "lookups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_supply_requests_lookups_land_ownership_id",
                        column: x => x.land_ownership_id,
                        principalTable: "lookups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_supply_requests_lookups_soil_test_status_id",
                        column: x => x.soil_test_status_id,
                        principalTable: "lookups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_supply_requests_lookups_status_id",
                        column: x => x.status_id,
                        principalTable: "lookups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_supply_requests_lookups_water_access_id",
                        column: x => x.water_access_id,
                        principalTable: "lookups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_supply_requests_lookups_water_source_id",
                        column: x => x.water_source_id,
                        principalTable: "lookups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_supply_requests_regions_region_id",
                        column: x => x.region_id,
                        principalTable: "regions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_supply_requests_users_farmer_id",
                        column: x => x.farmer_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_supply_requests_varieties_variety_id",
                        column: x => x.variety_id,
                        principalTable: "varieties",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "supply_request_needs",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    need_type_id = table.Column<long>(type: "bigint", nullable: false),
                    supply_request_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_supply_request_needs", x => x.id);
                    table.ForeignKey(
                        name: "FK_supply_request_needs_lookups_need_type_id",
                        column: x => x.need_type_id,
                        principalTable: "lookups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_supply_request_needs_supply_requests_supply_request_id",
                        column: x => x.supply_request_id,
                        principalTable: "supply_requests",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_supply_request_needs_need_type_id",
                table: "supply_request_needs",
                column: "need_type_id");

            migrationBuilder.CreateIndex(
                name: "IX_supply_request_needs_supply_request_id_need_type_id",
                table: "supply_request_needs",
                columns: new[] { "supply_request_id", "need_type_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_supply_requests_farmer_id",
                table: "supply_requests",
                column: "farmer_id");

            migrationBuilder.CreateIndex(
                name: "IX_supply_requests_irrigation_type_id",
                table: "supply_requests",
                column: "irrigation_type_id");

            migrationBuilder.CreateIndex(
                name: "IX_supply_requests_land_ownership_id",
                table: "supply_requests",
                column: "land_ownership_id");

            migrationBuilder.CreateIndex(
                name: "IX_supply_requests_region_id",
                table: "supply_requests",
                column: "region_id");

            migrationBuilder.CreateIndex(
                name: "IX_supply_requests_soil_test_status_id",
                table: "supply_requests",
                column: "soil_test_status_id");

            migrationBuilder.CreateIndex(
                name: "IX_supply_requests_status_id",
                table: "supply_requests",
                column: "status_id");

            migrationBuilder.CreateIndex(
                name: "IX_supply_requests_tracking_code",
                table: "supply_requests",
                column: "tracking_code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_supply_requests_variety_id",
                table: "supply_requests",
                column: "variety_id");

            migrationBuilder.CreateIndex(
                name: "IX_supply_requests_water_access_id",
                table: "supply_requests",
                column: "water_access_id");

            migrationBuilder.CreateIndex(
                name: "IX_supply_requests_water_source_id",
                table: "supply_requests",
                column: "water_source_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "supply_request_needs");

            migrationBuilder.DropTable(
                name: "supply_requests");
        }
    }
}
