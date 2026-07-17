using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Windows.Forms;

namespace Picture_Detective_Game.UserControls
{
    public partial class ctrlHostGame : UserControl
    {
        public event EventHandler OnBack_Click;
        public event EventHandler OnOpenLoppy;

       
        private string YourNICENAME;

        public ctrlHostGame()
        {
            InitializeComponent();

            this.YourNICENAME = clsGameConnection.Player1NiceName;
            
        }

       

        private void btnBack_Click(object sender, EventArgs e)
        {
            OnBack_Click?.Invoke(sender, e);
        }

        private void ctrlHostGame_Load(object sender, EventArgs e)
        {
            clsGameConnection.IsHost = true;

            txtYourNICENAME.Text = YourNICENAME ;
            txtYourIPAddress.Text = GetLocalIPAddress();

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


        private  void btnCreateHost_Click(object sender, EventArgs e)
        {
            if (txtYourNICENAME.Text == string.Empty )
            {
                MessageBox.Show("You must enter a NickName", "Error", MessageBoxButtons.OK , MessageBoxIcon.Error);
                return;
            }
            else
            {
                clsGameConnection.Player1NiceName = txtYourNICENAME.Text;
            }

            OnOpenLoppy?.Invoke(sender, e);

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
