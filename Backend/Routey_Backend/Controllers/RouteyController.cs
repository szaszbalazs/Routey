using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Routey_Backend.Logic;
using Routey_Backend.Logic.Interfaces;
using Routey_Backend.Models;
using Routey_Backend.Repository;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using TransitRealtime;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Routey_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RouteyController : ControllerBase
    {
        private readonly ILogic _logic;

        public RouteyController(ILogic logic)
        {
            _logic = logic;
        }

        // GET: api/Routey
        [HttpGet("Routes")]
        public IActionResult GetRoutes()
        {
            return Ok(_logic.Get<Routes>());
        }

        [HttpGet("NearestStop")]
        public IActionResult GetNearestStop([FromQuery] string[] coords)
        {
            var result = _logic.FindNearestStops(coords);
            return Ok(result);
        }

        [HttpGet("StopsByVehicle")]
        public IActionResult GetStopsByVehicle([FromQuery] string vehicle)
        {
            return Ok(_logic.FindStopsByVehicle(vehicle));
        }


        //startStopId, endStopId, departureTime
        [HttpPost("FindRoute")]
        public ActionResult<Journey> FindRoute([FromQuery] string[] parameters)
        {
            var departure = TimeSpan.Parse(parameters[2]);

            var journey = _logic.FindOptimalRoute(
                parameters[0],
                parameters[1],
                departure);

            return Ok(journey);
        }

        //kellene egy, ami timespanen belül megadja egy megálló tripjeit
        //Másik a tripId-hez serve-el shape-et
        
        [HttpGet("GetShapesByStopId")]
        public IActionResult GetShapesByStopId(
            [FromQuery] string stopID,
            [FromQuery] TimeSpan? begin = null,
            [FromQuery] TimeSpan? end = null)
        {
            TimeSpan finalBegin = begin ?? DateTime.Now.TimeOfDay;
            TimeSpan finalEnd = end ?? finalBegin.Add(TimeSpan.FromMinutes(2));

            var trips = _logic.GetTripsByTimeAtStop(_logic.GetStop(stopID), finalBegin, finalEnd);


            return Ok(_logic.GetShapesByTripID(trips.First().TripId));
        }

        [HttpGet("GetShapesByTripID")]
        public IActionResult GetShapesByTripID(
            [FromQuery] string tripID){

            return Ok(_logic.GetShapesByTripID(tripID));
        }

        [HttpGet("GetTripsByTimeAtStop")]
        public IActionResult GetTripsByTimeAtStop(
            [FromQuery] string stopID,
            [FromQuery] TimeSpan? begin = null,
            [FromQuery] TimeSpan? end = null)
        {
            TimeSpan finalBegin = begin ?? DateTime.Now.TimeOfDay;
            TimeSpan finalEnd = end ?? finalBegin.Add(TimeSpan.FromMinutes(2));

            var trips = _logic.GetTripsByTimeAtStop(_logic.GetStop(stopID), finalBegin, finalEnd);

            return Ok(trips);
        }

        //start, end form: "lan,lon"
        [HttpGet("PlanJourney")]
        public IActionResult PlanJourney([FromQuery] string startCoords, [FromQuery] string endCoords, [FromQuery] string clientTime)
        {
            var startArray = startCoords.Split(',');
            var endArray = endCoords.Split(',');
            var clientTimeParsed = TimeSpan.Parse(clientTime);

            var startStop = _logic.FindNearestStops(startArray).FirstOrDefault();
            var endStop = _logic.FindNearestStops(endArray).FirstOrDefault();
            var result = _logic.FindOptimalRoute(
                startStop.stopId,
                endStop.stopId,
                clientTimeParsed);

            return Ok(result);
        }
    }
}
