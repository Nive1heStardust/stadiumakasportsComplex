using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportsComplexManagementAPI.Data;
using SportsComplexManagementAPI.Models;

namespace SportsComplexManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SportsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SportsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Sports
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Sport>>> GetSports()
        {
            return await _context.Sports
                .Include(s => s.Teams)
                .Include(s => s.Tournaments)
                .ToListAsync();
        }

        // GET: api/Sports/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Sport>> GetSport(int id)
        {
            var sport = await _context.Sports
                .Include(s => s.Teams)
                .Include(s => s.Tournaments)
                .FirstOrDefaultAsync(s => s.SportID == id);

            if (sport == null) return NotFound();
            return sport;
        }

        // POST: api/Sports
        [HttpPost]
        public async Task<ActionResult<Sport>> CreateSport(Sport sport)
        {
            _context.Sports.Add(sport);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetSport), new { id = sport.SportID }, sport);
        }

        // PUT: api/Sports/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSport(int id, Sport updatedSport)
        {
            var sport = await _context.Sports.FindAsync(id);
            if (sport == null) return NotFound();

            sport.SportName = updatedSport.SportName;
            sport.Description = updatedSport.Description;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/Sports/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSport(int id)
        {
            var sport = await _context.Sports.FindAsync(id);
            if (sport == null) return NotFound();

            _context.Sports.Remove(sport);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
