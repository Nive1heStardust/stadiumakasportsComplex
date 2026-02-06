using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportsComplexManagementAPI.Data;
using SportsComplexManagementAPI.Models;

namespace SportsComplexManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Dashboard/Overview
        [HttpGet("Overview")]
        public async Task<IActionResult> GetOverview()
        {
            var today = DateTime.Today;

            // Top cards
            var todayBookings = await _context.Bookings
                .Where(b => b.BookingDate == today)
                .CountAsync();

            var ongoingMatches = await _context.Matches
                .Where(m => m.MatchDate == today && m.Status == "Ongoing")
                .CountAsync();

            var monthlyUsageHours = await _context.Bookings
                .Where(b => b.BookingDate.Month == today.Month)
                .SumAsync(b => EF.Functions.DateDiffHour(b.StartTime, b.EndTime));

            var upcomingTournaments = await _context.Tournaments
                .Where(t => t.StartDate >= today)
                .CountAsync();

            // Booking snapshot (today)
            var bookingSnapshot = await _context.Bookings
                .Include(b => b.Facility)
                .Include(b => b.Customer)
                .Where(b => b.BookingDate == today)
                .Select(b => new
                {
                    b.BookingID,
                    FacilityName = b.Facility != null ? b.Facility.FacilityName : "Unknown",
                    CustomerName = b.Customer != null ? b.Customer.FullName : "Unknown",
                    b.StartTime,
                    b.EndTime,
                    b.Status
                })
                .ToListAsync();

            // Live scoreboard preview
            var liveScores = await _context.Matches
                .Include(m => m.Score)
                .Include(m => m.Tournament)
                .Where(m => m.Status == "Ongoing")
                .Select(m => new
                {
                    m.MatchID,
                    TournamentName = m.Tournament != null ? m.Tournament.TournamentName : "Unknown",
                    TeamAID = m.TeamAID,
                    TeamBID = m.TeamBID,
                    TeamAScore = m.Score != null ? m.Score.TeamAScore : 0,
                    TeamBScore = m.Score != null ? m.Score.TeamBScore : 0,
                    m.StartTime,
                    m.EndTime
                })
                .ToListAsync();

            return Ok(new
            {
                TopCards = new
                {
                    TodayBookings = todayBookings,
                    OngoingMatches = ongoingMatches,
                    MonthlyUsageHours = monthlyUsageHours,
                    UpcomingTournaments = upcomingTournaments
                },
                BookingSnapshot = bookingSnapshot,
                LiveScores = liveScores
            });
        }
    }
}
