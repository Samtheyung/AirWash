using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AirWash.Migrations
{
    /// <inheritdoc />
    public partial class Bookingcreatecarwashservice3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "blockNumber",
                table: "CarWashLocations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "companyName",
                table: "CarWashLocations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "unitNumber",
                table: "CarWashLocations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "blockNumber",
                table: "CarWashLocations");

            migrationBuilder.DropColumn(
                name: "companyName",
                table: "CarWashLocations");

            migrationBuilder.DropColumn(
                name: "unitNumber",
                table: "CarWashLocations");
        }
    }
}
