using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CampusLines.Migrations
{
    /// <inheritdoc />
    public partial class AddDriverRelationToStudent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RouteID",
                table: "Students",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Students_RouteID",
                table: "Students",
                column: "RouteID");

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Drivers_RouteID",
                table: "Students",
                column: "RouteID",
                principalTable: "Drivers",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Drivers_RouteID",
                table: "Students");

            migrationBuilder.DropIndex(
                name: "IX_Students_RouteID",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "RouteID",
                table: "Students");
        }
    }
}
