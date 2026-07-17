using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Picture_Detective_Game.UserControls
{
    public partial class ctrlJoinGame : UserControl
    {
        public event EventHandler OnBack_Click;
        public event EventHandler OnConnected;

        
        private string YourNICENAME;
        public ctrlJoinGame()
        {
            InitializeComponent();

            this.YourNICENAME = clsGameConnection.Player2NiceName;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            OnBack_Click?.Invoke(sender, e);
        }

        private void ctrlJoinGame_Load(object sender, EventArgs e)
        {
            clsGameConnection.IsHost = false;
            txtYourNICENAME.Text = YourNICENAME;
        }

        private void btnJoinGame_Click(object sender, EventArgs e)
        {
            if (txtHostIPAddress.Text != string.Empty)
                clsGameConnection.HostIP = txtHostIPAddress.Text;
            else
            {
                MessageBox.Show("You must enter a IP Address", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            if (txtYourNICENAME.Text == string.Empty)
            {
                MessageBox.Show("You must enter a NickName", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                clsGameConnection.Player2NiceName = txtYourNICENAME.Text;
            }

            OnConnected?.Invoke(sender, e);



        }

        private void txtHostIPAddress_Enter(object sender, EventArgs e)
        {
            txtHostIPAddress.Clear();
        }
    }
}
