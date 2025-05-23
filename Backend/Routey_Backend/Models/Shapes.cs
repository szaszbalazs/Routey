using CsvHelper.Configuration.Attributes;
using System.ComponentModel.DataAnnotations;

namespace Routey_Backend.Models
{
    public class Shapes
    {
        [Key]
        public int ID { get; set; }

        [Name("shape_id")]
        public string? ShapeId { get; set; }

        [Name("shape_pt_sequence")]
        public string? ShapePtSequence { get; set; }

        [Name("shape_pt_lat")]
        public double ShapePtLat { get; set; }

        [Name("shape_pt_lon")]
        public double ShapePtLon { get; set; }

        [Name("shape_dist_traveled")]
        public float ShapeDistTraveled { get; set; }
    }
}
