using System.Windows;
using SeaBattle.Models;
using SeaBattle.ViewModels;

namespace SeaBattle.Views
{
    public partial class StatisticsWindow : Window
    {
        public StatisticsWindow(Player player1, Player player2, Player? winner)
        {
            InitializeComponent();
            DataContext = new StatisticsViewModel(player1, player2, winner);
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
