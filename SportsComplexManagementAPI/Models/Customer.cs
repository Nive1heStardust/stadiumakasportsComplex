using SportsComplexManagementAPI.Models;
namespace SportsComplexManagementAPI.Models
{
    public class Customer
    {
        public int CustomerID { get; set; }
        public required string FullName { get; set; }
        public required string Email { get; set; }
        public required string Password { get; set; }
        public required string Phone { get; set; }
        public required string CustomerType { get; set; }  // Student, School, Coach

        // Navigation property
        public List<Booking> Bookings { get; set; } = new();
    }
}

