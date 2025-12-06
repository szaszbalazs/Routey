
using Microsoft.EntityFrameworkCore;
using Routey_Backend.Logic;
using Routey_Backend.Logic.Interfaces;
using Routey_Backend.Logic.Parsers;
using Routey_Backend.Repository;
using System;
using System.Threading.Tasks;
using TransitRealtime;

namespace Routey_Backend
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();

            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
                {

                    Version = "v1",
                    Title = "Routey API",
                    Description = "API for public transit routing data"
                });
            });

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", builder =>
                {
                    builder
                        .AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader();
                });
            });
            
            /*
            builder.Services.AddDbContext<RouteyDB>(options =>
                options.UseInMemoryDatabase("RouteyInMemoryDb"));
            */
            
            builder.Services.AddDbContext<RouteyDB>(options => options.UseSqlite("Data Source=bkk_gtfs.db"));

            /*
            builder.Services.AddDbContext<RouteyDB>(options =>
                options.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=RouteyDB;Trusted_Connection=True;MultipleActiveResultSets=True;TrustServerCertificate=True"));
            */

            builder.Services.AddScoped<ILogic, RouteyLogic>();
            builder.Services.AddScoped<DownloadParser>();

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                try
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<RouteyDB>();
                    var dp = scope.ServiceProvider.GetRequiredService<DownloadParser>();

                    await dbContext.Database.EnsureCreatedAsync();

                    if (!await dbContext.Stops.AnyAsync())
                    {
                        await dp.ClearDatabase();
                        await dp.Download();
                        await dp.DbSet();
                    }
                    else
                    {
                        if (await Repository.DailyUpdater.NeedsUpdateAsync())
                        {

                            await dbContext.Database.EnsureDeletedAsync();
                            await dbContext.Database.EnsureCreatedAsync();

                            await dp.ClearDatabase();
                            await dp.Download();
                            await dp.DbSet();

                            Repository.DailyUpdater.SaveLastUpdateDate();
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Hiba a letöltés/parszolás során: " + ex.Message);
                    Console.WriteLine(ex.StackTrace);
                }
            }

            if (app.Environment.IsDevelopment()) 
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            app.UseRouting();
            app.UseHttpsRedirection();
            app.UseCors("AllowAll");
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }

}
