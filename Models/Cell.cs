namespace SeaBattle.Models
{
    public class Cell
    {
        public int Row { get; set; }
        public int Column { get; set; }
        public CellState State { get; set; }
        public Ship? Ship { get; set; }

        public Cell(int row, int column)
        {
            Row = row;
            Column = column;
            State = CellState.Empty;
            Ship = null;
        }

        public bool IsHit => State == CellState.Hit || State == CellState.Sunk;
        public bool IsEmpty => State == CellState.Empty;
        public bool HasShip => Ship != null;
    }

    public enum CellState
    {
        Empty,
        Miss,
        Hit,
        Sunk
    }
}
