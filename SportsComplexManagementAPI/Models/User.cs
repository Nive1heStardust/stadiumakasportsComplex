namespace SportsComplexManagementAPI.Models
{
    public class User
    {
        public int UserID { get; set; }
        public required string Username { get; set; }
        public required string PasswordHash { get; set; }
        public required string Role { get; set; }   // Admin / Staff
        public string Status { get; set; } = "Active";
    }
}
