using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Routey_Backend.Migrations
{
    /// <inheritdoc />
    public partial class AddedLatLonToStops : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "Latitude",
                table: "favorite_stops",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "Longitude",
                table: "favorite_stops",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Latitude",
                table: "favorite_stops");

            migrationBuilder.DropColumn(
                name: "Longitude",
                table: "favorite_stops");
        }
    }
}
