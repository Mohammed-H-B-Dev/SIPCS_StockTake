using Data_Access_Layer;
using Logic_Layer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace SelfInv_Project
{
    public partial class frmStockTake : Form
    {
        public frmStockTake()
        {
            InitializeComponent();
        }

        DataTable dtStockTakeProduct;
      // بعد اغلاق الجرد يتم عمل تصفير لبيانات الجرد في الجدوال الموقتة

     //       يتم تعديل  form frmAddQty_


        void _AddQtyActual(string str)
        {
            if (string.IsNullOrEmpty(str))
            {
                str="0";
            }
            dgvProductsDetails.CurrentRow.Cells[0].Value = str;
            int p_id =(int)dgvProductsDetails.CurrentRow.Cells[3].Value ;






            string FilterExpression = "product_id = " + p_id;
            decimal actualQty = Convert.ToDecimal(str);
            // البحث في الـ DataTable
            DataRow[] rowsToUpdate = dtStockTakeProduct.Select(FilterExpression);

            // 4. التصحيح المهم: التثبت من أن المصفوفة تحتوي على أسطر فعلياً (Length > 0)
            if (rowsToUpdate != null && rowsToUpdate.Length > 0)
            {
                // قراءة الكمية الفعلية بأمان
                

                // 5. التحديث لكل الأسطر المطابقة (سواء سطر واحد أو أكثر)
                foreach (DataRow row in rowsToUpdate)
                {
                    row.BeginEdit(); // تعليق الأحداث مؤقتاً لرفع الأداء

                    row["actual_qty_entered"] = actualQty;

                    decimal systemQty = Convert.ToDecimal(row["system_qty_at_time"]);
                    decimal price = Convert.ToDecimal(row["product_price_at_time"]);

                    // حساب الفروقات
               decimal     variance = actualQty - systemQty;
                    decimal variance_value = variance * price;

                    row["variance"] = variance;
                    row["variance_value"] = variance_value;

                    row.EndEdit(); // تثبيت التعديل في الداتا تيبل
                }
            }

            SendKeys.Send("{ENTER}");



        }

        private void btnActuak_qty_Click(object sender, EventArgs e)
        {

            if (dgvProductsDetails.Rows.Count<=0)
            {
                MessageBox.Show("There are no items to inventory.", "Wrong", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
           frmAddQty_ frm = new frmAddQty_
                ();
            frm.OnEnterQty+=_AddQtyActual;
            frm.ShowDialog();
        }
        void _LoadData(bool GetDataPrevFromDataBase =false ,int stocktakeID=-1)
        {
            if (GetDataPrevFromDataBase)
                /// يقوم بااستدعاء الفيو الذي يحتوي على بيانات الجرد السابقة 
                dtStockTakeProduct=clsStocktakeDetail.GetAllStocktakeDetails();
            else
            {
             
                try
                {
                    /// بشكل عام تقوم بعمل جرد جديد وتعبئة جدول المخزن فية تفاصيل لاجرد 
                    dtStockTakeProduct = clsStocktakeDetail.ExecuteStocktakeAndGetDetails();
                }
                catch (SqlException ex)
                {
                    // هنا يتم التقاط الأخطاء القادمة من SQL Server (مثل كود الخطأ 50048 الذي قمت بكتابته)
                    // نقوم بإعادة رمي الخطأ (throw) لكي يظهر في واجهة المستخدم (UI)
                    MessageBox.Show($"خطأ في قاعدة البيانات: {ex.Message}", "Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                    return;
                }
                catch (Exception ex)
                {
                    // التقاط أي أخطاء عامة أخرى
                    MessageBox.Show($"خطأ في قاعدة البيانات: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            if(dtStockTakeProduct.Columns.Count > 0 )
            {
                int v = 0;
                foreach (DataRow item in dtStockTakeProduct.Rows)
                {
                    int rowIndex = dgvProductsDetails.Rows.Add();
                  

                    dgvProductsDetails.Rows[rowIndex].Cells["C_product_id"].Value = (int) item["product_id"];
                    dgvProductsDetails.Rows[rowIndex].Cells["C_product_name"].Value =  (string)item["product_name"];
                    if ((string)item["category_name"] == "الأعواد"||(string)item["category_name"]=="الدهون")
                        dgvProductsDetails.Rows[rowIndex].Cells["C_system_qty_at_time"].Value =  (decimal)item["system_qty_at_time"];
                    else
                        dgvProductsDetails.Rows[rowIndex].Cells["C_system_qty_at_time"].Value =  Convert.ToInt32(item["system_qty_at_time"]);

                    if ((string)item["category_name"] == "الأعواد"||(string)item["category_name"]=="الدهون")
                        dgvProductsDetails.Rows[rowIndex].Cells["C_actual_qty_entered"].Value =  (decimal)item["actual_qty_entered"];
                    else
                        dgvProductsDetails.Rows[rowIndex].Cells["C_actual_qty_entered"].Value =  Convert.ToInt32(item["actual_qty_entered"]);


                    
                }
                clsGlobal.dtStockTakeProduct= dtStockTakeProduct.Copy();
            }
        }
        private void frmStockTake_Load(object sender, EventArgs e)
        {
            int StockTakeId = -1;
            dgvProductsDetails.AllowUserToAddRows = false;
            dgvProductsDetails.AllowUserToDeleteRows   = false;


            StockTakeId = clsStocktakeDetail.Getstocktake_idIsOpen();
            //قم باحضار الايدي حق الجرد المفتوح لو كان يبغاء يحذفة او يبغاء يواصل مرة ثانية  
            //  لو بيواصل مرة ثانية لاتحذف شي
            //      بس لما تفتح الجرد مرة ثانية يقوم بتحميل البيانات السابقة من الجدول المركزي السابق التي تمت علية العمليات

            if (StockTakeId>0)
            {


                if (MessageBox.Show("There Stock Take open , Are you sure you want to delete it ?  ", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question)==DialogResult.Yes)
                {
                    //status 1 is new
                    //status 2 is cansoled 
                    // status 3 is Compleated

                    clsStocktakeDetail.UpdatestocktakeStatus_idIsOpen(StockTakeId, 2);


                    clsStocktakeDetail.DeleteDetail();
                    _LoadData();
                    return;

                }
                else
                {

                }
            }
            else
            {
                _LoadData();
                return;
            }
            _LoadData(true, StockTakeId);
        }

        private void frmStockTake_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.F2:
                    btnAdd_Actuak_qty.PerformClick();
                    break;
              

            }

            if(e.Alt&&   e.Shift)
            {
                btnPerformStocktake.PerformClick();
            }

        }

        //This Method will update the actual quantity entered and
        //calculate the variance and variance value for each product in the DataGridView.
        //It will then update the corresponding rows in the global DataTable and accept the changes.



        private void btnPerformStocktake_Click(object sender, EventArgs e)
        {
            if (dgvProductsDetails.Rows.Count<=0)
            {
                MessageBox.Show("There are no items to inventory.", "Wrong", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {



           

                //Update Actual qty entered
                DataTable dtForSql = dtStockTakeProduct.DefaultView.ToTable("InsertTable", false,
   "stocktake_id",
   "product_id",
   "system_qty_at_time",
   "actual_qty_entered",
   "product_price_at_time");




                // المشكله انه لا يتم التعديل على الجدول في قاعدة البيانات بعد التعديل على الجدول في الفورم
                //   والمشكله انه لما اسوي نسخ للجدول لا ينتسخ يطلع فاضي 
                //     الحل انه نسوي نسخه للبيانا المعدله ف يالداتا جرد فيو نسخة صحيحة
                //dgvProductsDetails.DataSource = dtForSql;
              

                if (dtForSql.Rows.Count>0)
                {

                
                if (!clsStocktakeDetail.UpdateStoclTakeDetails(dtForSql))
                {
                    MessageBox.Show("No Data To Update", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }
                    else
                {


                    MessageBox.Show("No Data To Update", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }
            catch (Exception ex)
            {
                clsUntil.HandelEventViewerExceptions("SelfInv Project Presentation -frmStockTake  - Update Table After Perform StockTake ", ex.Message, System.Diagnostics.EventLogEntryType.Error);

            }





            // بدل ما يتم التعديل صف بصف  الافضل ارسال الجدول كامل مرة واحدة ويتم التعديل على كامل الاصفوف مرة واحدة في لغة
            //   T-Sql
            // and we use Table value function
            //to send  our data table  to  sql table






            frmStockTakePerform frm = new frmStockTakePerform();

            frm.ShowDialog();
            _HandlinPublicThings_StockTake();




        }

        void _HandlinPublicThings_StockTake()
        {
            if (clsGlobal.StockTakeProductIsFinished)
            {
                btnAdd_Actuak_qty.Enabled = false;
                btnPerformStocktake.Enabled = false;
                dgvProductsDetails.Enabled = false;
            }
        }

        private void btnCansole_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmStockTake_FormClosed(object sender, FormClosedEventArgs e)
        {
            try

                
            {
                int StockTakeId = clsStocktakeDetail.Getstocktake_idIsOpen();
                if (StockTakeId>0)
                {
                    if (MessageBox.Show("There Stock Take open , Are you sure you want to delete it ?  ", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question)==DialogResult.Yes)
                    {
                        //status 1 is new
                        //status 2 is canceled 
                        // status 3 is Completed

                        clsStocktakeDetail.UpdatestocktakeStatus_idIsOpen(StockTakeId, 2);


                        clsStocktakeDetail.DeleteDetail();


                    }


                }

            }
            catch(Exception ex)
            {

            }
        }

    }
}
