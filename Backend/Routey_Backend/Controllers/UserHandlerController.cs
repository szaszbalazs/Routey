using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Routey_Backend.Logic.DTO;
using Routey_Backend.Logic.Interfaces;
using Routey_Backend.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Routey_Backend.Controllers
{
    [Route("api/Routey/[controller]")]
    [ApiController]
    [Authorize]
    public class UserHandlerController : ControllerBase
    {
        private readonly IUserHandlingLogic _userHandlingLogic;
        private readonly IConfiguration _config;

        public UserHandlerController(IUserHandlingLogic logic, IConfiguration config)
        {
            _userHandlingLogic = logic;
            _config = config;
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
        [AllowAnonymous]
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
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            try
            {

                var user = await _userHandlingLogic.LoginAsync(dto.Email, dto.Password);
                

                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.UTF8.GetBytes(_config["Jwt:Key"]);

                var claims = new List<Claim>
                {
                    new Claim(JwtRegisteredClaimNames.Sub, user.Id),
                    new Claim(JwtRegisteredClaimNames.Email, user.Email),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
                };

                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(claims),
                    Expires = DateTime.UtcNow.AddHours(2),
                    Issuer = _config["Jwt:Issuer"],
                    Audience = _config["Jwt:Audience"],
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
                };

                var token = tokenHandler.CreateToken(tokenDescriptor);
                var jwtString = tokenHandler.WriteToken(token);

                return Ok(new
                {
                    Token = jwtString,
                    Id = user.Id,
                    Email = user.Email,
                    UserName = user.UserName,
                    Message = "Sikeres bejelentkezés!",

                    maxWalkDistance = user.MaxWalkDistance,
                    walkSpeed = user.WalkSpeed,
                    maxTransfers = user.MaxTransfers,
                    wheelChair = user.WheelChair
                });
            }
            catch (Exception ex)
            {
                return Unauthorized(ex.Message);
            }
        }

        [HttpPut("{userId}/preferences")]
        public async Task<IActionResult> UpdatePreferences(string userId, [FromBody] UserPreferencesDTO preferences)
        {
            try
            {
                var success = await _userHandlingLogic.UpdateUserPreferencesAsync(userId, preferences);

                if (!success)
                {
                    return NotFound(new { message = "Felhasználó nem található." });
                }

                return Ok(new { message = "Beállítások sikeresen mentve!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Hiba történt a mentés során.", error = ex.Message });
            }
        }
    }
    
}
