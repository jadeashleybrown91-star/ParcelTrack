using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParcelTrack.Migrations
{
    /// <inheritdoc />
    public partial class AddDeliveryFeeAndDistance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Parcels",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "Recipient",
                table: "Parcels",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(40)",
                oldMaxLength: 40);

            migrationBuilder.AddColumn<decimal>(
                name: "DeliveryFee",
                table: "Parcels",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<double>(
                name: "Distance",
                table: "Parcels",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.UpdateData(
                table: "Parcels",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DeliveryFee", "Distance" },
                values: new object[] { 0m, 0.0 });

            migrationBuilder.UpdateData(
                table: "Parcels",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DeliveryFee", "Distance" },
                values: new object[] { 0m, 0.0 });

            migrationBuilder.UpdateData(
                table: "Parcels",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "DeliveryFee", "Distance" },
                values: new object[] { 0m, 0.0 });

            migrationBuilder.UpdateData(
                table: "Parcels",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "DeliveryFee", "Distance" },
                values: new object[] { 0m, 0.0 });

            migrationBuilder.UpdateData(
                table: "Parcels",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "DeliveryFee", "Distance" },
                values: new object[] { 0m, 0.0 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeliveryFee",
                table: "Parcels");

            migrationBuilder.DropColumn(
                name: "Distance",
                table: "Parcels");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Parcels",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Recipient",
                table: "Parcels",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);
        }
    }
}
