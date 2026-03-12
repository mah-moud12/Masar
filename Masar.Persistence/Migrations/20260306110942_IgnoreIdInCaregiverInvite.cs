using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Masar.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class IgnoreIdInCaregiverInvite : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Id",
                table: "CaregiverInvites");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "CaregiverInvites",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
