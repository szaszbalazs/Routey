using CsvHelper.Configuration.Attributes;
using Microsoft.EntityFrameworkCore;
using Routey_Backend.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Routey_Backend.Repository
{
    public class RouteyDB : DbContext
    {
        
        public DbSet<Routes> Routes { get; set; }
        public DbSet<Pathways> Pathways { get; set; }
        public DbSet<Shapes> Shapes { get; set; }
        public DbSet<Stops> Stops { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<StopTimes> StopTimes { get; set; }
        public DbSet<Trips> Trips { get; set; }
        public DbSet<FavoriteLocation> FavoriteLocations { get; set; }
        public DbSet<FavoriteStop> FavoriteStops { get; set; }
        public DbSet<FavoriteRoute> FavoriteRoutes { get; set; }

        public RouteyDB(DbContextOptions options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<StopTimes>().HasKey(st => new { st.TripId, st.StopSequence });

            modelBuilder.Entity<Shapes>().HasKey(s => new { s.ShapeId, s.ShapePtSequence });
        }


    }
}
