using Picture_Detective_Game.UserControls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Picture_Detective_Game
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void LoadCenteredControl(UserControl control)
        {
            panelContent.Controls.Clear();
            control.Dock = DockStyle.None;
            panelContent.Controls.Add(control);

            control.Left = (panelContent.ClientSize.Width - control.Width) / 2;
            //control.Top = (panelContent.ClientSize.Height - control.Height) / 3;
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            ctrlFullMainMenu ctrlMainMenu = new ctrlFullMainMenu();
            LoadCenteredControl(ctrlMainMenu);


            //ctrlStartGame ctrlStartGame = new ctrlStartGame();
            //LoadCenteredControl(ctrlStartGame);
        }
    }
}
