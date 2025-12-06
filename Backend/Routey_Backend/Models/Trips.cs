using CsvHelper.Configuration.Attributes;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Routey_Backend.Models
{
    [Table("trips")]
    public class Trips
    {
        [Column("route_id")]
        [Name("route_id")]
        public string RouteId { get; set; } = null!;

        [Key]
        [Column("trip_id")]
        [Name("trip_id")]
        public string TripId { get; set; } = null!;

        [Column("service_id")]
        [Name("service_id")]
        public string ServiceId { get; set; } = null!;

        [Column("trip_headsign")]
        [Name("trip_headsign")]
        public string? TripHeadsign { get; set; }

        [Column("direction_id")]
        [Name("direction_id")]
        public int? DirectionId { get; set; }

        [Column("block_id")]
        [Name("block_id")]
        public string? BlockId { get; set; }

        [Column("shape_id")]
        [Name("shape_id")]
        public string? ShapeId { get; set; }

        [Column("wheelchair_accessible")]
        [Name("wheelchair_accessible")]
        public int? WheelchairAccessible { get; set; }

        [Column("bikes_allowed")]
        [Name("bikes_allowed")]
        public int? BikesAllowed { get; set; }
    }
}
