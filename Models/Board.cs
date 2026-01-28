using System;
using System.Collections.Generic;
using System.Linq;

namespace SeaBattle.Models
{
    public class Board
    {
        private const int Size = 10;
        public Cell[,] Cells { get; private set; }
        public List<Ship> Ships { get; private set; }

        public Board()
        {
            Cells = new Cell[Size, Size];
            Ships = new List<Ship>();
            InitializeBoard();
        }

        private void InitializeBoard()
        {
            for (int i = 0; i < Size; i++)
            {
                for (int j = 0; j < Size; j++)
                {
                    Cells[i, j] = new Cell(i, j);
                }
            }
        }

        public bool IsValidPosition(int row, int col, int size, bool isHorizontal)
        {
            if (row < 0 || col < 0 || row >= Size || col >= Size)
                return false;

            if (isHorizontal)
            {
                if (col + size > Size)
                    return false;
            }
            else
            {
                if (row + size > Size)
                    return false;
            }

            for (int i = -1; i <= size; i++)
            {
                for (int j = -1; j <= 1; j++)
                {
                    int checkRow = isHorizontal ? row + j : row + i;
                    int checkCol = isHorizontal ? col + i : col + j;

                    if (checkRow >= 0 && checkRow < Size && checkCol >= 0 && checkCol < Size)
                    {
                        if (Cells[checkRow, checkCol].HasShip)
                            return false;
                    }
                }
            }

            return true;
        }

        public bool PlaceShip(int row, int col, int size, bool isHorizontal)
        {
            if (!IsValidPosition(row, col, size, isHorizontal))
                return false;

            var ship = new Ship(size, isHorizontal);
            for (int i = 0; i < size; i++)
            {
                int cellRow = isHorizontal ? row : row + i;
                int cellCol = isHorizontal ? col + i : col;
                ship.AddCell(Cells[cellRow, cellCol]);
            }

            Ships.Add(ship);
            return true;
        }

        public ShotResult Shoot(int row, int col)
        {
            if (row < 0 || row >= Size || col < 0 || col >= Size)
                return ShotResult.Invalid;

            var cell = Cells[row, col];

            if (cell.State == CellState.Hit || cell.State == CellState.Sunk || cell.State == CellState.Miss)
                return ShotResult.AlreadyShot;

            if (cell.HasShip)
            {
                cell.State = CellState.Hit;
                if (cell.Ship!.IsSunk)
                {
                    cell.Ship.MarkAsSunk();
                    return ShotResult.Sunk;
                }
                return ShotResult.Hit;
            }
            else
            {
                cell.State = CellState.Miss;
                return ShotResult.Miss;
            }
        }

        public bool AllShipsSunk => Ships.All(s => s.IsSunk);

        public int GetTotalShipCells()
        {
            return Ships.Sum(s => s.Size);
        }
    }

    public enum ShotResult
    {
        Hit,
        Miss,
        Sunk,
        AlreadyShot,
        Invalid
    }
}
