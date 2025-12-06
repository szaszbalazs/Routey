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
                name: "Pathways",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PathwayId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PathwayMode = table.Column<int>(type: "int", nullable: false),
                    IsBidirectional = table.Column<bool>(type: "bit", nullable: false),
                    FromStopId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ToStopId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TraversalTime = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pathways", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Routes",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AgencyId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RouteId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RouteShortName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RouteLongName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RouteType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RouteDesc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RouteColor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RouteTextColor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RouteSortOrder = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Routes", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Shapes",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ShapeId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShapePtSequence = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShapePtLat = table.Column<double>(type: "float", nullable: false),
                    ShapePtLon = table.Column<double>(type: "float", nullable: false),
                    ShapeDistTraveled = table.Column<float>(type: "real", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Shapes", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Stops",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StopId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StopName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StopLat = table.Column<double>(type: "float", nullable: false),
                    StopLon = table.Column<double>(type: "float", nullable: false),
                    StopCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LocationType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LocationSubType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ParentStation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WheelchairBoarding = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stops", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "StopTimes",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TripId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StopId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ArrivalTime = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DepartureTime = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StopSequence = table.Column<int>(type: "int", nullable: true),
                    StopHeadsign = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PickupType = table.Column<int>(type: "int", nullable: true),
                    DropOffType = table.Column<int>(type: "int", nullable: true),
                    ShapeDistTraveled = table.Column<float>(type: "real", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StopTimes", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Trips",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RouteId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TripId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ServiceId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TripHeadsign = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DirectionId = table.Column<int>(type: "int", nullable: false),
                    BlockId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ShapeId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WheelchairAccessible = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BikesAllowed = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trips", x => x.ID);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Pathways");

            migrationBuilder.DropTable(
                name: "Routes");

            migrationBuilder.DropTable(
                name: "Shapes");

            migrationBuilder.DropTable(
                name: "Stops");

            migrationBuilder.DropTable(
                name: "StopTimes");

            migrationBuilder.DropTable(
                name: "Trips");
        }
    }
}
