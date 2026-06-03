using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Traffic_lights.Data;
using Traffic_lights.Models;
using Traffic_lights.Dto;

namespace Traffic_lights.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PoliceOfficersController : ControllerBase
    {
        private readonly AppDbContext _db;

        public PoliceOfficersController(AppDbContext db)
        {
            _db = db;
        }

        // 1. GET: api/PoliceOfficers
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PoliceOfficer>>> GetOfficers()
        {
            return await _db.PoliceOfficers.ToListAsync();
        }

        // 2. GET: api/PoliceOfficers/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PoliceOfficer>> GetOfficerById(int id)
        {
            var officer = await _db.PoliceOfficers.FindAsync(id);

            if (officer == null)
            {
                return NotFound($"Officer with ID {id} does not exist.");
            }

            return officer;
        }

        // 3. POST: api/PoliceOfficers
        [HttpPost]
        public async Task<ActionResult<PoliceOfficer>> CreateOfficer([FromBody] CreateOfficerDto dto)
        {
            // Validate unique BadgeNumber
            var badgeExists = await _db.PoliceOfficers.AnyAsync(o => o.BadgeNumber == dto.BadgeNumber);
            if (badgeExists)
            {
                return BadRequest($"An officer with Badge Number '{dto.BadgeNumber}' already exists.");
            }

            var officer = new PoliceOfficer
            {
                FullName = dto.FullName,
                BadgeNumber = dto.BadgeNumber,
                Station = dto.Station,
                Phone = dto.Phone
            };

            _db.PoliceOfficers.Add(officer);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetOfficerById), new { id = officer.OfficerId }, officer);
        }

        // 4. PUT: api/PoliceOfficers/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOfficer(int id, [FromBody] UpdateOfficerDto dto)
        {
            var officer = await _db.PoliceOfficers.FindAsync(id);
            if (officer == null)
            {
                return NotFound($"Officer with ID {id} not found.");
            }

            // Check if badge is changing and if it conflicts with another officer
            if (officer.BadgeNumber != dto.BadgeNumber)
            {
                var badgeExists = await _db.PoliceOfficers.AnyAsync(o => o.BadgeNumber == dto.BadgeNumber && o.OfficerId != id);
                if (badgeExists)
                {
                    return BadRequest($"Badge Number '{dto.BadgeNumber}' is already assigned to another officer.");
                }
            }

            officer.FullName = dto.FullName;
            officer.BadgeNumber = dto.BadgeNumber;
            officer.Station = dto.Station;
            officer.Phone = dto.Phone;

            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!OfficerExists(id)) return NotFound();
                else throw;
            }

            return NoContent();
        }

        // 5. DELETE: api/PoliceOfficers/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOfficer(int id)
        {
            var officer = await _db.PoliceOfficers
                .Include(o => o.Overrides)
                .FirstOrDefaultAsync(o => o.OfficerId == id);

            if (officer == null)
            {
                return NotFound($"Officer with ID {id} not found.");
            }

            // Safety check: Prevent deleting an officer if they have historical override data
            if (officer.Overrides.Any())
            {
                return BadRequest("Cannot delete this officer because they have logged traffic overrides in the system history.");
            }

            _db.PoliceOfficers.Remove(officer);
            await _db.SaveChangesAsync();

            return Ok(new { message = $"Officer '{officer.FullName}' successfully removed." });
        }

        private bool OfficerExists(int id)
        {
            return _db.PoliceOfficers.Any(e => e.OfficerId == id);
        }
    }
}

   