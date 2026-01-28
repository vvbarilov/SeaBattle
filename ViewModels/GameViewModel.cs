using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Windows.Threading;
using System.Windows.Media;
using Newtonsoft.Json;
using SeaBattle.Models;
using SeaBattle.Network;
using SeaBattle.Services;

namespace SeaBattle.ViewModels
{
    public class GameViewModel : INotifyPropertyChanged
    {
        private readonly GameService _gameService;
        private readonly object _networkObject;
        private readonly bool _isServer;
        private Player _currentPlayer;
        private bool _isPlacingShips = true;
        private bool _isManualPlacement = true;
        private string _gameStatusMessage = "Расставьте корабли";
        private DispatcherTimer? _timer;
        private int _currentShipSize = 4;
        private int _shipsPlaced = 0;
        private readonly int[] _shipSizes = { 4, 3, 3, 2, 2, 2, 1, 1, 1, 1 };
        private bool _isHorizontal = true;

        public GameViewModel(GameService gameService, object networkObject, bool isServer)
        {
            _gameService = gameService;
            _networkObject = networkObject;
            _isServer = isServer;
            _currentPlayer = isServer ? gameService.Player1 : gameService.Player2;

            InitializeNetworkHandlers();
            InitializeBoards();

            PlaceShipsAutomaticallyCommand = new RelayCommand(_ => PlaceShipsAutomatically());
            StartGameCommand = new RelayCommand(_ => StartGame(), _ => _isPlacingShips);
            CellClickCommand = new RelayCommand<CellViewModel>(OnCellClick);
            ToggleOrientationCommand = new RelayCommand(_ => ToggleOrientation());
        }

        public ObservableCollection<CellViewModel> MyBoardCells { get; } = new ObservableCollection<CellViewModel>();
        public ObservableCollection<CellViewModel> OpponentBoardCells { get; } = new ObservableCollection<CellViewModel>();

        public string GameStatusMessage
        {
            get => _gameStatusMessage;
            set { _gameStatusMessage = value; OnPropertyChanged(); }
        }

        public bool IsMyTurn => _currentPlayer.IsMyTurn && !_isPlacingShips;
        public bool IsPlacingShips => _isPlacingShips;

        public ICommand PlaceShipsAutomaticallyCommand { get; }
        public ICommand StartGameCommand { get; }
        public ICommand CellClickCommand { get; }
        public ICommand ToggleOrientationCommand { get; }

        public string ShipPlacementInfo => _isPlacingShips 
            ? $"Разместите корабль размером {_currentShipSize} ({_shipsPlaced}/10)" 
            : "";

        private void InitializeNetworkHandlers()
        {
            if (_networkObject is GameServer server)
            {
                server.MessageReceived += OnMessageReceived;
            }
            else if (_networkObject is GameClient client)
            {
                client.MessageReceived += OnMessageReceived;
            }
        }

        private void InitializeBoards()
        {
            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    MyBoardCells.Add(new CellViewModel(i, j, true));
                    OpponentBoardCells.Add(new CellViewModel(i, j, false));
                }
            }
            UpdateBoards();
        }

        private void UpdateBoards()
        {
            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    var cell = _currentPlayer.Board.Cells[i, j];
                    var vm = MyBoardCells.First(c => c.Row == i && c.Column == j);
                    vm.UpdateFromCell(cell);
                }
            }

            var opponent = _currentPlayer == _gameService.Player1 ? _gameService.Player2 : _gameService.Player1;
            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    var cell = opponent.Board.Cells[i, j];
                    var vm = OpponentBoardCells.First(c => c.Row == i && c.Column == j);
                    vm.UpdateFromOpponentCell(cell);
                }
            }
        }

        private void PlaceShipsAutomatically()
        {
            var service = new ShipPlacementService();
            _currentPlayer.Board = new Board();
            if (service.PlaceShipsAutomatically(_currentPlayer.Board))
            {
                _shipsPlaced = 10;
                UpdateBoards();
                GameStatusMessage = "Корабли расставлены автоматически!";
                OnPropertyChanged(nameof(ShipPlacementInfo));
            }
            else
            {
                GameStatusMessage = "Ошибка автоматической расстановки. Попробуйте еще раз.";
            }
        }

        private void StartGame()
        {
            var service = new ShipPlacementService();
            if (!service.ValidateShipPlacement(_currentPlayer.Board))
            {
                GameStatusMessage = "Неправильная расстановка кораблей!";
                return;
            }

            _isPlacingShips = false;
            _gameService.SetPlayerReady(_currentPlayer);
            SendReadyMessage();
            GameStatusMessage = IsMyTurn ? "Ваш ход" : "Ход противника";
            OnPropertyChanged(nameof(IsPlacingShips));
            OnPropertyChanged(nameof(IsMyTurn));
        }

        private void OnCellClick(CellViewModel? cell)
        {
            if (cell == null) return;

            if (_isPlacingShips)
            {
                if (cell.IsMyBoard)
                {
                    PlaceShip(cell.Row, cell.Column);
                }
                return;
            }

            if (!IsMyTurn) return;
            if (cell.IsHit || cell.IsMiss) return;

            if (!cell.IsMyBoard)
            {
                MakeShot(cell.Row, cell.Column);
            }
        }

        private void PlaceShip(int row, int col)
        {
            if (_shipsPlaced >= _shipSizes.Length)
            {
                GameStatusMessage = "Все корабли расставлены!";
                return;
            }

            if (_currentPlayer.Board.PlaceShip(row, col, _currentShipSize, _isHorizontal))
            {
                _shipsPlaced++;
                if (_shipsPlaced < _shipSizes.Length)
                {
                    _currentShipSize = _shipSizes[_shipsPlaced];
                }
                UpdateBoards();
                GameStatusMessage = $"Корабль размещен! Осталось разместить {10 - _shipsPlaced} кораблей.";
                OnPropertyChanged(nameof(ShipPlacementInfo));
            }
            else
            {
                GameStatusMessage = "Невозможно разместить корабль здесь!";
            }
        }

        private void ToggleOrientation()
        {
            _isHorizontal = !_isHorizontal;
            GameStatusMessage = $"Ориентация: {(_isHorizontal ? "Горизонтальная" : "Вертикальная")}";
        }

        private void MakeShot(int row, int col)
        {
            var shotData = new ShotData { Row = row, Column = col };
            var message = new NetworkMessage(MessageType.Shot, JsonConvert.SerializeObject(shotData));
            SendMessage(message);
            
            GameStatusMessage = "Ожидание ответа противника...";
        }

        private void ProcessShotResult(int row, int col, ShotResult result)
        {
            UpdateBoards();
            OnPropertyChanged(nameof(IsMyTurn));

            switch (result)
            {
                case ShotResult.Hit:
                    GameStatusMessage = "Попадание! Ваш ход продолжается.";
                    break;
                case ShotResult.Miss:
                    GameStatusMessage = "Промах! Ход противника.";
                    break;
                case ShotResult.Sunk:
                    GameStatusMessage = "Корабль потоплен! Ваш ход продолжается.";
                    break;
            }

            if (_gameService.State == GameState.Finished)
            {
                GameStatusMessage = _gameService.Winner == _currentPlayer ? "Вы победили!" : "Вы проиграли!";
                ShowStatistics();
            }
        }

        private void OnMessageReceived(object? sender, NetworkMessage message)
        {
            switch (message.Type)
            {
                case MessageType.Shot:
                    HandleIncomingShot(message.Data);
                    break;
                case MessageType.ShotResult:
                    HandleShotResult(message.Data);
                    break;
                case MessageType.PlayerReady:
                    var opponentReady = _currentPlayer == _gameService.Player1 ? _gameService.Player2 : _gameService.Player1;
                    if (opponentReady.IsReady && _currentPlayer.IsReady)
                    {
                        _gameService.State = GameState.Playing;
                        if (_isServer)
                        {
                            _currentPlayer.IsMyTurn = true;
                            opponentReady.IsMyTurn = false;
                        }
                        else
                        {
                            _currentPlayer.IsMyTurn = false;
                            opponentReady.IsMyTurn = true;
                        }
                        GameStatusMessage = IsMyTurn ? "Ваш ход" : "Ход противника";
                        OnPropertyChanged(nameof(IsMyTurn));
                    }
                    break;
            }
        }

        private void HandleIncomingShot(string data)
        {
            var shotData = JsonConvert.DeserializeObject<ShotData>(data);
            if (shotData == null) return;

            var result = _currentPlayer.Board.Shoot(shotData.Row, shotData.Column);
            _currentPlayer.Statistics.RecordShot(result);

            var resultData = new ShotResultData
            {
                Row = shotData.Row,
                Column = shotData.Column,
                Result = result,
                IsGameOver = _currentPlayer.Board.AllShipsSunk
            };

            var response = new NetworkMessage(MessageType.ShotResult, JsonConvert.SerializeObject(resultData));
            SendMessage(response);

            UpdateBoards();
            if (result == ShotResult.Miss)
            {
                _currentPlayer.IsMyTurn = true;
                var opponent = _currentPlayer == _gameService.Player1 ? _gameService.Player2 : _gameService.Player1;
                opponent.IsMyTurn = false;
                GameStatusMessage = "Ваш ход";
            }
            else
            {
                GameStatusMessage = "Противник попал! Его ход продолжается.";
            }

            OnPropertyChanged(nameof(IsMyTurn));
        }

        private void HandleShotResult(string data)
        {
            var resultData = JsonConvert.DeserializeObject<ShotResultData>(data);
            if (resultData == null) return;

            var opponent = _currentPlayer == _gameService.Player1 ? _gameService.Player2 : _gameService.Player1;
            var cell = opponent.Board.Cells[resultData.Row, resultData.Column];
            
            if (resultData.Result == ShotResult.Hit || resultData.Result == ShotResult.Sunk)
            {
                cell.State = CellState.Hit;
                if (resultData.Result == ShotResult.Sunk && cell.Ship != null)
                {
                    cell.Ship.MarkAsSunk();
                    _currentPlayer.Statistics.SunkShips++;
                }
            }
            else if (resultData.Result == ShotResult.Miss)
            {
                cell.State = CellState.Miss;
            }
            
            _currentPlayer.Statistics.RecordShot(resultData.Result);
            
            ProcessShotResult(resultData.Row, resultData.Column, resultData.Result);
            
            if (resultData.IsGameOver)
            {
                _gameService.State = GameState.Finished;
                _gameService.Winner = _currentPlayer;
                ShowStatistics();
            }
        }

        private void SendMessage(NetworkMessage message)
        {
            if (_networkObject is GameServer server)
            {
                _ = server.SendMessageAsync(message);
            }
            else if (_networkObject is GameClient client)
            {
                _ = client.SendMessageAsync(message);
            }
        }

        private void SendReadyMessage()
        {
            var message = new NetworkMessage(MessageType.PlayerReady, "");
            SendMessage(message);
        }

        private void ShowStatistics()
        {
            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                var statsWindow = new Views.StatisticsWindow(
                    _gameService.Player1,
                    _gameService.Player2,
                    _gameService.Winner);
                statsWindow.ShowDialog();
            });
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class CellViewModel : INotifyPropertyChanged
    {
        public int Row { get; }
        public int Column { get; }
        public bool IsMyBoard { get; }

        private bool _hasShip;
        private bool _isHit;
        private bool _isMiss;

        public CellViewModel(int row, int column, bool isMyBoard)
        {
            Row = row;
            Column = column;
            IsMyBoard = isMyBoard;
        }

        public bool HasShip
        {
            get => _hasShip;
            set { _hasShip = value; OnPropertyChanged(); OnPropertyChanged(nameof(CellBackground)); }
        }

        public bool IsHit
        {
            get => _isHit;
            set { _isHit = value; OnPropertyChanged(); OnPropertyChanged(nameof(CellBackground)); }
        }

        public bool IsMiss
        {
            get => _isMiss;
            set { _isMiss = value; OnPropertyChanged(); OnPropertyChanged(nameof(CellBackground)); }
        }

        public Brush CellBackground
        {
            get
            {
                if (IsHit)
                    return new SolidColorBrush(Colors.Red);
                if (IsMiss)
                    return new SolidColorBrush(Colors.LightBlue);
                if (HasShip && IsMyBoard)
                    return new SolidColorBrush(Colors.Gray);
                return new SolidColorBrush(Colors.White);
            }
        }

        public void UpdateFromCell(Cell cell)
        {
            HasShip = cell.HasShip && IsMyBoard;
            IsHit = cell.State == CellState.Hit || cell.State == CellState.Sunk;
            IsMiss = cell.State == CellState.Miss;
        }

        public void UpdateFromOpponentCell(Cell cell)
        {
            HasShip = false;
            IsHit = cell.State == CellState.Hit || cell.State == CellState.Sunk;
            IsMiss = cell.State == CellState.Miss;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
