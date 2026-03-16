using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Routey_Backend.Migrations
{
    /// <inheritdoc />
    public partial class AddedEndpointsToRoutes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "FromLat",
                table: "favorite_routes",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "FromLon",
                table: "favorite_routes",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<string>(
                name: "FromName",
                table: "favorite_routes",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<double>(
                name: "ToLat",
                table: "favorite_routes",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "ToLon",
                table: "favorite_routes",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<string>(
                name: "ToName",
                table: "favorite_routes",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FromLat",
                table: "favorite_routes");

            migrationBuilder.DropColumn(
                name: "FromLon",
                table: "favorite_routes");

            migrationBuilder.DropColumn(
                name: "FromName",
                table: "favorite_routes");

            migrationBuilder.DropColumn(
                name: "ToLat",
                table: "favorite_routes");

            migrationBuilder.DropColumn(
                name: "ToLon",
                table: "favorite_routes");

            migrationBuilder.DropColumn(
                name: "ToName",
                table: "favorite_routes");
        }
    }
}
