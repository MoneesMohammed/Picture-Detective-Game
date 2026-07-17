using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Picture_Detective_Game
{
    public static class clsGameConnection
    {
        public static TcpListener Listener;
        public static TcpClient Client;
        public static NetworkStream Stream;

        public static bool IsHost;
        public static string HostIP;

        public static string Player1NiceName;
        public static string Player2NiceName;

        public static List<string> MessageHistory = new List<string>();

        public static event Action<string> OnMessageReceived;

        public static async Task StartListeningAsync()
        {
            while (true)
            {
                byte[] buffer  = new byte[1024];

                int bytesRead  = await Stream.ReadAsync(buffer, 0, buffer.Length);
                    
                string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    
                OnMessageReceived?.Invoke(message);
            }
        }


        public static void SendMessage(string message)
        {
            byte[] data = Encoding.UTF8.GetBytes(message);

            Stream.Write(data, 0, data.Length);

            //MessageHistory.Add($"{message}");
        }

    }
}
