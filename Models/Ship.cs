using System.Collections.Generic;
using System.Linq;

namespace SeaBattle.Models
{
    public class Ship
    {
        public int Size { get; private set; }
        public List<Cell> Cells { get; private set; }
        public bool IsHorizontal { get; private set; }
        public bool IsSunk => Cells.All(c => c.State == CellState.Hit || c.State == CellState.Sunk);

        public Ship(int size, bool isHorizontal)
        {
            Size = size;
            IsHorizontal = isHorizontal;
            Cells = new List<Cell>();
        }

        public void AddCell(Cell cell)
        {
            if (!Cells.Contains(cell))
            {
                Cells.Add(cell);
                cell.Ship = this;
            }
        }

        public void MarkAsSunk()
        {
            foreach (var cell in Cells)
            {
                cell.State = CellState.Sunk;
            }
        }
    }
}
