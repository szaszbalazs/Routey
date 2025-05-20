using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Routey_Backend.Models
{
    public class Routes
    {
        public string AgencyId { get; set; }
        
        [Key]
        public int RouteId { get; set; }
        public string RouteShortName { get; set; }
        public string RouteLongName { get; set; }
        public string RouteType { get; set; }
        public string RouteDesc { get; set; }
        public string RouteColor { get; set; }
        public string RouteTextColor { get; set; }
        public string RouteSortOrder { get; set; }
    }
}
