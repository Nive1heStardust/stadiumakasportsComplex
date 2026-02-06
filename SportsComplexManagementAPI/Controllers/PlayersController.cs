using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportsComplexManagementAPI.Data;
using SportsComplexManagementAPI.Models;

namespace SportsComplexManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlayersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PlayersController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Players
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Player>>> GetPlayers()
        {
            return await _context.Players
                .Include(p => p.Team)
                .ToListAsync();
        }

        // GET: api/Players/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Player>> GetPlayer(int id)
        {
            var player = await _context.Players
                .Include(p => p.Team)
                .FirstOrDefaultAsync(p => p.PlayerID == id);

            if (player == null) return NotFound();
            return player;
        }

        // POST: api/Players
        [HttpPost]
        public async Task<ActionResult<Player>> CreatePlayer(Player player)
        {
            var teamExists = await _context.Teams.AnyAsync(t => t.TeamID == player.TeamID);
            if (!teamExists) return BadRequest("Team does not exist.");

            _context.Players.Add(player);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPlayer), new { id = player.PlayerID }, player);
        }

        // PUT: api/Players/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePlayer(int id, Player updatedPlayer)
        {
            var player = await _context.Players.FindAsync(id);
            if (player == null) return NotFound();

            player.PlayerName = updatedPlayer.PlayerName;
            player.Age = updatedPlayer.Age;
            player.Position = updatedPlayer.Position;
            player.TeamID = updatedPlayer.TeamID;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/Players/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePlayer(int id)
        {
            var player = await _context.Players.FindAsync(id);
            if (player == null) return NotFound();

            _context.Players.Remove(player);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
