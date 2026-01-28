using System;
using System.Net.Sockets;
using System.Threading.Tasks;
using Newtonsoft.Json;
using SeaBattle.Models;

namespace SeaBattle.Network
{
    public class GameClient : IDisposable
    {
        private TcpClient? _client;
        private NetworkStream? _stream;
        private bool _isConnected;
        private const int Port = 8888;

        public event EventHandler<NetworkMessage>? MessageReceived;
        public event EventHandler? Connected;
        public event EventHandler? Disconnected;
        public ConnectionStatus Status { get; private set; }

        public async Task ConnectAsync(string serverIp)
        {
            try
            {
                Status = ConnectionStatus.Connecting;
                _client = new TcpClient();
                await _client.ConnectAsync(serverIp, Port);
                _stream = _client.GetStream();
                _isConnected = true;
                Status = ConnectionStatus.Playing;
                Connected?.Invoke(this, EventArgs.Empty);

                _ = Task.Run(ReceiveMessagesAsync);
            }
            catch (Exception ex)
            {
                Status = ConnectionStatus.Finished;
                throw new Exception($"Failed to connect: {ex.Message}", ex);
            }
        }

        private async Task ReceiveMessagesAsync()
        {
            try
            {
                byte[] buffer = new byte[4096];
                while (_isConnected && _client?.Connected == true)
                {
                    int bytesRead = await _stream!.ReadAsync(buffer, 0, buffer.Length);
                    if (bytesRead == 0) break;

                    string messageJson = System.Text.Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    var message = JsonConvert.DeserializeObject<NetworkMessage>(messageJson);
                    
                    if (message != null)
                    {
                        MessageReceived?.Invoke(this, message);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Receive error: {ex.Message}");
            }
            finally
            {
                Disconnected?.Invoke(this, EventArgs.Empty);
            }
        }

        public async Task SendMessageAsync(NetworkMessage message)
        {
            if (_stream == null || !_client?.Connected == true)
                return;

            try
            {
                string json = JsonConvert.SerializeObject(message);
                byte[] data = System.Text.Encoding.UTF8.GetBytes(json);
                await _stream.WriteAsync(data, 0, data.Length);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Send error: {ex.Message}");
            }
        }

        public void Disconnect()
        {
            _isConnected = false;
            _stream?.Close();
            _client?.Close();
            Status = ConnectionStatus.Finished;
        }

        public void Dispose()
        {
            Disconnect();
            _stream?.Dispose();
            _client?.Dispose();
        }
    }
}
