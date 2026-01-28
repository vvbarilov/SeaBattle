using System;
using SeaBattle.Models;

namespace SeaBattle.Network
{
    public enum MessageType
    {
        Connect,
        Disconnect,
        ShipPlacement,
        Shot,
        ShotResult,
        PlayerReady,
        GameState,
        Error
    }

    [Serializable]
    public class NetworkMessage
    {
        public MessageType Type { get; set; }
        public string Data { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }

        public NetworkMessage()
        {
            Timestamp = DateTime.Now;
        }

        public NetworkMessage(MessageType type, string data) : this()
        {
            Type = type;
            Data = data;
        }
    }

    [Serializable]
    public class ShotData
    {
        public int Row { get; set; }
        public int Column { get; set; }
    }

    [Serializable]
    public class ShotResultData
    {
        public int Row { get; set; }
        public int Column { get; set; }
        public ShotResult Result { get; set; }
        public bool IsGameOver { get; set; }
    }
}
