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
    public partial class ctrlFullMainMenu : UserControl
    {
        public ctrlFullMainMenu()
        {
            InitializeComponent();
        }

        private void LoadControl(UserControl control)
        {
            panelContent.Controls.Clear();
            control.Dock = DockStyle.Fill;
            panelContent.Controls.Add(control);
        }

        private void ctrlMainMenu1_OnHostGame_Click(object sender, EventArgs e)
        {
            ctrlHostGame ctrlHostGame = new ctrlHostGame();

            ctrlHostGame.OnBack_Click += CtrlMainMenu1_OnBack_Click;
            ctrlHostGame.OnOpenLoppy += CtrlLoppy_OnOpenLoppy;

            LoadControl(ctrlHostGame);
        }

        private void CtrlLoppy_OnOpenLoppy(object sender, EventArgs e)
        {
            ctrlLobby ctrlLobby = new ctrlLobby();

            ctrlLobby.OnStartGame_Click += CtrlLobby_OnStartGame_Click;

            LoadControl(ctrlLobby);
        }

        private void CtrlLobby_OnStartGame_Click(object sender, EventArgs e)
        {
            ctrlStartGame ctrlStartGame = new ctrlStartGame();

            LoadControl(ctrlStartGame);
        }

        private void CtrlMainMenu1_OnBack_Click(object sender, EventArgs e)
        {
            LoadControl(ctrlMainMenu1);
        }

        private void ctrlMainMenu1_OnJoinGame_Click(object sender, EventArgs e)
        {
            ctrlJoinGame ctrlJoinGame = new ctrlJoinGame();

            ctrlJoinGame.OnBack_Click += CtrlMainMenu1_OnBack_Click;

            ctrlJoinGame.OnConnected += CtrlLoppy_OnOpenLoppy;

            LoadControl(ctrlJoinGame);
        }

        

    }
}
