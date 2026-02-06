namespace SportsComplexManagementAPI.Models
{
    public class Team
    {
        public int TeamID { get; set; }
        public required string TeamName { get; set; }
        public required string CoachName { get; set; }

        public int SportID { get; set; }
        public Sport? Sport { get; set; }

        public List<Player> Players { get; set; } = new();
    }
}
