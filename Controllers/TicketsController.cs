using ConcertApiJwt.Data;
using ConcertApiJwt.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private readonly AppDbContext _context;
    public TicketsController(AppDbContext context) => _context = context;

    [HttpGet]
    public async Task<IActionResult> GetAll() => 
        Ok(await _context.Tickets.Include(t => t.User).Include(t => t.Concert).ToListAsync());

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Ticket ticket)
    {
        ticket.PurchaseDate = DateTime.UtcNow;
        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync();
        return Ok(ticket);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Ticket ticket)
    {
        var existing = await _context.Tickets.FindAsync(id);
        if (existing == null) return NotFound();

        existing.UserId = ticket.UserId;
        existing.ConcertId = ticket.ConcertId;
        existing.PurchaseDate = ticket.PurchaseDate;
        await _context.SaveChangesAsync();
        return Ok(existing);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await _context.Tickets.FindAsync(id);
        if (existing == null) return NotFound();

        _context.Tickets.Remove(existing);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
