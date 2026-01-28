using System.ComponentModel;
using System.Runtime.CompilerServices;
using SeaBattle.Models;

namespace SeaBattle.ViewModels
{
    public class StatisticsViewModel : INotifyPropertyChanged
    {
        private readonly Player _player1;
        private readonly Player _player2;
        private readonly Player? _winner;

        public StatisticsViewModel(Player player1, Player player2, Player? winner)
        {
            _player1 = player1;
            _player2 = player2;
            _winner = winner;
        }

        public string WinnerText => _winner != null 
            ? $"Победитель: {_winner.Name}!" 
            : "Игра завершена";

        public string Player1Name => _player1.Name;
        public string Player2Name => _player2.Name;

        public string Player1Stats => FormatStatistics(_player1);
        public string Player2Stats => FormatStatistics(_player2);

        private string FormatStatistics(Player player)
        {
            var stats = player.Statistics;
            return $"Всего выстрелов: {stats.TotalShots}\n" +
                   $"Попаданий: {stats.Hits}\n" +
                   $"Промахов: {stats.Misses}\n" +
                   $"Точность: {stats.Accuracy:F2}%\n" +
                   $"Потоплено кораблей: {stats.SunkShips}";
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
