namespace SportsComplexManagementAPI.Models
{
    public class Match
    {
        public int MatchID { get; set; }

        public int TournamentID { get; set; }
        public Tournament? Tournament { get; set; }

        public int TeamAID { get; set; }
        public int TeamBID { get; set; }

        public DateTime MatchDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string Status { get; set; } = "Pending";

        public Score? Score { get; set; }
    }
}
