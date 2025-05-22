using CsvHelper.Configuration.Attributes;
using System.ComponentModel.DataAnnotations;

namespace Routey_Backend.Models
{
    public class Pathways
    {
        [Key]
        public int ID { get; set; }

        [Name("pathway_id")]
        public string PathwayId { get; set; }

        [Name("pathway_mode")]
        public int PathwayMode { get; set; }

        [Name("is_bidirectional")]
        public bool IsBidirectional { get; set; }

        [Name("from_stop_id")]
        public string FromStopId { get; set; }

        [Name("to_stop_id")]
        public string ToStopId { get; set; }

        [Name("traversal_time")]
        public string TraversalTime { get; set; }
    }
}
