using SelfInv_Project;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Data_Access_Layer
{
    public  class clsUntil
    {
        void _Update()
        {
            decimal variance = 0;
            decimal variance_value = 0;
          //  dgvProductsDetails.EndEdit();
            //foreach (DataGridViewRow RS in dgvProductsDetails.Rows)
            //{
            //    //  if (RS.Cells["C_product_id"].Value == null) continue;

            //    DataRow rowToUpdate = clsGlobal.dtStockTakeProduct.AsEnumerable()
            //        .FirstOrDefault(RT => Convert.ToInt32(RT["product_id"]) == Convert.ToInt32(RS.Cells["C_product_id"].Value));

            //    // إذا وجدنا السطر المطابق، نقوم بتحديث الكمية والفارق فوراً
            //    if (rowToUpdate != null)
            //    {

            //        var cellValue = RS.Cells["C_actual_qty_entered"].Value;
            //        decimal actualQty = (cellValue != null && cellValue != DBNull.Value && !string.IsNullOrWhiteSpace(cellValue.ToString()))
            //                          ? Convert.ToDecimal(cellValue)
            //                      : 0m;
            //        // decimal actualQty =Convert.ToDecimal(RS.Cells["C_actual_qty_entered"].Value);
            //        //first we update qty 
            //        rowToUpdate["actual_qty_entered"] = actualQty;


            //        // rowToUpdate["actual_qty_entered"] = Convert.ToDecimal(RS.Cells["C_actual_qty_entered"].Value);

            //        //and we caluc   variance and variance value
            //        variance=Convert.ToDecimal(rowToUpdate["actual_qty_entered"])-Convert.ToDecimal(rowToUpdate["system_qty_at_time"]);

            //        variance_value = (variance*(decimal)rowToUpdate["product_price_at_time"]);
            //        rowToUpdate["variance"]=variance;
            //        rowToUpdate["variance_value"]=variance_value;
            //    }
            //}

            clsGlobal.dtStockTakeProduct.AcceptChanges();
        }
        public static void HandelEventViewerExceptions(string SourceNameClassLibrary, string eMessage, EventLogEntryType type)
        {

            try
            {

                if (!EventLog.SourceExists("Tasks_" + SourceNameClassLibrary))
                    EventLog.CreateEventSource("Tasks_" + SourceNameClassLibrary, null);

                EventLog.WriteEntry("Tasks_" + SourceNameClassLibrary, "An except problem is : "+ eMessage, type);




            }
            catch (Exception e)
            {
                EventLog.WriteEntry("Tasks_ Data Access Layer Until", "There a problem in code event log exceptions...", type);

            }
        }

        static long Code = 8932;
        //static public string Encoding(string Text)
        //{
        //    string st = "";
        //    foreach (char c in Text)
        //    {
        //        st+= Convert.ToChar(((int) c  +Code));


        //    }

        //    return st;
        //}

        //static public string Decoding(string Text)
        //{
        //    string st = "";
        //    foreach (char c in Text)
        //    {
        //        st+= Convert.ToChar(((int)c-Code));
            
        //    }
        //    return st;
        //}
    }
}
