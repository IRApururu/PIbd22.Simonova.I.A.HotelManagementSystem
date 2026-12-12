using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LabOTP_24.Migrations
{
    /// <inheritdoc />
    public partial class AddStayForeignKeys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Stays_Bookings_BookingId",
                table: "Stays");

            migrationBuilder.CreateIndex(
                name: "IX_Stays_GuestId",
                table: "Stays",
                column: "GuestId");

            migrationBuilder.CreateIndex(
                name: "IX_Stays_RoomId",
                table: "Stays",
                column: "RoomId");

            migrationBuilder.AddForeignKey(
                name: "FK_Stays_Bookings_BookingId",
                table: "Stays",
                column: "BookingId",
                principalTable: "Bookings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Stays_Guests_GuestId",
                table: "Stays",
                column: "GuestId",
                principalTable: "Guests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Stays_Rooms_RoomId",
                table: "Stays",
                column: "RoomId",
                principalTable: "Rooms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Stays_Bookings_BookingId",
                table: "Stays");

            migrationBuilder.DropForeignKey(
                name: "FK_Stays_Guests_GuestId",
                table: "Stays");

            migrationBuilder.DropForeignKey(
                name: "FK_Stays_Rooms_RoomId",
                table: "Stays");

            migrationBuilder.DropIndex(
                name: "IX_Stays_GuestId",
                table: "Stays");

            migrationBuilder.DropIndex(
                name: "IX_Stays_RoomId",
                table: "Stays");

            migrationBuilder.AddForeignKey(
                name: "FK_Stays_Bookings_BookingId",
                table: "Stays",
                column: "BookingId",
                principalTable: "Bookings",
                principalColumn: "Id");
        }
    }
}
