namespace SportsComplexManagementAPI.Models
{
    public class Score
    {
        public int ScoreID { get; set; }

        public int MatchID { get; set; }
        public Match? Match { get; set; }

        public int TeamAScore { get; set; }
        public int TeamBScore { get; set; }
        public required string MatchTime { get; set; }
    }
}
