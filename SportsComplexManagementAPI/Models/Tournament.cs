namespace SportsComplexManagementAPI.Models
{
    public class Tournament
    {
        public int TournamentID { get; set; }
        public required string TournamentName { get; set; }

        public int SportID { get; set; }
        public Sport? Sport { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; } = "Scheduled";

        public List<Match> Matches { get; set; } = new();
    }
}
