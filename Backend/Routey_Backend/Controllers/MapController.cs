using Microsoft.AspNetCore.Mvc;
using Routey_Backend.Logic.DTO;
using Routey_Backend.Logic.Interfaces;

namespace Routey_Backend.Controllers
{
    [Route("api/Routey/[controller]")]
    [ApiController]
    public class MapController : ControllerBase
    {
        private readonly IMapHandlerLogic _mapHandlerLogic;

        public MapController(IMapHandlerLogic mapHandlerLogic)
        {
            _mapHandlerLogic = mapHandlerLogic;
        }

        [HttpPost("closures")]
        public async Task<IActionResult> SubmitClosures([FromBody] List<ClosurePointDTO> points)
        {
            try
            {
                var validWayIds = await _mapHandlerLogic.ValidateClosureAsync(points);

                return Ok(new { message = "Sikeres validálás és mentés!", wayIds = validWayIds });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Hiba történt a feldolgozás során.", details = ex.Message });
            }
        }


        [HttpGet("getClosures")]
        public async Task<IActionResult> GetClosures()
        {
            try
            {
                var closures = await _mapHandlerLogic.GetClosuresAsync();
                return Ok(closures);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Hiba történt a lekérdezés során.", details = ex.Message });
            }
        }

        [HttpDelete("deleteClosure/{wayId}")]
        public async Task<IActionResult> DeleteClosure(long wayId)
        {
            try
            {
                bool success = await _mapHandlerLogic.DeleteClosureAsync(wayId);
                if (success)
                    return Ok(new { message = "Sikeres törlés!" });
                else
                    return NotFound(new { message = "Nem található a megadott wayId-vel zárás." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Hiba történt a törlés során.", details = ex.Message });
            }
        }
    }
}

