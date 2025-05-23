using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Routey_Backend.Logic;
using Routey_Backend.Logic.Interfaces;
using Routey_Backend.Models;
using Routey_Backend.Repository;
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
        [HttpGet("routes")]
        public IActionResult GetRoutes()
        {
            return Ok(_logic.Get<Routes>());
        }

        // GET: api/Routey
        [HttpGet("shapes")]
        public IActionResult GetShapes()
        {
            return Ok(_logic.Get<Shapes>());
        }

        // GET: api/Routey
        [HttpGet("stops")]
        public IActionResult GetStops()
        {
            return Ok(_logic.Get<Stops>());
        }

        // GET: api/Routey
        [HttpGet("stop_times")]
        public IActionResult GetStopTimes()
        {
            return Ok(_logic.Get<StopTimes>());
        }

        // GET: api/Routey
        [HttpGet("trips")]
        public IActionResult GetTrips()
        {
            return Ok(_logic.Get<Trips>());
        }

        // GET: api/Routey
        [HttpGet("pathways")]
        public IActionResult GetPathways()
        {
            return Ok(_logic.Get<Pathways>());
        }

        /*
        // GET api/<RouteyController>/5
        [HttpGet("{id}")]
        [EnableCors]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<RouteyController>
        [HttpPost]
        public void Post([FromBody]string value)
        {
        }

        // PUT api/<RouteyController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody]string value)
        {
        }

        // DELETE api/<RouteyController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }*/
    }
}
