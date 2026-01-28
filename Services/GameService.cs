using SeaBattle.Models;

namespace SeaBattle.Services
{
    public class GameService
    {
        public Player Player1 { get; private set; }
        public Player Player2 { get; private set; }
        public GameState State { get; set; }
        public Player? CurrentPlayer { get; private set; }
        public Player? Winner { get; set; }

        public GameService(string player1Name, string player2Name)
        {
            Player1 = new Player(player1Name);
            Player2 = new Player(player2Name);
            State = GameState.PlacingShips;
            CurrentPlayer = Player1;
            Player1.IsMyTurn = true;
        }

        public ShotResult MakeShot(Player shooter, int row, int col)
        {
            if (State != GameState.Playing)
                return ShotResult.Invalid;

            if (shooter != CurrentPlayer)
                return ShotResult.Invalid;

            Player target = shooter == Player1 ? Player2 : Player1;
            var result = target.Board.Shoot(row, col);
            
            shooter.Statistics.RecordShot(result);

            if (result == ShotResult.Hit || result == ShotResult.Sunk)
            {
                if (target.Board.AllShipsSunk)
                {
                    State = GameState.Finished;
                    Winner = shooter;
                }
            }
            else
            {
                CurrentPlayer = shooter == Player1 ? Player2 : Player1;
                Player1.IsMyTurn = CurrentPlayer == Player1;
                Player2.IsMyTurn = CurrentPlayer == Player2;
            }

            return result;
        }

        public void SetPlayerReady(Player player)
        {
            player.IsReady = true;
            
            if (Player1.IsReady && Player2.IsReady)
            {
                State = GameState.Playing;
                Player1.IsMyTurn = true;
                Player2.IsMyTurn = false;
            }
        }
    }
}
