namespace SportsComplexManagementAPI.Models
{
    public class Facility
    {
        public int FacilityID { get; set; }
        public required string FacilityName { get; set; }
        public required string FacilityType { get; set; }
        public int MaxHoursPerUser { get; set; }
        public string Status { get; set; } = "Active";

        // Navigation property
        public List<Booking> Bookings { get; set; } = new();

    }
}

