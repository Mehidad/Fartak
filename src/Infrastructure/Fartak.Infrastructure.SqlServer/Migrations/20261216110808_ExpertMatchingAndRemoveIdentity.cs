using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable generate

namespace Fartak.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class ExpertMatchingAndRemoveIdentity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_supply_requests_regions_region_id",
                table: "supply_requests");

            migrationBuilder.DropColumn(
                name: "farmer_full_name",
                table: "supply_requests");

            migrationBuilder.DropColumn(
                name: "mobile",
                table: "supply_requests");

            migrationBuilder.DropColumn(
                name: "national_id",
                table: "supply_requests");

            migrationBuilder.DropIndex(
                name: "IX_supply_requests_region_id",
                table: "supply_requests");

            migrationBuilder.DropColumn(
                name: "region_id",
                table: "supply_requests");

            migrationBuilder.AddColumn<long>(
                name: "assignment_source_id",
                table: "supply_requests",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "assigned_at",
                table: "supply_requests",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "assigned_expert_id",
                table: "supply_requests",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "assignment_note",
                table: "supply_requests",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "assignment_score",
                table: "supply_requests",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "latitude",
                table: "supply_requests",
                type: "decimal(9,6)",
                precision: 9,
                scale: 6,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "longitude",
                table: "supply_requests",
                type: "decimal(9,6)",
                precision: 9,
                scale: 6,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "base_latitude",
                table: "expert_profiles",
                type: "decimal(9,6)",
                precision: 9,
                scale: 6,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "base_longitude",
                table: "expert_profiles",
                type: "decimal(9,6)",
                precision: 9,
                scale: 6,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "score",
                table: "expert_profiles",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                defaultValue: 50m);

            migrationBuilder.CreateTable(
                name: "expert_specializations",
                columns: table => new
                {
                    lookup_id = table.Column<long>(type: "bigint", nullable: false),
                    expert_user_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_expert_specializations", x => new { x.expert_user_id, x.lookup_id });
                    table.ForeignKey(
                        name: "FK_expert_specializations_expert_profiles_expert_user_id",
                        column: x => x.expert_user_id,
                        principalTable: "expert_profiles",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_expert_specializations_lookups_lookup_id",
                        column: x => x.lookup_id,
                        principalTable: "lookups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "supply_request_specializations",
                columns: table => new
                {
                    lookup_id = table.Column<long>(type: "bigint", nullable: false),
                    supply_request_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_supply_request_specializations", x => new { x.supply_request_id, x.lookup_id });
                    table.ForeignKey(
                        name: "FK_supply_request_specializations_lookups_lookup_id",
                        column: x => x.lookup_id,
                        principalTable: "lookups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_supply_request_specializations_supply_requests_supply_request_id",
                        column: x => x.supply_request_id,
                        principalTable: "supply_requests",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_supply_requests_assigned_expert_id",
                table: "supply_requests",
                column: "assigned_expert_id");

            migrationBuilder.CreateIndex(
                name: "IX_supply_requests_assignment_source_id",
                table: "supply_requests",
                column: "assignment_source_id");

            migrationBuilder.CreateIndex(
                name: "IX_expert_specializations_lookup_id",
                table: "expert_specializations",
                column: "lookup_id");

            migrationBuilder.CreateIndex(
                name: "IX_supply_request_specializations_lookup_id",
                table: "supply_request_specializations",
                column: "lookup_id");

            migrationBuilder.CreateIndex(
                name: "IX_supply_request_specializations_supply_request_id_lookup_id",
                table: "supply_request_specializations",
                columns: new[] { "supply_request_id", "lookup_id" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_supply_requests_lookups_assignment_source_id",
                table: "supply_requests",
                column: "assignment_source_id",
                principalTable: "lookups",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_supply_requests_users_assigned_expert_id",
                table: "supply_requests",
                column: "assigned_expert_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_supply_requests_lookups_assignment_source_id",
                table: "supply_requests");

            migrationBuilder.DropForeignKey(
                name: "FK_supply_requests_users_assigned_expert_id",
                table: "supply_requests");

            migrationBuilder.DropTable(
                name: "expert_specializations");

            migrationBuilder.DropTable(
                name: "supply_request_specializations");

            migrationBuilder.DropIndex(
                name: "IX_supply_requests_assigned_expert_id",
                table: "supply_requests");

            migrationBuilder.DropIndex(
                name: "IX_supply_requests_assignment_source_id",
                table: "supply_requests");

            migrationBuilder.DropColumn(
                name: "assigned_at",
                table: "supply_requests");

            migrationBuilder.DropColumn(
                name: "assigned_expert_id",
                table: "supply_requests");

            migrationBuilder.DropColumn(
                name: "assignment_note",
                table: "supply_requests");

            migrationBuilder.DropColumn(
                name: "assignment_score",
                table: "supply_requests");

            migrationBuilder.DropColumn(
                name: "latitude",
                table: "supply_requests");

            migrationBuilder.DropColumn(
                name: "longitude",
                table: "supply_requests");

            migrationBuilder.DropColumn(
                name: "base_latitude",
                table: "expert_profiles");

            migrationBuilder.DropColumn(
                name: "base_longitude",
                table: "expert_profiles");

            migrationBuilder.DropColumn(
                name: "score",
                table: "expert_profiles");

            migrationBuilder.DropColumn(
                name: "assignment_source_id",
                table: "supply_requests");

            migrationBuilder.AddColumn<long>(
                name: "region_id",
                table: "supply_requests",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_supply_requests_region_id",
                table: "supply_requests",
                column: "region_id");

            migrationBuilder.AddColumn<string>(
                name: "farmer_full_name",
                table: "supply_requests",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "mobile",
                table: "supply_requests",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "national_id",
                table: "supply_requests",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_supply_requests_regions_region_id",
                table: "supply_requests",
                column: "region_id",
                principalTable: "regions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
