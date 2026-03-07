using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.ChangeTracking;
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
        private readonly IUserHandlingLogic _userHandlingLogic;

        public RouteyController(ILogic logic, IUserHandlingLogic userHandlingLogic)
        {
            _logic = logic;
            _userHandlingLogic = userHandlingLogic;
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
            [FromQuery] string tripID)
        {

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


        [HttpGet("GetUser")]
        public async Task<IActionResult> GetUser([FromQuery] string id)
        {
            try
            {
                var user = await _userHandlingLogic.GetUserAsync(id);
                return Ok(user);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost("CreateUser")]
        public async Task<IActionResult> CreateUser([FromBody] User user) 
        {
            if (user == null) return BadRequest("User data is missing.");

            await _userHandlingLogic.CreateUserAsync(user);
            return Ok("User created successfully.");
        }

        [HttpDelete("DeleteUser")]
        public async Task<IActionResult> DeleteUser([FromQuery] string id)
        {
            try
            {
                await _userHandlingLogic.DeleteUserAsync(id);
                return Ok("User deleted successfully.");
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPut("UpdateUser")]
        public async Task<IActionResult> UpdateUser([FromBody] User user)
        {
            if (user == null) return BadRequest("User data is missing.");

            try
            {
                await _userHandlingLogic.UpdateUserAsync(user);
                return Ok("User updated successfully.");
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] User loginData)
        {
            if (loginData == null || string.IsNullOrEmpty(loginData.Email) || string.IsNullOrEmpty(loginData.passwordHash))
                return BadRequest("Missing login credentials.");

            try
            {
                var user = await _userHandlingLogic.LoginAsync(loginData.Email, loginData.passwordHash);

                return Ok(user);
            }
            catch (Exception ex)
            {
                return Unauthorized(ex.Message);
            }
        }

    }

}
