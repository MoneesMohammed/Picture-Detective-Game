using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Picture_Detective_Game.UserControls
{
    public partial class ctrlLobby : UserControl
    {
        public event EventHandler OnStartGame_Click;


        private string YourNICENAME;

        private bool IsConnected = false;

        public ctrlLobby()
        {
            InitializeComponent();

            if (clsGameConnection.IsHost)
                 this.YourNICENAME = clsGameConnection.Player1NiceName;
            else
                this.YourNICENAME = clsGameConnection.Player2NiceName;

        }

        public string GetLocalIPAddress()
        {
            foreach (IPAddress ip in Dns.GetHostAddresses(Dns.GetHostName()))
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(ip))
                {
                    return ip.ToString();
                }
            }

            return "IP Not Found";
        }


        private async void ctrlLobby_Load(object sender, EventArgs e)
        {
            byte[] buffer = new byte[1024];

            if (clsGameConnection.IsHost)// Host
            {
                lblYourNICENAME.Text = YourNICENAME + " (Host)";
                txtYourIPAddress.Text = GetLocalIPAddress();

                btnStartGame.Visible = true;
                btnCopy.Visible = true;
                lblMessageForClient.Visible = false;

                clsGameConnection.Listener = new TcpListener(IPAddress.Any, 5000);

                clsGameConnection.Listener.Start();

                lblStatus.Text = "Waiting for player...";

                clsGameConnection.Client = await clsGameConnection.Listener.AcceptTcpClientAsync();


                clsGameConnection.Stream = clsGameConnection.Client.GetStream();


                lblStatus.Text = "Players Connected";
                lblCountPlayers.Text = "(2 / 2)";

                IsConnected = true;

                //---
                int bytesRead = clsGameConnection.Stream.Read(buffer, 0, buffer.Length);

                string Player2NICENAME = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    
                lblPlayer2.Text = Player2NICENAME;
                clsGameConnection.MessageHistory.Add($"Player1 -> {YourNICENAME}");
                clsGameConnection.MessageHistory.Add($"Player2 -> {Player2NICENAME}");

                clsGameConnection.Player2NiceName = Player2NICENAME;
                //---
                
                //---
                byte[] data = Encoding.UTF8.GetBytes(YourNICENAME);

                clsGameConnection.Stream.Write(data, 0, data.Length);
                //---
            }
            else// Client
            {
                lblPlayer2.Text = YourNICENAME;
                txtYourIPAddress.Text = clsGameConnection.HostIP;

                btnStartGame.Visible = false;
                btnCopy.Visible = false;
                lblMessageForClient.Visible = true;

                clsGameConnection.Client = new TcpClient();

                await clsGameConnection.Client.ConnectAsync(clsGameConnection.HostIP,5000);
                    
                clsGameConnection.Stream = clsGameConnection.Client.GetStream();
                    
                lblStatus.Text = "Players Connected";
                lblCountPlayers.Text = "(2 / 2)";
                IsConnected = true;

                //---
                byte[] data = Encoding.UTF8.GetBytes(YourNICENAME);

                await clsGameConnection.Stream.WriteAsync(data, 0, data.Length);
                //---

                //---
                int bytesRead = clsGameConnection.Stream.Read(buffer, 0, buffer.Length);

                string Player1NICENAME = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                lblYourNICENAME.Text = Player1NICENAME + " (Host)";

                clsGameConnection.MessageHistory.Add($"Player1 -> {Player1NICENAME}");
                clsGameConnection.MessageHistory.Add($"Player2 -> {YourNICENAME}");

                clsGameConnection.Player1NiceName = Player1NICENAME;
                //---


                _ = clsGameConnection.StartListeningAsync();

                clsGameConnection.OnMessageReceived += GameConnection_OnMessageReceived;


            }


        }

        private void GameConnection_OnMessageReceived(string message)
        {
            if (message == "START")
            {
                OnStartGame_Click?.Invoke(this, EventArgs.Empty);
            }
        }

        private void btnStartGame_Click(object sender, EventArgs e)
        {
            if (!IsConnected)
            {
                MessageBox.Show("Please wait for the other player to Connecte.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            clsGameConnection.SendMessage("START");//To Client


            OnStartGame_Click?.Invoke(sender, e);
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtYourIPAddress.Text))
            {
                Clipboard.SetText(txtYourIPAddress.Text);
            }
        }
    }
}
