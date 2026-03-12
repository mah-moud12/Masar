using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Masar.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDbContextDbSetDriverAndDriverEndUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Driver_EndUser_Driver_Driver_Id",
                table: "Driver_EndUser");

            migrationBuilder.DropForeignKey(
                name: "FK_Driver_EndUser_EndUsers_EndUser_Id",
                table: "Driver_EndUser");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Driver_EndUser",
                table: "Driver_EndUser");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Driver",
                table: "Driver");

            migrationBuilder.RenameTable(
                name: "Driver_EndUser",
                newName: "Driver_EndUsers");

            migrationBuilder.RenameTable(
                name: "Driver",
                newName: "Drivers");

            migrationBuilder.RenameIndex(
                name: "IX_Driver_EndUser_EndUser_Id",
                table: "Driver_EndUsers",
                newName: "IX_Driver_EndUsers_EndUser_Id");

            migrationBuilder.RenameIndex(
                name: "IX_Driver_EndUser_Driver_Id",
                table: "Driver_EndUsers",
                newName: "IX_Driver_EndUsers_Driver_Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Driver_EndUsers",
                table: "Driver_EndUsers",
                columns: new[] { "Driver_Id", "EndUser_Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Drivers",
                table: "Drivers",
                column: "Driver_Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Driver_EndUsers_Drivers_Driver_Id",
                table: "Driver_EndUsers",
                column: "Driver_Id",
                principalTable: "Drivers",
                principalColumn: "Driver_Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Driver_EndUsers_EndUsers_EndUser_Id",
                table: "Driver_EndUsers",
                column: "EndUser_Id",
                principalTable: "EndUsers",
                principalColumn: "EndUser_Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Driver_EndUsers_Drivers_Driver_Id",
                table: "Driver_EndUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_Driver_EndUsers_EndUsers_EndUser_Id",
                table: "Driver_EndUsers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Drivers",
                table: "Drivers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Driver_EndUsers",
                table: "Driver_EndUsers");

            migrationBuilder.RenameTable(
                name: "Drivers",
                newName: "Driver");

            migrationBuilder.RenameTable(
                name: "Driver_EndUsers",
                newName: "Driver_EndUser");

            migrationBuilder.RenameIndex(
                name: "IX_Driver_EndUsers_EndUser_Id",
                table: "Driver_EndUser",
                newName: "IX_Driver_EndUser_EndUser_Id");

            migrationBuilder.RenameIndex(
                name: "IX_Driver_EndUsers_Driver_Id",
                table: "Driver_EndUser",
                newName: "IX_Driver_EndUser_Driver_Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Driver",
                table: "Driver",
                column: "Driver_Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Driver_EndUser",
                table: "Driver_EndUser",
                columns: new[] { "Driver_Id", "EndUser_Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_Driver_EndUser_Driver_Driver_Id",
                table: "Driver_EndUser",
                column: "Driver_Id",
                principalTable: "Driver",
                principalColumn: "Driver_Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Driver_EndUser_EndUsers_EndUser_Id",
                table: "Driver_EndUser",
                column: "EndUser_Id",
                principalTable: "EndUsers",
                principalColumn: "EndUser_Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
