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
    public partial class frmCategories : Form
    {
        public event Action<string> OnCategorySelected;

        public frmCategories()
        {
            InitializeComponent();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            string CategorySelected = cbCategory.Text;

            OnCategorySelected?.Invoke(CategorySelected);

            this.Close();
        }

        private void frmCategories_Load(object sender, EventArgs e)
        {
            cbCategory.SelectedIndex = 0;
        }
    }
}
