using Microsoft.EntityFrameworkCore;
using Routey_Backend.Models;

namespace Routey_Backend.Repository
{
    public class RouteyDB : DbContext
    {
        
        public DbSet<Routes> Routes { get; set; }
       /*public DbSet<Pathways> Pathways { get; set; }
        public DbSet<Shapes> Shapes { get; set; }
        public DbSet<Stops> Stops { get; set; }
        public DbSet<StopTimes> StopTimes { get; set; }
        public DbSet<Trips> Trips { get; set; }*/

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=RouteyDB;Trusted_Connection=True;");
            
        }
        public RouteyDB(DbContextOptions options) : base(options) { }
        
    }
}
