using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LabOTP_24.Migrations
{
    /// <inheritdoc />
    public partial class MakeBookingIdNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Stays_Bookings_BookingId",
                table: "Stays");

            migrationBuilder.AlterColumn<int>(
                name: "BookingId",
                table: "Stays",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddForeignKey(
                name: "FK_Stays_Bookings_BookingId",
                table: "Stays",
                column: "BookingId",
                principalTable: "Bookings",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Stays_Bookings_BookingId",
                table: "Stays");

            migrationBuilder.AlterColumn<int>(
                name: "BookingId",
                table: "Stays",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Stays_Bookings_BookingId",
                table: "Stays",
                column: "BookingId",
                principalTable: "Bookings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
