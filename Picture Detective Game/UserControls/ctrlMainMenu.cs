using Picture_Detective_Game.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Picture_Detective_Game.UserControls
{
    public partial class ctrlMainMenu : UserControl
    {
        public event EventHandler OnHostGame_Click;
        public event EventHandler OnJoinGame_Click;
        

        public ctrlMainMenu()
        {
            InitializeComponent();
        }

        private void btnHostGame_MouseEnter(object sender, EventArgs e)
        {
            btnHostGame.BackgroundImage = Resources.btnHostGameSelected;
        }

        private void btnHostGame_MouseLeave(object sender, EventArgs e)
        {
            btnHostGame.BackgroundImage = Resources.btnHostGame;
        }

        private void btnJoinGame_MouseEnter(object sender, EventArgs e)
        {
            btnJoinGame.BackgroundImage = Resources.btnJoinGameSelected;
        }

        private void btnJoinGame_MouseLeave(object sender, EventArgs e)
        {
            btnJoinGame.BackgroundImage = Resources.btnJoinGame;
        }

        private void txtNiceName_Enter(object sender, EventArgs e)
        {
            txtNiceName.Clear();
        }

        private void txtNiceName_Leave(object sender, EventArgs e)
        {
            if (txtNiceName.Text == string.Empty)
            {
                txtNiceName.Text = "Enter your NiceName ...";
            }
        }

        private void btnHostGame_Click(object sender, EventArgs e)
        {
            if (txtNiceName.Text == string.Empty || txtNiceName.Text == "Enter your NiceName ...")
            {
                clsGameConnection.Player1NiceName = "Player_1";
            }
            else
            {
                clsGameConnection.Player1NiceName = txtNiceName.Text;
            }

            OnHostGame_Click?.Invoke(sender, e);
        }

        private void btnJoinGame_Click(object sender, EventArgs e)
        {
            if (txtNiceName.Text == string.Empty || txtNiceName.Text == "Enter your NiceName ...")
            {
                clsGameConnection.Player2NiceName = "Player_2";
            }
            else
            {
                clsGameConnection.Player2NiceName = txtNiceName.Text;
            }

            OnJoinGame_Click?.Invoke(sender, e);
        }

    }
}
