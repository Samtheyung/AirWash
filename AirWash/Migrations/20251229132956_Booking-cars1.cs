using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AirWash.Migrations
{
    /// <inheritdoc />
    public partial class Bookingcars1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Cars_BookingId",
                table: "Cars",
                column: "BookingId");

            migrationBuilder.AddForeignKey(
                name: "FK_Cars_Bookings_BookingId",
                table: "Cars",
                column: "BookingId",
                principalTable: "Bookings",
                principalColumn: "BookingId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cars_Bookings_BookingId",
                table: "Cars");

            migrationBuilder.DropIndex(
                name: "IX_Cars_BookingId",
                table: "Cars");
        }
    }
}
