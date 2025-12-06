using CsvHelper.Configuration.Attributes;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Routey_Backend.Models
{
    [Table("pathways")]
    public class Pathways
    {
        [Key]
        [Column("pathway_id")]
        [Name("pathway_id")]
        public string PathwayId { get; set; } = null!;

        [Column("pathway_mode")]
        [Name("pathway_mode")]
        public int PathwayMode { get; set; }

        [Column("is_bidirectional")]
        [Name("is_bidirectional")]
        public bool IsBidirectional { get; set; }

        [Column("from_stop_id")]
        [Name("from_stop_id")]
        public string FromStopId { get; set; } = null!;

        [Column("to_stop_id")]
        [Name("to_stop_id")]
        public string ToStopId { get; set; } = null!;

        [Column("traversal_time")]
        [Name("traversal_time")]
        public int? TraversalTime { get; set; }
    }
}
