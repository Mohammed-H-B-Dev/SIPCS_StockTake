using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SelfInv_Project
{
    public partial class frmAddQty_ : Form
    {
      public  delegate void AfterAddQty (string str);

        public event AfterAddQty OnEnterQty;

        public frmAddQty_()
        {
            InitializeComponent();
        }

        private void frmAddQty__Load(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            OnEnterQty?.Invoke(txtAddQty.Text);
            btnClose.PerformClick();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmAddQty__KeyDown(object sender, KeyEventArgs e)
        {
            
        }

        private void txtAddQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar)&&e.KeyChar!='.'&&e.KeyChar!=(Char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void txtAddQty_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnSave.PerformClick();
            }

            if (e.KeyCode == Keys.Escape)
            {
                btnClose.PerformClick();
            }
        }
    }
}
