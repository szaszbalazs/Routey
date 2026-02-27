using CsvHelper.Configuration.Attributes;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Routey_Backend.Models
{
    [Table("stop_times")]
    public class StopTimes
    {

        [Column("trip_id")]
        [Name("trip_id")]
        public string TripId { get; set; } = null!;

        [Column("stop_id")]
        [Name("stop_id")]
        public string StopId { get; set; } = null!;

        [Column("arrival_time")]
        [Name("arrival_time")]
        public TimeSpan ArrivalTime { get; set; }

        [Column("departure_time")]
        [Name("departure_time")]
        public TimeSpan DepartureTime { get; set; }

        [Column("stop_sequence")]
        [Name("stop_sequence")]
        public int StopSequence { get; set; }

        [Column("stop_headsign")]
        [Name("stop_headsign")]
        public string? StopHeadsign { get; set; }

        [Column("pickup_type")]
        [Name("pickup_type")]
        public int? PickupType { get; set; }

        [Column("drop_off_type")]
        [Name("drop_off_type")]
        public int? DropOffType { get; set; }

        [Column("shape_dist_traveled")]
        [Name("shape_dist_traveled")]
        public double? ShapeDistTraveled { get; set; }
    }
}