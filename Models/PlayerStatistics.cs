namespace SeaBattle.Models
{
    public class PlayerStatistics
    {
        public int TotalShots { get; set; }
        public int Hits { get; set; }
        public int Misses { get; set; }
        public int SunkShips { get; set; }

        public double Accuracy => TotalShots > 0 ? (double)Hits / TotalShots * 100 : 0;

        public void RecordShot(ShotResult result)
        {
            TotalShots++;
            switch (result)
            {
                case ShotResult.Hit:
                    Hits++;
                    break;
                case ShotResult.Miss:
                    Misses++;
                    break;
                case ShotResult.Sunk:
                    Hits++;
                    SunkShips++;
                    break;
            }
        }
    }
}
