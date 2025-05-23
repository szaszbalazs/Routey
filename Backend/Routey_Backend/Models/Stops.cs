using CsvHelper.Configuration.Attributes;
using System.ComponentModel.DataAnnotations;

namespace Routey_Backend.Models
{
    public class Stops
    {
        [Key]
        public int ID { get; set; }

        [Name("stop_id")]
        public string StopId { get; set; }

        [Name("stop_name")]
        public string StopName { get; set; }

        [Name("stop_lat")]
        public double StopLat { get; set; }

        [Name("stop_lon")]
        public double StopLon { get; set; }

        [Name("stop_code")]
        public string StopCode { get; set; }

        [Name("location_type")]
        public string LocationType { get; set; }

        [Name("location_sub_type")]
        public string LocationSubType { get; set; }

        [Name("parent_station")]
        public string ParentStation { get; set; }

        [Name("wheelchair_boarding")]
        public string? WheelchairBoarding { get; set; }
    }
}
