using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Routey_Backend.Migrations
{
    /// <inheritdoc />
    public partial class AddUserPreferences : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MaxTransfers",
                table: "users",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MaxWalkDistance",
                table: "users",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "WalkSpeed",
                table: "users",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "WheelChair",
                table: "users",
                type: "boolean",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MaxTransfers",
                table: "users");

            migrationBuilder.DropColumn(
                name: "MaxWalkDistance",
                table: "users");

            migrationBuilder.DropColumn(
                name: "WalkSpeed",
                table: "users");

            migrationBuilder.DropColumn(
                name: "WheelChair",
                table: "users");
        }
    }
}
