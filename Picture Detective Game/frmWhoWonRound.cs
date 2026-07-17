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
    public partial class frmWhoWonRound : Form
    {
        public event Action<string> OnThereIsWinner;

        public frmWhoWonRound()
        {
            InitializeComponent();
        }

        private void frmWhoWonRound_Load(object sender, EventArgs e)
        {
            btnPlayer1.Text = clsGameConnection.Player1NiceName;
            btnPlayer2.Text = clsGameConnection.Player2NiceName;
        }

        private void btnPlayer1_Click(object sender, EventArgs e)
        {
            OnThereIsWinner.Invoke("Player1");
            this.Close();
        }

        private void btnPlayer2_Click(object sender, EventArgs e)
        {
            OnThereIsWinner.Invoke("Player2");
            this.Close();
        }

        private void btnNoOne_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
