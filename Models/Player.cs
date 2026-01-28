namespace SeaBattle.Models
{
    public class Player
    {
        public string Name { get; set; }
        public Board Board { get; set; }
        public PlayerStatistics Statistics { get; private set; }
        public bool IsReady { get; set; }
        public bool IsMyTurn { get; set; }

        public Player(string name)
        {
            Name = name;
            Board = new Board();
            Statistics = new PlayerStatistics();
            IsReady = false;
            IsMyTurn = false;
        }

        public void Reset()
        {
            Board = new Board();
            Statistics = new PlayerStatistics();
            IsReady = false;
            IsMyTurn = false;
        }
    }
}
