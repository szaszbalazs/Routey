using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Routey_Backend.Repository;

namespace Routey_Backend.Controllers
{
    [ApiController]
    [Route("api/Routey/[controller]")]
    public class StopsController : ControllerBase
    {
        private readonly RouteyDB _context;

        public StopsController(RouteyDB context)
        {
            _context = context;
        }

        // GET: api/Routey/Stops/search?query=blaha
        [HttpGet("search")]
        public async Task<IActionResult> SearchStops([FromQuery] string query)
        {
            if (string.IsNullOrWhiteSpace(query) || query.Length < 2)
                return Ok(new List<object>());

            var stops = await _context.Stops
                .Where(s => EF.Functions.ILike(s.StopName, $"%{query}%"))
                .Select(s => new
                {
                    id = s.StopId,
                    name = s.StopName,
                    lat = s.StopLat,
                    lon = s.StopLon
                })
                .Take(10)
                .ToListAsync();

            return Ok(stops);
        }
    }
}