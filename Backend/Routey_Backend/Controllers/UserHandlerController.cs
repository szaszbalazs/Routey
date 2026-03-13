using Microsoft.AspNetCore.Mvc;
using Routey_Backend.Logic.Interfaces;
using Routey_Backend.Models;

namespace Routey_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserHandlerController : ControllerBase
    {
        private readonly IUserHandlingLogic _userHandlingLogic;

        public UserHandlerController(IUserHandlingLogic logic)
        {
            _userHandlingLogic = logic;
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
        [HttpGet("GetUserByUserName")]
        public async Task<IActionResult> GetUserByUserName([FromQuery] string username)
        {
            try
            {
                var user = await _userHandlingLogic.GetUserByUserName(username);
                return Ok(user.Id);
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
