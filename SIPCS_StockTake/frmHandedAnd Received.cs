using Logic_Layer;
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
    public partial class frmHandedAnd_Received : Form
    {

        public delegate void HandedAnd_ReceivedUsers(Dictionary<int,string> Users) ;
        public  event HandedAnd_ReceivedUsers OnChooseUsers;
        public frmHandedAnd_Received()
        {
            InitializeComponent();
        }
        

        DataTable dtUsers;

        private void cmbHandedOrReceved2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void frmHandedAnd_Received_Load(object sender, EventArgs e)
        {

            dtUsers =clsUsers.GetAllUsers();
            if (dtUsers.Rows.Count > 0)
            {

                cmbHandedOrReceved1.SelectedIndex = 3;
                cmbHandedOrReceved2.SelectedIndex = 3;
                cmbHandedOrReceved3.SelectedIndex = 3;


                foreach (DataRow item in dtUsers.Rows)
                {
                    cmbUsers1.Items.Add(item["name"]);
                    cmbUsers2.Items.Add(item["name"]);
                    if (dtUsers.Rows.Count > 2)
                        cmbUsers3.Items.Add(item["name"]);

                }
                cmbUsers1.SelectedIndex=0;
                if (dtUsers.Rows.Count > 1)
                    cmbUsers2.SelectedIndex=1;
                if (dtUsers.Rows.Count > 2)
                    cmbUsers3.SelectedIndex=3;


                foreach (DataRow item in dtUsers.Rows)
                {
                    if (cmbUsers1.Text == (string)item["name"])
                    {
                        txtRole1.Text=(string)item["role"];
                    }
                    if (cmbUsers2.Text == (string)item["name"])
                    {
                        txtRole2.Text=(string)item["role"];
                    }
                    if (cmbUsers3.Text == (string)item["name"])
                    {
                        txtRole3.Text=(string)item["role"];
                    }

                }
                
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        void _Validation()
        {
            if (cmbUsers1.Text==cmbUsers2.Text)
            {
                
            }
        }

        private void btnChoose_Click(object sender, EventArgs e)
        {
            Dictionary<int, string> dc = new Dictionary<int, string>();

            foreach (DataRow item in dtUsers.Rows)
            {
                if (cmbUsers1.Text == (string)item["name"])
                {
                    if (!dc.ContainsKey((int)item["user_id"]))

                        dc.Add((int)item["user_id"], cmbHandedOrReceved1.Text);
                }
                if (cmbUsers2.Text == (string)item["name"])
                {
                    if(!dc.ContainsKey((int)item["user_id"])) 
                    dc.Add((int)item["user_id"], cmbHandedOrReceved2.Text);
                }
                if (cmbUsers3.Text == (string)item["name"])
                {
                    if (!dc.ContainsKey((int)item["user_id"]))
                        dc.Add((int)item["user_id"], cmbHandedOrReceved2.Text);
                }
            }

            if (dc != null)
            {
                OnChooseUsers?.Invoke(dc);
                this.Close();

            }
        }
    }
}
