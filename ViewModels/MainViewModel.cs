using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Windows;
using SeaBattle.Models;
using SeaBattle.Network;
using SeaBattle.Services;

namespace SeaBattle.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private GameService? _gameService;
        private GameServer? _server;
        private GameClient? _client;
        private bool _isServer;
        private string _playerName = "Игрок 1";
        private string _opponentName = "Игрок 2";
        private ConnectionStatus _connectionStatus = ConnectionStatus.Waiting;
        private string _statusMessage = "Ожидание подключения...";

        public MainViewModel()
        {
            StartServerCommand = new RelayCommand(async _ => await StartServerAsync(), _ => ConnectionStatus == ConnectionStatus.Waiting);
            ConnectCommand = new RelayCommand(async _ => await ConnectToServerAsync(), _ => ConnectionStatus == ConnectionStatus.Waiting);
            StartGameCommand = new RelayCommand(_ => StartGame(), _ => ConnectionStatus == ConnectionStatus.Playing && _gameService != null);
        }

        public string PlayerName
        {
            get => _playerName;
            set { _playerName = value; OnPropertyChanged(); }
        }

        public string OpponentName
        {
            get => _opponentName;
            set { _opponentName = value; OnPropertyChanged(); }
        }

        public ConnectionStatus ConnectionStatus
        {
            get => _connectionStatus;
            set { _connectionStatus = value; OnPropertyChanged(); UpdateStatusMessage(); }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set { _statusMessage = value; OnPropertyChanged(); }
        }

        public GameViewModel? GameViewModel { get; private set; }

        public ICommand StartServerCommand { get; }
        public ICommand ConnectCommand { get; }
        public ICommand StartGameCommand { get; }

        private async System.Threading.Tasks.Task StartServerAsync()
        {
            try
            {
                _isServer = true;
                _server = new GameServer();
                _server.ClientConnected += (s, e) =>
                {
                    ConnectionStatus = ConnectionStatus.Playing;
                    StatusMessage = "Клиент подключен! Начните игру.";
                    StartGame();
                };
                await _server.StartAsync();
                StatusMessage = "Сервер запущен. Ожидание подключения...";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка запуска сервера: {ex.Message}";
            }
        }

        private string _serverIp = "127.0.0.1";
        public string ServerIp
        {
            get => _serverIp;
            set { _serverIp = value; OnPropertyChanged(); }
        }

        private async System.Threading.Tasks.Task ConnectToServerAsync()
        {
            try
            {
                _isServer = false;
                _client = new GameClient();
                _client.Connected += (s, e) =>
                {
                    ConnectionStatus = ConnectionStatus.Playing;
                    StatusMessage = "Подключено к серверу! Начните игру.";
                    StartGame();
                };
                await _client.ConnectAsync(_serverIp);
                StatusMessage = "Подключение к серверу...";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка подключения: {ex.Message}";
            }
        }

        private void StartGame()
        {
            if (_gameService == null)
            {
                _gameService = new GameService(PlayerName, OpponentName);
            }
            if (GameViewModel == null)
            {
                GameViewModel = new GameViewModel(_gameService, _isServer ? (object)_server! : (object)_client!, _isServer);
                OnPropertyChanged(nameof(GameViewModel));
            }
        }

        private void UpdateStatusMessage()
        {
            StatusMessage = _connectionStatus switch
            {
                ConnectionStatus.Waiting => "Ожидание подключения...",
                ConnectionStatus.Connecting => "Подключение...",
                ConnectionStatus.Playing => "Игра идет",
                ConnectionStatus.Finished => "Игра завершена",
                _ => "Неизвестный статус"
            };
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class RelayCommand : ICommand
    {
        private readonly Func<object?, bool>? _canExecute;
        private readonly Action<object?> _execute;

        public RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public bool CanExecute(object? parameter) => _canExecute?.Invoke(parameter) ?? true;
        public void Execute(object? parameter) => _execute(parameter);
    }

    public class RelayCommand<T> : ICommand
    {
        private readonly Func<T?, bool>? _canExecute;
        private readonly Action<T?> _execute;

        public RelayCommand(Action<T?> execute, Func<T?, bool>? canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public bool CanExecute(object? parameter) => _canExecute?.Invoke((T?)parameter) ?? true;
        public void Execute(object? parameter) => _execute((T?)parameter);
    }
}
