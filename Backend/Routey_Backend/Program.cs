
using Microsoft.EntityFrameworkCore;
using Routey_Backend.Logic;
using Routey_Backend.Logic.Interfaces;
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

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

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

            builder.Services.AddDbContext<RouteyDB>(options => 
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                try
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<RouteyDB>();
                    dbContext.Database.EnsureCreated();
                    DownloadParser dp = new DownloadParser(dbContext);
                    await dp.Download();
                    await dp.DbSet();
                    ILogic routeyLogic = new RouteyLogic(dbContext);
                    Console.WriteLine(routeyLogic.Get(01410));
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Hiba a letöltés/parszolás során: " + ex.Message);
                    Console.WriteLine(ex.StackTrace);
                }
            }




            // Configure the HTTP request pipeline.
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
