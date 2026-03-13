using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Routey_Backend.Models
{
    [Table("favorite_stops")]
    public class FavoriteStop
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }

        [Column("UserId")]
        public string UserId { get; set; }

        [Column("Name")]
        public string Name { get; set; }

        [Column("StopId")]
        public string StopId { get; set; }

        [ForeignKey("UserId")]
        public User? User { get; set; }

        [Column("Latitude")]
        public double Latitude { get; set; }

        [Column("Longitude")]
        public double Longitude { get; set; }
    }
}
