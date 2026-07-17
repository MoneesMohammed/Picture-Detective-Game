using Picture_Detective_Game.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Picture_Detective_Game.UserControls
{
    public partial class ctrlStartGame : UserControl
    {
        public ctrlStartGame()
        {
            InitializeComponent();
        }

        string folder;
        string[] images;
        int index1;
        int index2;
        Random random = new Random();
        frmCategories frmCategories = new frmCategories();

        int Player1Points = 0;
        int Player2Points = 0;


        private void ctrlStartGame_Load(object sender, EventArgs e)
        {
           lblPlayer1Name.Text = clsGameConnection.Player1NiceName;
           lblPlayer2Name.Text = clsGameConnection.Player2NiceName;

            if (clsGameConnection.IsHost)// Host
            {
                frmCategories.OnCategorySelected += FrmCategories_OnCategorySelected;
                frmCategories.ShowDialog();

                NextRound();

                lblPlayer1Name.ForeColor = Color.OrangeRed;

            }
            else// Client
            {
                btnReset.Visible = false;
                btnReveal.Visible = false;
                btnChangeCategory.Visible = false;

                clsGameConnection.OnMessageReceived += GameConnection_OnMessageReceived;

                lblPlayer2Name.ForeColor = Color.OrangeRed;
            }

        }

        private void FrmCategories_OnCategorySelected(string Category)
        {
            folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", Category);
            images = Directory.GetFiles(folder);

            clsGameConnection.SendMessage(Category);//To Client
        }

        private void GameConnection_OnMessageReceived(string message)
        {
            if (message == "REVEAL")
            {
                //pbMe.Visible = true;
                pbMe.Image = Image.FromFile(images[index2]);
            }
            else if (message == "RESET")
            {
                //pbMe.Visible = false;
                pbMe.Image = Resources.pbDefault;

            }
            else if (message.Contains('/'))
            {
                //pbMe.Visible = false;
                pbMe.Image = Resources.pbDefault;

                string[] indexs = message.Split('/');

                if (int.TryParse(indexs[0], out int playerIndex) && int.TryParse(indexs[1], out int myIndex))
                {
                    index1 = playerIndex;
                    index2 = myIndex;

                    //pbMe.Image = Image.FromFile(images[myIndex]);
                    pbPlayer.Image = Image.FromFile(images[playerIndex]);
                }

            }
            else if (message.Contains("Player"))
            {
                if (message == "Player1")
                {
                    Player1Points += 1;
                    lblPlayer1Points.Text = Player1Points.ToString();
                }
                else
                {
                    Player2Points += 1;
                    lblPlayer2Points.Text = Player2Points.ToString();
                }
            }
            else
            {
                folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", message);

                images = Directory.GetFiles(folder);
            }

            //MessageBox.Show(message);
        }


        private void btnReset_Click(object sender, EventArgs e)
        {
            //clsGameConnection.SendMessage("RESET");//To Client

            //pbMe.Visible = false;

            frmWhoWonRound frmWhoWonRound = new frmWhoWonRound();
            frmWhoWonRound.OnThereIsWinner += FrmWhoWonRound_OnThereIsWinner;
            frmWhoWonRound.ShowDialog();

            NextRound();

        }

        private void FrmWhoWonRound_OnThereIsWinner(string Winner)
        {
            if (Winner == "Player1")
            {
                Player1Points += 1;
                lblPlayer1Points.Text = Player1Points.ToString();
            }
            else
            {
                Player2Points += 1;
                lblPlayer2Points.Text = Player2Points.ToString();
            }

            clsGameConnection.SendMessage(Winner);//To Client
        }

        private void NextRound()
        {
            pbMe.Image = Resources.pbDefault;

            index1 = random.Next(images.Length);
            index2 = random.Next(images.Length);

            while (index1 == index2)
            {
                index2 = random.Next(images.Length);
            }


           // pbMe.Image = Image.FromFile(images[index1]);
            pbPlayer.Image = Image.FromFile(images[index2]);


            clsGameConnection.SendMessage($"{index1}/{index2}");//To Client

            btnReset.Enabled = false;
        }








        private void btnReveal_Click(object sender, EventArgs e)
        {
            clsGameConnection.SendMessage("REVEAL");//To Client
            //pbMe.Visible = true;

            pbMe.Image = Image.FromFile(images[index1]);

            btnReset.Enabled = true;

        }

        private void btnChangeCategory_Click(object sender, EventArgs e)
        {
            frmCategories.ShowDialog();
            //btnReset.PerformClick();
            NextRound();
        }
    }
}
