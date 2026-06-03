using Microsoft.AspNetCore.Mvc;
using Traffic_lights.Dto;
using Traffic_lights.Models;
using Traffic_lights.Services;

namespace Traffic_lights.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DriversController : ControllerBase
    {
        private readonly DriverService _driverService;

        public DriversController(DriverService driverService)
        {
            _driverService = driverService;
        }

        // GET: api/Drivers
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Driver>>> GetDrivers()
        {
            var drivers = await _driverService.GetAllDriversAsync();
            return Ok(drivers);
        }

        // GET: api/Drivers/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Driver>> GetDriverById(int id)
        {
            var driver = await _driverService.GetDriverByIdAsync(id);
            if (driver == null)
            {
                return NotFound($"Driver with ID {id} does not exist.");
            }
            return Ok(driver);
        }

        // POST: api/Drivers
        [HttpPost]
        public async Task<ActionResult<Driver>> CreateDriver([FromBody] CreateDriverDto dto)
        {
            var result = await _driverService.CreateDriverAsync(dto);
            if (result.Driver == null)
            {
                return BadRequest(result.ErrorMessage);
            }

            return CreatedAtAction(nameof(GetDriverById), new { id = result.Driver.DriverId }, result.Driver);
        }

        // PUT: api/Drivers/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDriver(int id, [FromBody] UpdateDriverDto dto)
        {
            var result = await _driverService.UpdateDriverAsync(id, dto);
            if (!result.Success)
            {
                if (result.ErrorMessage == "Driver not found.") return NotFound(result.ErrorMessage);
                return BadRequest(result.ErrorMessage);
            }

            return NoContent();
        }

        // DELETE: api/Drivers/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDriver(int id)
        {
            var completed = await _driverService.DeleteDriverAsync(id);
            if (!completed)
            {
                return NotFound($"Driver with ID {id} not found.");
            }

            return Ok(new { message = "Driver tracking account successfully unlinked from system." });
        }
    }
}
