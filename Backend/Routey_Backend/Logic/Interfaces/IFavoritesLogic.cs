using Routey_Backend.Logic.DTO;
using Routey_Backend.Models;

namespace Routey_Backend.Logic.Interfaces
{
    public interface IFavoritesLogic
    {
        Task<FavoriteLocation> AddLocationAsync(string userId, AddFavLocationDto dto);
        Task<FavoriteRoute> AddRoutesAsync(string userId, AddFavRouteDto dto);
        Task<FavoriteStop> AddStopsAsync(string userId, AddFavStopDto dto);
        Task<bool> DeleteLocationAsync(string userId, int locationId);
        Task<bool> DeleteRoutesAsync(string userId, int routeId);
        Task<bool> DeleteStopsAsync(string userId, int stopId);
        Task<List<FavoriteLocation>> GetLocationsAsync(string userId);
        Task<List<FavoriteRoute>> GetRoutesAsync(string userId);
        Task<List<FavoriteStop>> GetStopsAsync(string userId);
    }
}