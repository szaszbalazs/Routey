using Microsoft.EntityFrameworkCore;
using Routey_Backend.Logic;
using Routey_Backend.Logic.Interfaces;
using Routey_Backend.Logic.Parsers;
using Routey_Backend.Repository;
using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;


namespace Routey_Backend
{
    public class Program
    {
        public static void Main(string[] args)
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
                    Description = "API for public transit routing data (PostgreSQL)"
                });
            });

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                });
            });
            var connectionString = "Host=localhost;Database=Routey-GTFS;Username=postgres;Password=asd";

            builder.Services.AddDbContext<RouteyDB>(options =>
            {
                options.UseNpgsql(connectionString);
            });

            builder.Services.AddScoped<ILogic, RouteyLogic>();
            builder.Services.AddScoped<IFavoritesLogic, FavoritesLogic>();
            builder.Services.AddScoped<IUserHandlingLogic, UserHandlingLogic>();
            builder.Services.AddHttpClient<IMapHandlerLogic, MapHandlerLogic>();
            builder.Services.AddHttpClient<IRouteOptimizationLogic, RouteOptimizationLogic>();
            builder.Services.AddMemoryCache();

            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = builder.Configuration["Jwt:Issuer"],
                    ValidAudience = builder.Configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
                };
            });

            builder.Services.AddAuthorization();
            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            app.UseRouting();
            app.UseCors("AllowAll");
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();

            app.Run();
        }
    }
}