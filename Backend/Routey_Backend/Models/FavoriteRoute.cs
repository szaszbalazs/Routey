using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Routey_Backend.Models
{
    [Table("favorite_routes")]
    public class FavoriteRoute
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }

        [Column("UserId")]
        public string UserId { get; set; }

        [Column("Name")]
        public string Name { get; set; }

        [Column("RouteIds")]
        public string RouteIds { get; set; }

        [Column("DisplayPath")]
        public string DisplayPath { get; set; }

        [ForeignKey("UserId")]
        public User? User { get; set; }

        [Column("FromLat")]
        public double FromLat { get; set; }

        [Column("FromLon")]
        public double FromLon { get; set; }

        [Column("FromName")]
        public string FromName { get; set; }

        [Column("ToLat")]
        public double ToLat { get; set; }

        [Column("ToLon")]
        public double ToLon { get; set; }

        [Column("ToName")]
        public string ToName { get; set; }
    }
}
