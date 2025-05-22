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
        public IActionResult Get()
        {
            return Ok(_logic.;
        }
        // GET: api/Routey
        [HttpGet("shapes")]
        public IActionResult Get()
        {
            var list = _logic.Get();
            return Ok(list);
        }
        // GET: api/Routey
        [HttpGet("stops")]
        public IActionResult Get()
        {
            var list = _logic.Get();
            return Ok(list);
        }
        // GET: api/Routey
        [HttpGet("stop_times")]
        public IActionResult Get()
        {
            var list = _logic.Get();
            return Ok(list);
        }
        // GET: api/Routey
        [HttpGet("trips")]
        public IActionResult Get()
        {
            var list = _logic.Get();
            return Ok(list);
        }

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
        }
    }
}
