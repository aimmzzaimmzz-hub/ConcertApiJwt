using ConcertApiJwt.Models;
using ConcertApiJwt.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConcertApiJwt.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ConcertsController : ControllerBase
    {
        private readonly IConcertService _concertService;

        public ConcertsController(IConcertService concertService)
        {
            _concertService = concertService;
        }

        // GET: api/Concerts
        [HttpGet]
        public IActionResult Get()
        {
            var concerts = _concertService.GetAll();
            return Ok(concerts);
        }

        // POST: api/Concerts
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Create([FromBody] Concert concert)
        {
            var created = _concertService.Create(concert);
            return CreatedAtAction(nameof(Get), new { id = created.ConcertId }, created);
        }

        // PUT: api/Concerts/{id}
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Update(int id, [FromBody] Concert concert)
        {
            try
            {
                var updated = _concertService.Update(id, concert);
                return Ok(updated);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        // DELETE: api/Concerts/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var deleted = _concertService.Delete(id);
            if (!deleted) return NotFound($"Concert with id {id} not found.");
            return NoContent();
        }
    }
}
