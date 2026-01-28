using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using SeaBattle.Models;

namespace SeaBattle.Network
{
    public class GameServer : IDisposable
    {
        private TcpListener? _listener;
        private TcpClient? _client;
        private NetworkStream? _stream;
        private bool _isRunning;
        private const int Port = 8888;

        public event EventHandler<NetworkMessage>? MessageReceived;
        public event EventHandler? ClientConnected;
        public event EventHandler? ClientDisconnected;
        public ConnectionStatus Status { get; private set; }

        public async Task StartAsync()
        {
            try
            {
                _listener = new TcpListener(IPAddress.Any, Port);
                _listener.Start();
                _isRunning = true;
                Status = ConnectionStatus.Waiting;

                _ = Task.Run(async () =>
                {
                    while (_isRunning)
                    {
                        try
                        {
                            _client = await _listener.AcceptTcpClientAsync();
                            _stream = _client.GetStream();
                            Status = ConnectionStatus.Connecting;
                            ClientConnected?.Invoke(this, EventArgs.Empty);
                            
                            _ = Task.Run(ReceiveMessagesAsync);
                        }
                        catch (ObjectDisposedException)
                        {
                            break;
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Debug.WriteLine($"Server error: {ex.Message}");
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to start server: {ex.Message}", ex);
            }
        }

        private async Task ReceiveMessagesAsync()
        {
            try
            {
                byte[] buffer = new byte[4096];
                while (_isRunning && _client?.Connected == true)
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
                ClientDisconnected?.Invoke(this, EventArgs.Empty);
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

        public void Stop()
        {
            _isRunning = false;
            _stream?.Close();
            _client?.Close();
            _listener?.Stop();
            Status = ConnectionStatus.Finished;
        }

        public void Dispose()
        {
            Stop();
            _stream?.Dispose();
            _client?.Dispose();
            _listener?.Stop();
        }
    }
}
