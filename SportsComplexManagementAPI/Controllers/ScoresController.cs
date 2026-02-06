using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportsComplexManagementAPI.Data;
using SportsComplexManagementAPI.Models;

namespace SportsComplexManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ScoresController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ScoresController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Scores
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Score>>> GetScores()
        {
            return await _context.Scores
                .Include(s => s.Match)
                .ToListAsync();
        }

        // GET: api/Scores/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Score>> GetScore(int id)
        {
            var score = await _context.Scores
                .Include(s => s.Match)
                .FirstOrDefaultAsync(s => s.ScoreID == id);

            if (score == null) return NotFound();
            return score;
        }

        // POST: api/Scores
        [HttpPost]
        public async Task<ActionResult<Score>> CreateScore(Score score)
        {
            // Optional: validate that Match exists
            var matchExists = await _context.Matches.AnyAsync(m => m.MatchID == score.MatchID);
            if (!matchExists) return BadRequest("Match does not exist.");

            _context.Scores.Add(score);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetScore), new { id = score.ScoreID }, score);
        }

        // PUT: api/Scores/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateScore(int id, Score updatedScore)
        {
            var score = await _context.Scores.FindAsync(id);
            if (score == null) return NotFound();

            score.TeamAScore = updatedScore.TeamAScore;
            score.TeamBScore = updatedScore.TeamBScore;
            score.MatchTime = updatedScore.MatchTime;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/Scores/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteScore(int id)
        {
            var score = await _context.Scores.FindAsync(id);
            if (score == null) return NotFound();

            _context.Scores.Remove(score);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
