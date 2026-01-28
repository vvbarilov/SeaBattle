namespace SeaBattle.Models
{
    public enum GameState
    {
        Waiting,
        Connecting,
        PlacingShips,
        Playing,
        Finished
    }

    public enum ConnectionStatus
    {
        Waiting,
        Connecting,
        Playing,
        Finished
    }
}
