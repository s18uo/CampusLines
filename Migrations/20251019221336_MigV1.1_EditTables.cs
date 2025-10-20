using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CampusLines.Migrations
{
    /// <inheritdoc />
    public partial class MigV11_EditTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Drivers_RouteID",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "Rating",
                table: "Drivers");

            migrationBuilder.RenameColumn(
                name: "RouteID",
                table: "Students",
                newName: "DriverId");

            migrationBuilder.RenameIndex(
                name: "IX_Students_RouteID",
                table: "Students",
                newName: "IX_Students_DriverId");

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Drivers_DriverId",
                table: "Students",
                column: "DriverId",
                principalTable: "Drivers",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Drivers_DriverId",
                table: "Students");

            migrationBuilder.RenameColumn(
                name: "DriverId",
                table: "Students",
                newName: "RouteID");

            migrationBuilder.RenameIndex(
                name: "IX_Students_DriverId",
                table: "Students",
                newName: "IX_Students_RouteID");

            migrationBuilder.AddColumn<float>(
                name: "Rating",
                table: "Drivers",
                type: "real",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Drivers_RouteID",
                table: "Students",
                column: "RouteID",
                principalTable: "Drivers",
                principalColumn: "ID");
        }
    }
}
