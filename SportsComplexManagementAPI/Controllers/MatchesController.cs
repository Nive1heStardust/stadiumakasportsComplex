using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportsComplexManagementAPI.Data;
using SportsComplexManagementAPI.Models;

namespace SportsComplexManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MatchesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MatchesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Matches
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Match>>> GetMatches()
        {
            return await _context.Matches
                .Include(m => m.Tournament)
                .Include(m => m.Score)
                .ToListAsync();
        }

        // GET: api/Matches/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Match>> GetMatch(int id)
        {
            var match = await _context.Matches
                .Include(m => m.Tournament)
                .Include(m => m.Score)
                .FirstOrDefaultAsync(m => m.MatchID == id);

            if (match == null) return NotFound();
            return match;
        }

        // POST: api/Matches
        [HttpPost]
        public async Task<ActionResult<Match>> CreateMatch(Match match)
        {
            // Validate Tournament
            var tournamentExists = await _context.Tournaments.AnyAsync(t => t.TournamentID == match.TournamentID);
            if (!tournamentExists) return BadRequest("Tournament does not exist.");

            // Validate Teams
            var teamAExists = await _context.Teams.AnyAsync(t => t.TeamID == match.TeamAID);
            var teamBExists = await _context.Teams.AnyAsync(t => t.TeamID == match.TeamBID);
            if (!teamAExists || !teamBExists) return BadRequest("One or both teams do not exist.");

            _context.Matches.Add(match);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetMatch), new { id = match.MatchID }, match);
        }

        // PUT: api/Matches/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMatch(int id, Match updatedMatch)
        {
            var match = await _context.Matches.FindAsync(id);
            if (match == null) return NotFound();

            match.TournamentID = updatedMatch.TournamentID;
            match.TeamAID = updatedMatch.TeamAID;
            match.TeamBID = updatedMatch.TeamBID;
            match.MatchDate = updatedMatch.MatchDate;
            match.StartTime = updatedMatch.StartTime;
            match.EndTime = updatedMatch.EndTime;
            match.Status = updatedMatch.Status;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/Matches/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMatch(int id)
        {
            var match = await _context.Matches.FindAsync(id);
            if (match == null) return NotFound();

            _context.Matches.Remove(match);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
