using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportsComplexManagementAPI.Data;
using SportsComplexManagementAPI.Models;

namespace SportsComplexManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeamsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TeamsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Teams
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Team>>> GetTeams()
        {
            var teams = await _context.Teams
                .Include(t => t.Sport)
                .Include(t => t.Players)
                .ToListAsync();

            return Ok(teams);
        }

        // GET: api/Teams/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Team>> GetTeam(int id)
        {
            var team = await _context.Teams
                .Include(t => t.Sport)
                .Include(t => t.Players)
                .FirstOrDefaultAsync(t => t.TeamID == id);

            if (team == null) return NotFound("Team not found");

            return Ok(team);
        }

        // POST: api/Teams
        [HttpPost]
        public async Task<IActionResult> CreateTeam(Team team)
        {
            // Check if sport exists
            var sport = await _context.Sports.FindAsync(team.SportID);
            if (sport == null) return BadRequest("Sport not found");

            _context.Teams.Add(team);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Team created", teamId = team.TeamID });
        }

        // PUT: api/Teams/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTeam(int id, Team updatedTeam)
        {
            var team = await _context.Teams.FindAsync(id);
            if (team == null) return NotFound("Team not found");

            team.TeamName = updatedTeam.TeamName;
            team.CoachName = updatedTeam.CoachName;
            team.SportID = updatedTeam.SportID;

            await _context.SaveChangesAsync();
            return Ok(new { message = "Team updated", teamId = id });
        }

        // DELETE: api/Teams/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTeam(int id)
        {
            var team = await _context.Teams
                .Include(t => t.Players)
                .FirstOrDefaultAsync(t => t.TeamID == id);

            if (team == null) return NotFound("Team not found");

            // Delete related players
            _context.Players.RemoveRange(team.Players);

            _context.Teams.Remove(team);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Team and its players deleted", teamId = id });
        }

        // POST: api/Teams/AddPlayer
        [HttpPost("AddPlayer")]
        public async Task<IActionResult> AddPlayer(Player player)
        {
            // Check if team exists
            var team = await _context.Teams.FindAsync(player.TeamID);
            if (team == null) return BadRequest("Team not found");

            _context.Players.Add(player);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Player added", playerId = player.PlayerID });
        }

        // PUT: api/Teams/UpdatePlayer/5
        [HttpPut("UpdatePlayer/{id}")]
        public async Task<IActionResult> UpdatePlayer(int id, Player updatedPlayer)
        {
            var player = await _context.Players.FindAsync(id);
            if (player == null) return NotFound("Player not found");

            player.PlayerName = updatedPlayer.PlayerName;
            player.Age = updatedPlayer.Age;
            player.Position = updatedPlayer.Position;
            player.TeamID = updatedPlayer.TeamID;

            await _context.SaveChangesAsync();
            return Ok(new { message = "Player updated", playerId = id });
        }

        // DELETE: api/Teams/DeletePlayer/5
        [HttpDelete("DeletePlayer/{id}")]
        public async Task<IActionResult> DeletePlayer(int id)
        {
            var player = await _context.Players.FindAsync(id);
            if (player == null) return NotFound("Player not found");

            _context.Players.Remove(player);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Player deleted", playerId = id });
        }
    }
}
