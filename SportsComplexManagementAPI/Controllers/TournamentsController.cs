using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportsComplexManagementAPI.Data;
using SportsComplexManagementAPI.Models;

namespace SportsComplexManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TournamentsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TournamentsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Tournaments
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Tournament>>> GetTournaments()
        {
            var tournaments = await _context.Tournaments
                .Include(t => t.Sport)
                .Include(t => t.Matches)
                    .ThenInclude(m => m.Score)
                .ToListAsync();

            return Ok(tournaments);
        }

        // GET: api/Tournaments/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Tournament>> GetTournament(int id)
        {
            var tournament = await _context.Tournaments
                .Include(t => t.Sport)
                .Include(t => t.Matches)
                    .ThenInclude(m => m.Score)
                .FirstOrDefaultAsync(t => t.TournamentID == id);

            if (tournament == null) return NotFound("Tournament not found");

            return Ok(tournament);
        }

        // POST: api/Tournaments
        [HttpPost]
        public async Task<IActionResult> CreateTournament(Tournament tournament)
        {
            // Check if sport exists
            var sport = await _context.Sports.FindAsync(tournament.SportID);
            if (sport == null) return BadRequest("Sport not found");

            // Default status if not provided
            if (string.IsNullOrEmpty(tournament.Status))
                tournament.Status = "Scheduled";

            _context.Tournaments.Add(tournament);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Tournament created", tournamentId = tournament.TournamentID });
        }

        // PUT: api/Tournaments/UpdateStatus/5
        [HttpPut("UpdateStatus/{id}")]
        public async Task<IActionResult> UpdateTournamentStatus(int id, [FromQuery] string status)
        {
            var tournament = await _context.Tournaments.FindAsync(id);
            if (tournament == null) return NotFound("Tournament not found");

            tournament.Status = status;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Tournament status updated", tournamentId = id });
        }

        // POST: api/Tournaments/ScheduleMatch
        [HttpPost("ScheduleMatch")]
        public async Task<IActionResult> ScheduleMatch(Match match)
        {
            // Check tournament existence
            var tournament = await _context.Tournaments.FindAsync(match.TournamentID);
            if (tournament == null) return BadRequest("Tournament not found");

            // Optional: You can add team existence check here if needed

            // Default status
            if (string.IsNullOrEmpty(match.Status))
                match.Status = "Scheduled";

            _context.Matches.Add(match);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Match scheduled", matchId = match.MatchID });
        }

        // POST: api/Tournaments/AddScore/5
        [HttpPost("AddScore/{matchId}")]
        public async Task<IActionResult> AddScore(int matchId, Score score)
        {
            var match = await _context.Matches.FindAsync(matchId);
            if (match == null) return BadRequest("Match not found");

            score.MatchID = matchId;
            _context.Scores.Add(score);

            // Optional: update match status to completed
            match.Status = "Completed";

            await _context.SaveChangesAsync();
            return Ok(new { message = "Score added", scoreId = score.ScoreID });
        }

        // DELETE: api/Tournaments/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTournament(int id)
        {
            var tournament = await _context.Tournaments
                .Include(t => t.Matches)
                .FirstOrDefaultAsync(t => t.TournamentID == id);

            if (tournament == null) return NotFound("Tournament not found");

            // Delete related matches and scores
            foreach (var match in tournament.Matches)
            {
                var score = await _context.Scores.FirstOrDefaultAsync(s => s.MatchID == match.MatchID);
                if (score != null) _context.Scores.Remove(score);

                _context.Matches.Remove(match);
            }

            _context.Tournaments.Remove(tournament);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Tournament and related matches deleted", tournamentId = id });
        }
    }
}
