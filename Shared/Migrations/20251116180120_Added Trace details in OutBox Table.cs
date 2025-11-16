using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddedTracedetailsinOutBoxTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TraceId",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "TraceId",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "TraceId",
                table: "Bookings");

            migrationBuilder.AddColumn<string>(
                name: "SpanId",
                table: "PaymentOutboxMessages",
                type: "nvarchar(100)",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "TraceFlags",
                table: "PaymentOutboxMessages",
                type: "tinyint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpanId",
                table: "NotificationOutboxMessages",
                type: "nvarchar(100)",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "TraceFlags",
                table: "NotificationOutboxMessages",
                type: "tinyint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpanId",
                table: "BookingOutboxMessages",
                type: "nvarchar(100)",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "TraceFlags",
                table: "BookingOutboxMessages",
                type: "tinyint",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SpanId",
                table: "PaymentOutboxMessages");

            migrationBuilder.DropColumn(
                name: "TraceFlags",
                table: "PaymentOutboxMessages");

            migrationBuilder.DropColumn(
                name: "SpanId",
                table: "NotificationOutboxMessages");

            migrationBuilder.DropColumn(
                name: "TraceFlags",
                table: "NotificationOutboxMessages");

            migrationBuilder.DropColumn(
                name: "SpanId",
                table: "BookingOutboxMessages");

            migrationBuilder.DropColumn(
                name: "TraceFlags",
                table: "BookingOutboxMessages");

            migrationBuilder.AddColumn<string>(
                name: "TraceId",
                table: "Payments",
                type: "nvarchar(100)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TraceId",
                table: "Notifications",
                type: "nvarchar(100)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TraceId",
                table: "Bookings",
                type: "nvarchar(100)",
                nullable: true);
        }
    }
}
