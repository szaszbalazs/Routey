using Microsoft.AspNetCore.Mvc;
using Routey_Backend.Logic;
using Routey_Backend.Logic.DTO;
using Routey_Backend.Logic.Interfaces;

namespace Routey_Backend.Controllers
{
    [ApiController]
    [Route("api/Routey/[controller]")]
    public class RoutePlannerController : ControllerBase
    {
        private readonly IRouteOptimizationLogic _plannerLogic;

        public RoutePlannerController(IRouteOptimizationLogic plannerLogic)
        {
            _plannerLogic = plannerLogic;
        }

        [HttpPost("Plan")]
        public async Task<IActionResult> PlanRoute([FromBody] PlanRequestDTO request)
        {
            var result = await _plannerLogic.GetOptimizedRoutesAsync(request);
            return Ok(result);
        }

        [HttpGet("SearchStops")]
        public async Task<IActionResult> SearchStops([FromQuery] string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return BadRequest();
            var result = await _plannerLogic.SearchStopsAsync(query);
            return Ok(result);
        }

        [HttpGet("TripDelay")]
        public async Task<IActionResult> GetTripDelay([FromQuery] string tripId)
        {
            if (string.IsNullOrWhiteSpace(tripId)) return BadRequest();
            var result = await _plannerLogic.GetTripDelayAsync(tripId);
            return Ok(result);
        }
    }
}