using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Traffic_lights.Data;
using Traffic_lights.Dto;
using Traffic_lights.Models;

namespace Traffic_lights.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IntersectionController : ControllerBase
{
    private readonly AppDbContext _db;

    public IntersectionController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _db.Intersections.ToListAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var intersection = await _db.Intersections.FindAsync(id);
        return intersection == null ? NotFound($"Intersection {id} not found.") : Ok(intersection);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateIntersectionDto dto)
    {
        var intersection = new Intersection
        {
            Name = dto.Name,
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
            District = dto.District,
            Status = dto.Status
        };

        _db.Intersections.Add(intersection);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = intersection.IntersectionId }, intersection);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateIntersectionDto dto)
    {
        var intersection = await _db.Intersections.FindAsync(id);
        if (intersection == null) return NotFound($"Intersection {id} not found.");

        intersection.Name = dto.Name;
        intersection.Latitude = dto.Latitude;
        intersection.Longitude = dto.Longitude;
        intersection.District = dto.District;
        intersection.Status = dto.Status;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var intersection = await _db.Intersections.FindAsync(id);
        if (intersection == null) return NotFound($"Intersection {id} not found.");

        _db.Intersections.Remove(intersection);
        await _db.SaveChangesAsync();
        return Ok(new { message = $"Intersection '{intersection.Name}' deleted." });
    }
}
