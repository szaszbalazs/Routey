using Routey_Backend.Logic.DTO;
using System.Text.Json.Nodes;

namespace Routey_Backend.Logic.Interfaces
{
    public interface IRouteOptimizationLogic
    {
        Task<List<JsonObject>> GetOptimizedRoutesAsync(PlanRequestDTO request);
        Task<JsonObject> SearchStopsAsync(string searchQuery);
        Task<JsonObject> GetTripDelayAsync(string tripId);
    }
}