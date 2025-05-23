using CsvHelper.Configuration.Attributes;
using System.ComponentModel.DataAnnotations;

namespace Routey_Backend.Models
{
    public class Trips
    {
        [Key]
        public int ID { get; set; }

        [Name("route_id")]
        public string RouteId { get; set; }

        [Name("trip_id")]
        public string TripId { get; set; }

        [Name("service_id")]
        public string ServiceId { get; set; }

        [Name("trip_headsign")]
        public string TripHeadsign { get; set; }

        [Name("direction_id")]
        public int DirectionId { get; set; }

        [Name("block_id")]
        public string BlockId { get; set; }

        [Name("shape_id")]
        public string ShapeId { get; set; }

        [Name("wheelchair_accessible")]
        public string? WheelchairAccessible { get; set; }

        [Name("bikes_allowed")]
        public string? BikesAllowed { get; set; }
    }
}
