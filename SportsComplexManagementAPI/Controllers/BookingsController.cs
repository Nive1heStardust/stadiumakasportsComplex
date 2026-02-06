using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportsComplexManagementAPI.Data;
using SportsComplexManagementAPI.Models;

namespace SportsComplexManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BookingsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Bookings
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Booking>>> GetBookings()
        {
            var bookings = await _context.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Facility)
                .ToListAsync();

            return Ok(bookings);
        }

        // GET: api/Bookings/Today
        [HttpGet("Today")]
        public async Task<ActionResult<IEnumerable<Booking>>> GetTodayBookings()
        {
            var today = DateTime.Today;
            var bookings = await _context.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Facility)
                .Where(b => b.BookingDate == today)
                .ToListAsync();

            return Ok(bookings);
        }

        // POST: api/Bookings
        [HttpPost]
        public async Task<IActionResult> CreateBooking(Booking booking)
        {
            if (booking == null)
                return BadRequest("Invalid booking request");

            // Check if customer exists
            var customer = await _context.Customers.FindAsync(booking.CustomerID);
            if (customer == null) return BadRequest("Customer not found");

            // Check if facility exists and is active
            var facility = await _context.Facilities.FindAsync(booking.FacilityID);
            if (facility == null || facility.Status != "Active")
                return BadRequest("Facility not available");

            // Check for time conflicts
            bool conflict = await _context.Bookings.AnyAsync(b =>
                b.FacilityID == booking.FacilityID &&
                b.BookingDate == booking.BookingDate &&
                booking.StartTime < b.EndTime &&
                booking.EndTime > b.StartTime
            );

            if (conflict) return BadRequest("Time slot already booked");

            // Set default status
            booking.Status = "Approved";

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Booking confirmed", bookingId = booking.BookingID });
        }

        // PUT: api/Bookings/UpdateStatus/5
        [HttpPut("UpdateStatus/{id}")]
        public async Task<IActionResult> UpdateStatus(int id, [FromQuery] string status)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null) return NotFound("Booking not found");

            booking.Status = status;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Booking status updated", bookingId = id });
        }

        // DELETE: api/Bookings/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBooking(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null) return NotFound("Booking not found");

            _context.Bookings.Remove(booking);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Booking deleted successfully", bookingId = id });
        }
    }
}
