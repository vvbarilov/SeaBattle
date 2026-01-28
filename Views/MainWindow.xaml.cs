using System.Windows;
using SeaBattle.ViewModels;

namespace SeaBattle.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }
}
