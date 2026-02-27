using CsvHelper.Configuration.Attributes;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Routey_Backend.Models
{
    [Table("stops")]
    public class Stops // Tipp: Szebb lenne "Stop" névvel (egyes szám), de így is működik
    {
        [Key]
        [Column("stop_id")]
        [Name("stop_id")]
        public string StopId { get; set; } = null!;

        [Column("stop_name")]
        [Name("stop_name")]
        public string StopName { get; set; } = null!;

        [Column("stop_lat")]
        [Name("stop_lat")]
        public double StopLat { get; set; }

        [Column("stop_lon")]
        [Name("stop_lon")]
        public double StopLon { get; set; }

        [Column("stop_code")]
        [Name("stop_code")]
        public string? StopCode { get; set; }

        [Column("location_type")]
        [Name("location_type")]
        public int? LocationType { get; set; }

        [Column("location_sub_type")]
        [Name("location_sub_type")]
        public string? LocationSubType { get; set; }

        [Column("parent_station")]
        [Name("parent_station")]
        public string? ParentStation { get; set; }

        [Column("wheelchair_boarding")]
        [Name("wheelchair_boarding")]
        public int? WheelchairBoarding { get; set; }
    }
}