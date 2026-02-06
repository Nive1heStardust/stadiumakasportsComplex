using System;
namespace SportsComplexManagementAPI.Models
{
    public class Booking
    {
        public int BookingID { get; set; }
        public int CustomerID { get; set; }
        public int FacilityID { get; set; }
        public DateTime BookingDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string Status { get; set; } = "Pending";

        // Navigation properties
        public required Customer Customer { get; set; }
        public required Facility Facility { get; set; }
    }
}
