using ConcertApiJwt.Data;
using ConcertApiJwt.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class BandsController : ControllerBase
{
    private readonly AppDbContext _context;
    public BandsController(AppDbContext context) => _context = context;

    [Authorize(Roles = "User,Admin")]
    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _context.Bands.ToListAsync());

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Band band)
    {
        _context.Bands.Add(band);
        await _context.SaveChangesAsync();
        return Ok(band);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Band band)
    {
        var existing = await _context.Bands.FindAsync(id);
        if (existing == null) return NotFound();

        existing.Name = band.Name;
        existing.Genre = band.Genre;
        await _context.SaveChangesAsync();
        return Ok(existing);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await _context.Bands.FindAsync(id);
        if (existing == null) return NotFound();

        _context.Bands.Remove(existing);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
