using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Routey_Backend.Logic.DTO;
using Routey_Backend.Logic.Interfaces;

namespace Routey_Backend.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/Routey/[controller]")]
    public class FavoritesController : ControllerBase
    {
        private readonly IFavoritesLogic _logic;

        public FavoritesController(IFavoritesLogic logic)
        {
            _logic = logic;
        }

        // GET: api/Routey/Favorites/user123/locations
        [HttpGet("{userId}/locations")]
        public async Task<IActionResult> GetLocations(string userId)
        {
            var locations = await _logic.GetLocationsAsync(userId);
            return Ok(locations);
        }

        // POST: api/Routey/Favorites/user123/locations
        [HttpPost("{userId}/locations")]
        public async Task<IActionResult> AddLocation(string userId, [FromBody] AddFavLocationDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.Name)) return BadRequest("Érvénytelen adatok.");

            var result = await _logic.AddLocationAsync(userId, dto);
            return Ok(result);
        }

        // DELETE: api/Routey/Favorites/user123/locations/5
        [HttpDelete("{userId}/locations/{locationId}")]
        public async Task<IActionResult> DeleteLocation(string userId, int locationId)
        {
            var success = await _logic.DeleteLocationAsync(userId, locationId);
            if (!success) return NotFound("A kedvenc nem található, vagy nincs jogosultságod törölni.");

            return Ok("Sikeresen törölve.");
        }

        // GET: api/Routey/Favorites/user123/stops
        [HttpGet("{userId}/stops")]
        public async Task<IActionResult> GetStops(string userId)
        {
            var stops = await _logic.GetStopsAsync(userId);
            return Ok(stops);
        }

        // POST: api/Routey/Favorites/user123/stops
        [HttpPost("{userId}/stops")]
        public async Task<IActionResult> AddStop(string userId, [FromBody] AddFavStopDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.Name)) return BadRequest("Érvénytelen adatok.");

            var result = await _logic.AddStopsAsync(userId, dto);
            return Ok(result);
        }

        // DELETE: api/Routey/Favorites/user123/stops/5
        [HttpDelete("{userId}/stops/{stopId}")]
        public async Task<IActionResult> DeleteStop(string userId, int stopId)
        {
            var success = await _logic.DeleteStopsAsync(userId, stopId);
            if (!success) return NotFound("A kedvenc nem található, vagy nincs jogosultságod törölni.");

            return Ok("Sikeresen törölve.");
        }

        // GET: api/Routey/Favorites/user123/routes
        [HttpGet("{userId}/routes")]
        public async Task<IActionResult> GetRoutes(string userId)
        {
            var routes = await _logic.GetRoutesAsync(userId);
            return Ok(routes);
        }

        // POST: api/Routey/Favorites/user123/routes
        [HttpPost("{userId}/routes")]
        public async Task<IActionResult> AddRoute(string userId, [FromBody] AddFavRouteDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.Name)) return BadRequest("Érvénytelen adatok.");

            var result = await _logic.AddRoutesAsync(userId, dto);
            return Ok(result);
        }

        // DELETE: api/Routey/Favorites/user123/routes/5
        [HttpDelete("{userId}/routes/{routeId}")]
        public async Task<IActionResult> DeleteRoute(string userId, int routeId)
        {
            var success = await _logic.DeleteRoutesAsync(userId, routeId);
            if (!success) return NotFound("A kedvenc nem található, vagy nincs jogosultságod törölni.");

            return Ok("Sikeresen törölve.");
        }
    }
}
