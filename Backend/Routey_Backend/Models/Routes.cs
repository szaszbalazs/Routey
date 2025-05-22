using CsvHelper.Configuration.Attributes;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Routey_Backend.Models
{
    public class Routes
    {
        [Key]
        public int ID { get; set; }

        [Name("agency_id")]
        public string AgencyId { get; set; }

       
        [Name("route_id")]
        public string RouteId { get; set; }

        [Name("route_short_name")]
        public string RouteShortName { get; set; }

        [Name("route_long_name")]
        public string RouteLongName { get; set; }

        [Name("route_type")]
        public string RouteType { get; set; }

        [Name("route_desc")]
        public string RouteDesc { get; set; }

        [Name("route_color")]
        public string RouteColor { get; set; }

        [Name("route_text_color")]
        public string RouteTextColor { get; set; }

        [Name("route_sort_order")]
        public string RouteSortOrder { get; set; }
    }
}
