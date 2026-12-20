using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Fartak.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class RemoveFarmerSnapshotFromSupplyRequests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_supply_requests_regions_region_id",
                table: "supply_requests");

            migrationBuilder.DropIndex(
                name: "IX_supply_requests_region_id",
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

            migrationBuilder.DropColumn(
                name: "region_id",
                table: "supply_requests");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.AddColumn<long>(
                name: "region_id",
                table: "supply_requests",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_supply_requests_region_id",
                table: "supply_requests",
                column: "region_id");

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
