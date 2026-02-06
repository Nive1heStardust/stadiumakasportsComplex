namespace SportsComplexManagementAPI.Models
{
    public class Sport
    {
        public int SportID { get; set; }
        public required string SportName { get; set; }
        public required string Description { get; set; }

        public List<Team> Teams { get; set; } = new();
        public List<Tournament> Tournaments { get; set; } = new();
    }
}
