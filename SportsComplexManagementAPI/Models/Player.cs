namespace SportsComplexManagementAPI.Models
{
    public class Player
    {
        public int PlayerID { get; set; }
        public required string PlayerName { get; set; }
        public int Age { get; set; }
        public required string Position { get; set; }

        public int TeamID { get; set; }
        public Team? Team { get; set; }
    }
}
