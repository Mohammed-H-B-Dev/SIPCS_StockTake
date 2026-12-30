using Logic_Layer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace SelfInv_Project
{
    public partial class frmStockTakePerform : Form
    {
        public frmStockTakePerform()
        {
            InitializeComponent();
        }
        int stocktake_id = 0;
        DataTable dtStockTakeProduct;


        //This  Method will color the variance column in the DataGridView based on its value.
        //If the variance is negative,
        //the row will be colored red, and if it's positive, it will be colored green.
        void _Process_Variance_BackGround()
        {
            foreach (DataGridViewRow item in dgvProductsDetails.Rows)
            {
                if ((decimal)item.Cells["variance"].Value<0)
                {
                    item.DefaultCellStyle.BackColor = Color.Red;
                }else if((decimal)item.Cells["variance"].Value>0)
                    item.DefaultCellStyle.BackColor = Color.Green;
            }
        }


        void _LoadData()
        {
              stocktake_id = (int)clsGlobal.dtStockTakeProduct.Rows[0]["stocktake_id"];
            dtStockTakeProduct = clsStocktakeDetail.GetAllStocktakeDetailsBystocktake_id(stocktake_id); 

            if (dtStockTakeProduct.Columns.Count > 0)
            {
                dgvProductsDetails.DataSource = dtStockTakeProduct;

                _Process_Variance_BackGround();
            }
        }
        private void frmStockTakePerform_Load(object sender, EventArgs e)
        {

            dgvProductsDetails.AllowUserToAddRows = false;
            dgvProductsDetails.AllowUserToDeleteRows   = false;
            _LoadData();
        }


    //    عمل حل ل الجرود المفتوحة ةتغير حالتها الى مكتملة


     //            بعدين عمل احتساب للنسبة المسموحة من الادهان والاعواد السائبة  التي نوع القياس حقها بالجرام
       //          وتحديد المستلمين والمسلمين
         //           وتنفيذ الجرد والتعديل على الكميات الفعلية في جدول المنتجات

        private void frmStockTakePerform_FormClosed(object sender, FormClosedEventArgs e)
        {
        }

        //This Method will be called when the user
        //chooses the users for handing and receiving the stocktake.
        //It will create a DataTable with the chosen users and their roles,
        //and then call the ExecuteFinalCommitAndArchive method to finalize the stocktake and archive it.
        void _PushData(Dictionary<int, string> Users)
        {
           
            DataTable dt = new DataTable();
            dt.Columns.Add("StocktakeID");
            dt.Columns.Add("UserID");
            dt.Columns.Add("UserRole");
            

            foreach (var item in Users)
            {
                DataRow dr = dt.NewRow();
                dr["StocktakeID"]=stocktake_id;
                dr["UserID"]=item.Key;
                dr["UserRole"]=item.Value;

                dt.Rows.Add(dr);



            }
            clsStocktakeDetail.dtStockTakeProduct=clsGlobal.dtStockTakeProduct.Copy();


            if (clsStocktakeDetail.ExecuteFinalCommitAndArchive( stocktake_id,dt))
            {
                MessageBox.Show("Calculate Allowance is  Successfully .", "Confirm", MessageBoxButtons.OK, MessageBoxIcon.Information);
               clsGlobal.StockTakeProductIsFinished=true;
                btnPrintReport.Enabled=true;

                    //  in screen Manager  i will create a Screen to show Reports Stockt Takes By AdminStiter
            }
            else
            {
                MessageBox.Show("Calculate Allowance is  Failed .", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }

        private void btnCalculateAllowence_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("Are you sure you want to  Calculate Allowance , After Clicking  Yas you cannot undo.","Confirm",MessageBoxButtons.YesNo,MessageBoxIcon.Information)==DialogResult.Yes)
            {
                frmHandedAnd_Received frm = new frmHandedAnd_Received();
                frm.OnChooseUsers+= _PushData ;
                frm.ShowDialog();
            }
        }

        private void btnPrintReport_Click(object sender, EventArgs e)
        {
            frmReportInfo frm =new frmReportInfo(stocktake_id);

            frm.ShowDialog();


        }

        private void btnFinshStockTake_Click(object sender, EventArgs e)
        {
            if (clsGlobal.StockTakeProductIsFinished)
            {
                if(MessageBox.Show("Are you sure you want to exit Stock take? before print report ? ","Confirm",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes)
                Application.Exit();

            }
        }
    }
}
