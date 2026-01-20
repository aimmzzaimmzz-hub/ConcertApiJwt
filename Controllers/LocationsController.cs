using ConcertApiJwt.Data;
using ConcertApiJwt.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class LocationsController : ControllerBase
{
    private readonly AppDbContext _context;
    public LocationsController(AppDbContext context) => _context = context;
    [Authorize(Roles = "User,Admin")]

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _context.Locations.ToListAsync());

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Location location)
    {
        _context.Locations.Add(location);
        await _context.SaveChangesAsync();
        return Ok(location);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Location location)
    {
        var existing = await _context.Locations.FindAsync(id);
        if (existing == null) return NotFound();

        existing.Name = location.Name;
        existing.Address = location.Address;
        existing.Capacity = location.Capacity;
        await _context.SaveChangesAsync();
        return Ok(existing);
    }

    [Authorize(Roles = "Admin")]
    
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await _context.Locations.FindAsync(id);
        if (existing == null) return NotFound();

        _context.Locations.Remove(existing);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
