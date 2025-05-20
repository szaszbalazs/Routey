using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Routey_Backend.Logic.Interfaces;
using TransitRealtime;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Routey_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RouteyController : ControllerBase
    {
        

        // GET: api/Routey
        [HttpGet]
        public async Task<IEnumerable<FeedEntity>> Get()
        {

            var url = "https://go.bkk.hu/api/query/v1/ws/gtfs-rt/full/VehiclePositions.pb?key=" + environment.GetEnvironmentKey(); // Replace this

            var results = new List<FeedEntity>();

            using var client = new HttpClient();
            var response = await client.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                var stream = await response.Content.ReadAsStreamAsync();
                var feed = FeedMessage.Parser.ParseFrom(stream);


                foreach (var entity in feed.Entity)
                {
                    results.Add(entity);
                }
            }
            return results;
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
    public class GtfsEntityDto
    {
        public string EntityId { get; set; }
        public string TripId { get; set; }
        public string VehicleId { get; set; }
        public string AlertText { get; set; }
    }
}
