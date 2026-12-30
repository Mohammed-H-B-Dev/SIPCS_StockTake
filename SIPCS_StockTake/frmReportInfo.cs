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
    public partial class frmReportInfo : Form
    {
        DataTable dtReport;
        int _stocktake_id;

        double _totalDeficitamount = 0;


        public frmReportInfo(int stocktake_id)
        {
            InitializeComponent();
            _stocktake_id= stocktake_id;
        }

        private void btnFinshStockTake_Click(object sender, EventArgs e)
        {
            if (clsGlobal.StockTakeProductIsFinished)
            {
                Application.Exit();
            }
        }

        void _Process_Variance_BackGround()
        {
            foreach (DataRow item in dtReport.Rows)
            {
                if ((decimal)item["Actual_variance_value"]<0)
                {
                    _totalDeficitamount=   (Convert.ToDouble(item["Actual_variance_value"])+_totalDeficitamount);

                }
                else if ((decimal)item["Actual_variance_value"]>0)
                {
                    _totalIncreasevalue=   (Convert.ToDouble(item["Actual_variance_value"])+_totalIncreasevalue);
                }
            }
        }
        double _totalIncreasevalue = 0;
        private void frmReportInfo_Load(object sender, EventArgs e)
        {
            dtReport= clsStocktakeDetail.GetFinalStocktakeReport(_stocktake_id);
            if (dtReport.Rows.Count > 0)
            {
                dgvReport.DataSource = dtReport;
                _Process_Variance_BackGround();
            }
            txtDeficitamount.Text= _totalDeficitamount.ToString();
            txtIncreasevalue.Text= _totalIncreasevalue.ToString();

        }

        private void btnPrintReport_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This Not Implemented","Confirm",MessageBoxButtons.OK,MessageBoxIcon.Information);
            if (clsGlobal.StockTakeProductIsFinished)
            {
                Application.Exit();
            }
        }
    }
}
