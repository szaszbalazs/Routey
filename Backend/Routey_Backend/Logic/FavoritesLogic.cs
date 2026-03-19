using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Routey_Backend.Logic.DTO;
using Routey_Backend.Logic.Interfaces;
using Routey_Backend.Models;
using Routey_Backend.Repository;

namespace Routey_Backend.Logic
{
    public class FavoritesLogic : IFavoritesLogic
    {
        private readonly RouteyDB _context;
        private readonly IMemoryCache _cache;

        public FavoritesLogic(RouteyDB context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        public async Task<List<FavoriteLocation>> GetLocationsAsync(string userId)
        {
            string cacheKey = $"FavLocations_{userId}";

            if (!_cache.TryGetValue(cacheKey, out List<FavoriteLocation>? favorites))
            {
                favorites = await _context.FavoriteLocations
                    .Where(f => f.UserId == userId)
                    .ToListAsync();

                var cacheOptions = new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(TimeSpan.FromMinutes(10));

                _cache.Set(cacheKey, favorites, cacheOptions);
            }

            return favorites!;
        }

        public async Task<FavoriteLocation> AddLocationAsync(string userId, AddFavLocationDto dto)
        {
            var newLocation = new FavoriteLocation
            {
                UserId = userId,
                Name = dto.Name,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude
            };

            _context.FavoriteLocations.Add(newLocation);
            await _context.SaveChangesAsync();
            _cache.Remove($"FavLocations_{userId}");

            return newLocation;
        }

        public async Task<bool> DeleteLocationAsync(string userId, int locationId)
        {
            var location = await _context.FavoriteLocations
                .FirstOrDefaultAsync(f => f.Id == locationId && f.UserId == userId);

            if (location == null) return false;

            _context.FavoriteLocations.Remove(location);
            await _context.SaveChangesAsync();

            _cache.Remove($"FavLocations_{userId}");

            return true;
        }

        public async Task<List<FavoriteStop>> GetStopsAsync(string userId)
        {
            string cacheKey = $"FavStops_{userId}";

            if (!_cache.TryGetValue(cacheKey, out List<FavoriteStop>? favorites))
            {
                favorites = await _context.FavoriteStops
                    .Where(f => f.UserId == userId)
                    .ToListAsync();

                var cacheOptions = new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(TimeSpan.FromMinutes(10));

                _cache.Set(cacheKey, favorites, cacheOptions);
            }

            return favorites!;
        }

        public async Task<FavoriteStop> AddStopsAsync(string userId, AddFavStopDto dto)
        {
            var newStop = new FavoriteStop
            {
                UserId = userId,
                Name = dto.Name,
                StopId = dto.StopId,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude
            };

            _context.FavoriteStops.Add(newStop);
            await _context.SaveChangesAsync();

            _cache.Remove($"FavStops_{userId}");

            return newStop;
        }

        public async Task<bool> DeleteStopsAsync(string userId, int stopId)
        {
            var stop = await _context.FavoriteStops
                .FirstOrDefaultAsync(f => f.Id == stopId && f.UserId == userId);

            if (stop == null) return false;

            _context.FavoriteStops.Remove(stop);
            await _context.SaveChangesAsync();

            _cache.Remove($"FavStops_{userId}");

            return true;
        }

        public async Task<List<FavoriteRoute>> GetRoutesAsync(string userId)
        {
            string cacheKey = $"FavRoutes_{userId}";

            if (!_cache.TryGetValue(cacheKey, out List<FavoriteRoute>? favorites))
            {
                favorites = await _context.FavoriteRoutes
                    .Where(f => f.UserId == userId)
                    .ToListAsync();

                var cacheOptions = new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(TimeSpan.FromMinutes(10));

                _cache.Set(cacheKey, favorites, cacheOptions);
            }

            return favorites!;
        }

        public async Task<FavoriteRoute> AddRoutesAsync(string userId, AddFavRouteDto dto)
        {
            var newRoute = new FavoriteRoute
            {
                UserId = userId,
                Name = dto.Name,
                RouteIds = dto.RouteIds,
                DisplayPath = dto.DisplayPath,
                FromLat = dto.FromLat,
                FromLon = dto.FromLon,
                FromName = dto.FromName,
                ToLat = dto.ToLat,
                ToLon = dto.ToLon,
                ToName = dto.ToName
            };

            _context.FavoriteRoutes.Add(newRoute);
            await _context.SaveChangesAsync();

            _cache.Remove($"FavRoutes_{userId}");

            return newRoute;
        }

        public async Task<bool> DeleteRoutesAsync(string userId, int routeId)
        {
            var route = await _context.FavoriteRoutes
                .FirstOrDefaultAsync(f => f.Id == routeId && f.UserId == userId);

            if (route == null) return false;

            _context.FavoriteRoutes.Remove(route);
            await _context.SaveChangesAsync();

            _cache.Remove($"FavRoutes_{userId}");

            return true;
        }
    }
}