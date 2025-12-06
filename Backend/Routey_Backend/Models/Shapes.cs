using CsvHelper.Configuration.Attributes;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Routey_Backend.Models
{
    [Table("shapes")]
    public class Shapes
    {
        [Key]
        [Column("shape_id")]
        [Name("shape_id")]
        public string ShapeId { get; set; } = null!;

        [Column("shape_pt_sequence")]
        [Name("shape_pt_sequence")]
        public int ShapePtSequence { get; set; }

        [Column("shape_pt_lat")]
        [Name("shape_pt_lat")]
        public double ShapePtLat { get; set; }

        [Column("shape_pt_lon")]
        [Name("shape_pt_lon")]
        public double ShapePtLon { get; set; }

        [Column("shape_dist_traveled")]
        [Name("shape_dist_traveled")]
        public double? ShapeDistTraveled { get; set; }
    }
}
