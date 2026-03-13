using CsvHelper.Configuration.Attributes;
using System.ComponentModel.DataAnnotations.Schema;

namespace Routey_Backend.Models
{
    [Table("users")]
    public class User
    {
        [Column("Id")]
        [Name("Id")]
        public string? Id { get; set; }

        [Column("UserName")]
        [Name("UserName")]
        public string? UserName { get; set; }

        [Column("Email")]
        [Name("Email")]
        public string? Email { get; set; }

        [Column("passwordHash")]
        [Name("passwordHash")]
        public string? passwordHash { get; set; }

        public ICollection<FavoriteLocation>? FavoriteLocations { get; set; }
        public ICollection<FavoriteStop>? FavoriteStops { get; set; }
        public ICollection<FavoriteRoute>? FavoriteRoutes { get; set; }
    }
}
