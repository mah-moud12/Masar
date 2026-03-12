using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Masar.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddressOwned : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Addresses_City",
                table: "EndUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Addresses_Country",
                table: "EndUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Addresses_Street",
                table: "EndUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Addresses_City",
                table: "Drivers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Addresses_Country",
                table: "Drivers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Addresses_Street",
                table: "Drivers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Addresses_City",
                table: "Caregivers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Addresses_Country",
                table: "Caregivers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Addresses_Street",
                table: "Caregivers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Addresses_City",
                table: "Admins",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Addresses_Country",
                table: "Admins",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Addresses_Street",
                table: "Admins",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Addresses_City",
                table: "EndUsers");

            migrationBuilder.DropColumn(
                name: "Addresses_Country",
                table: "EndUsers");

            migrationBuilder.DropColumn(
                name: "Addresses_Street",
                table: "EndUsers");

            migrationBuilder.DropColumn(
                name: "Addresses_City",
                table: "Drivers");

            migrationBuilder.DropColumn(
                name: "Addresses_Country",
                table: "Drivers");

            migrationBuilder.DropColumn(
                name: "Addresses_Street",
                table: "Drivers");

            migrationBuilder.DropColumn(
                name: "Addresses_City",
                table: "Caregivers");

            migrationBuilder.DropColumn(
                name: "Addresses_Country",
                table: "Caregivers");

            migrationBuilder.DropColumn(
                name: "Addresses_Street",
                table: "Caregivers");

            migrationBuilder.DropColumn(
                name: "Addresses_City",
                table: "Admins");

            migrationBuilder.DropColumn(
                name: "Addresses_Country",
                table: "Admins");

            migrationBuilder.DropColumn(
                name: "Addresses_Street",
                table: "Admins");
        }
    }
}
