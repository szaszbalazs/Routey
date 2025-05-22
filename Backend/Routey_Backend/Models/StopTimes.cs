using CsvHelper.Configuration.Attributes;
using System.ComponentModel.DataAnnotations;

namespace Routey_Backend.Models
{
    public class StopTimes
    {
        [Key]
        public int ID { get; set; }

        [Name("trip_id")]
        public string? TripId { get; set; }

        [Name("stop_id")]
        public string? StopId { get; set; }

        [Name("arrival_time")]
        public string? ArrivalTime { get; set; } 

        [Name("departure_time")]
        public string? DepartureTime { get; set; }

        [Name("stop_sequence")]
        public int? StopSequence { get; set; }

        [Name("stop_headsign")]
        public string? StopHeadsign { get; set; }

        [Name("pickup_type")]
        public int? PickupType { get; set; }

        [Name("drop_off_type")]
        public int? DropOffType { get; set; }

        [Name("shape_dist_traveled")]
        public float? ShapeDistTraveled { get; set; } 
    }
}
