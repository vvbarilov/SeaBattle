using System;
using System.Collections.Generic;
using System.Linq;
using SeaBattle.Models;

namespace SeaBattle.Services
{
    public class ShipPlacementService
    {
        private readonly Random _random = new Random();
        private readonly List<(int size, int count)> _shipConfig = new List<(int, int)>
        {
            (4, 1),
            (3, 2),
            (2, 3),
            (1, 4)
        };

        public bool PlaceShipsAutomatically(Board board)
        {
            foreach (var (size, count) in _shipConfig)
            {
                for (int i = 0; i < count; i++)
                {
                    if (!TryPlaceShipRandomly(board, size))
                        return false;
                }
            }
            return true;
        }

        private bool TryPlaceShipRandomly(Board board, int size)
        {
            int attempts = 0;
            const int maxAttempts = 1000;

            while (attempts < maxAttempts)
            {
                int row = _random.Next(0, 10);
                int col = _random.Next(0, 10);
                bool isHorizontal = _random.Next(0, 2) == 0;

                if (board.PlaceShip(row, col, size, isHorizontal))
                    return true;

                attempts++;
            }

            return false;
        }

        public bool ValidateShipPlacement(Board board)
        {
            var requiredShips = new Dictionary<int, int>
            {
                { 4, 1 },
                { 3, 2 },
                { 2, 3 },
                { 1, 4 }
            };

            var actualShips = board.Ships.GroupBy(s => s.Size)
                .ToDictionary(g => g.Key, g => g.Count());

            foreach (var (size, count) in requiredShips)
            {
                if (!actualShips.ContainsKey(size) || actualShips[size] != count)
                    return false;
            }

            return board.Ships.Count == 10;
        }
    }
}
