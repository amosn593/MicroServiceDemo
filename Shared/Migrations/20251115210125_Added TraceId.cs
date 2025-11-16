using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddedTraceId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TraceId",
                table: "Payments",
                type: "nvarchar(100)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TraceId",
                table: "PaymentOutboxMessages",
                type: "nvarchar(100)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TraceId",
                table: "Notifications",
                type: "nvarchar(100)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TraceId",
                table: "NotificationOutboxMessages",
                type: "nvarchar(100)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TraceId",
                table: "Bookings",
                type: "nvarchar(100)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TraceId",
                table: "BookingOutboxMessages",
                type: "nvarchar(100)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TraceId",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "TraceId",
                table: "PaymentOutboxMessages");

            migrationBuilder.DropColumn(
                name: "TraceId",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "TraceId",
                table: "NotificationOutboxMessages");

            migrationBuilder.DropColumn(
                name: "TraceId",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "TraceId",
                table: "BookingOutboxMessages");
        }
    }
}
