using CsvHelper.Configuration.Attributes;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Routey_Backend.Models
{
    [Table("routes")]
    public class Routes
    {
        [Key]
        [Name("route_id")]
        [Column("route_id")]
        [Required]
        public string RouteId { get; set; } = null!;

        [Name("agency_id")]
        [Column("agency_id")]
        public string? AgencyId { get; set; }

        [Name("route_short_name")]
        [Column("route_short_name")]
        public string? RouteShortName { get; set; }

        [Name("route_long_name")]
        [Column("route_long_name")]
        public string? RouteLongName { get; set; }

        [Name("route_type")]
        [Column("route_type")]
        public int RouteType { get; set; }

        [Name("route_desc")]
        [Column("route_desc")]
        public string? RouteDesc { get; set; }

        [Name("route_color")]
        [Column("route_color")]
        [MaxLength(6)]
        public string? RouteColor { get; set; }

        [Name("route_text_color")]
        [Column("route_text_color")]
        [MaxLength(6)]
        public string? RouteTextColor { get; set; }

        [Name("route_sort_order")]
        [Column("route_sort_order")]
        public int? RouteSortOrder { get; set; }
    }
}
