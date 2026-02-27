using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Routey_Backend.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "pathways",
                columns: table => new
                {
                    pathway_id = table.Column<string>(type: "text", nullable: false),
                    pathway_mode = table.Column<int>(type: "integer", nullable: false),
                    is_bidirectional = table.Column<bool>(type: "boolean", nullable: false),
                    from_stop_id = table.Column<string>(type: "text", nullable: false),
                    to_stop_id = table.Column<string>(type: "text", nullable: false),
                    traversal_time = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pathways", x => x.pathway_id);
                });

            migrationBuilder.CreateTable(
                name: "routes",
                columns: table => new
                {
                    route_id = table.Column<string>(type: "text", nullable: false),
                    agency_id = table.Column<string>(type: "text", nullable: true),
                    route_short_name = table.Column<string>(type: "text", nullable: true),
                    route_long_name = table.Column<string>(type: "text", nullable: true),
                    route_type = table.Column<int>(type: "integer", nullable: false),
                    route_desc = table.Column<string>(type: "text", nullable: true),
                    route_color = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true),
                    route_text_color = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true),
                    route_sort_order = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_routes", x => x.route_id);
                });

            migrationBuilder.CreateTable(
                name: "shapes",
                columns: table => new
                {
                    shape_id = table.Column<string>(type: "text", nullable: false),
                    shape_pt_sequence = table.Column<int>(type: "integer", nullable: false),
                    shape_pt_lat = table.Column<double>(type: "double precision", nullable: false),
                    shape_pt_lon = table.Column<double>(type: "double precision", nullable: false),
                    shape_dist_traveled = table.Column<double>(type: "double precision", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_shapes", x => new { x.shape_id, x.shape_pt_sequence });
                });

            migrationBuilder.CreateTable(
                name: "stop_times",
                columns: table => new
                {
                    trip_id = table.Column<string>(type: "text", nullable: false),
                    stop_sequence = table.Column<int>(type: "integer", nullable: false),
                    stop_id = table.Column<string>(type: "text", nullable: false),
                    arrival_time = table.Column<TimeSpan>(type: "interval", nullable: false),
                    departure_time = table.Column<TimeSpan>(type: "interval", nullable: false),
                    stop_headsign = table.Column<string>(type: "text", nullable: true),
                    pickup_type = table.Column<int>(type: "integer", nullable: true),
                    drop_off_type = table.Column<int>(type: "integer", nullable: true),
                    shape_dist_traveled = table.Column<double>(type: "double precision", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_stop_times", x => new { x.trip_id, x.stop_sequence });
                });

            migrationBuilder.CreateTable(
                name: "stops",
                columns: table => new
                {
                    stop_id = table.Column<string>(type: "text", nullable: false),
                    stop_name = table.Column<string>(type: "text", nullable: false),
                    stop_lat = table.Column<double>(type: "double precision", nullable: false),
                    stop_lon = table.Column<double>(type: "double precision", nullable: false),
                    stop_code = table.Column<string>(type: "text", nullable: true),
                    location_type = table.Column<int>(type: "integer", nullable: true),
                    location_sub_type = table.Column<string>(type: "text", nullable: true),
                    parent_station = table.Column<string>(type: "text", nullable: true),
                    wheelchair_boarding = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_stops", x => x.stop_id);
                });

            migrationBuilder.CreateTable(
                name: "trips",
                columns: table => new
                {
                    trip_id = table.Column<string>(type: "text", nullable: false),
                    route_id = table.Column<string>(type: "text", nullable: false),
                    service_id = table.Column<string>(type: "text", nullable: false),
                    trip_headsign = table.Column<string>(type: "text", nullable: true),
                    direction_id = table.Column<int>(type: "integer", nullable: true),
                    block_id = table.Column<string>(type: "text", nullable: true),
                    shape_id = table.Column<string>(type: "text", nullable: true),
                    wheelchair_accessible = table.Column<int>(type: "integer", nullable: true),
                    bikes_allowed = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_trips", x => x.trip_id);
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    UserName = table.Column<string>(type: "text", nullable: false),
                    Email = table.Column<string>(type: "text", nullable: false),
                    passwordHash = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "pathways");

            migrationBuilder.DropTable(
                name: "routes");

            migrationBuilder.DropTable(
                name: "shapes");

            migrationBuilder.DropTable(
                name: "stop_times");

            migrationBuilder.DropTable(
                name: "stops");

            migrationBuilder.DropTable(
                name: "trips");

            migrationBuilder.DropTable(
                name: "users");
        }
    }
}
