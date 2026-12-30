using Data_Access_Layer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic_Layer
{
    public class clsStocktakeDetail
    {

        public clsStocktakeDetail()
        {
            
        }


        public clsStocktakeDetail(int DetailID, int StocktakeID, int ProductID, decimal SystemQtyAtTime, decimal ActualQtyEntered, decimal ProductPriceAtTime, decimal Variance, decimal VarianceValue, decimal varianceValue)
        {
            this.DetailID = DetailID;
            this.StocktakeID = StocktakeID;
            this.ProductID = ProductID;
            this.SystemQtyAtTime = SystemQtyAtTime;
            this.ActualQtyEntered = ActualQtyEntered;
            this.ProductPriceAtTime = ProductPriceAtTime;
            this.Variance = Variance;
            this.VarianceValue = VarianceValue;
        }

        public decimal Variance { get; }
        public decimal VarianceValue { get; }
        public int DetailID { get; private set; }
        public int StocktakeID { get; }
        public int ProductID { get; }
        public decimal SystemQtyAtTime { get; }
        public decimal ActualQtyEntered { get; }
        public decimal ProductPriceAtTime { get; }


        public static DataTable ExecuteStocktakeAndGetDetails()
        {
            try
            {
                return Data_Access_Layer.clsStocktakeDetailDataAccess.ExecuteStocktakeAndGetDetails();
            }
            catch (SqlException ex)
            {
                // هنا يتم التقاط الأخطاء القادمة من SQL Server (مثل كود الخطأ 50048 الذي قمت بكتابته)
                // نقوم بإعادة رمي الخطأ (throw) لكي يظهر في واجهة المستخدم (UI)
                throw new Exception($"خطأ في قاعدة البيانات: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                // التقاط أي أخطاء عامة أخرى
                throw new Exception($"حدث خطأ غير متوقع: {ex.Message}", ex);
            }
          
        }

        //Update qty Entered Row by Row 
        public static bool UpdateActual_qty_Entered(int stocktake_id, int product_ID, decimal NewQty)
        {
            return clsStocktakeDetailDataAccess.UpdateActual_qty_Entered(stocktake_id, product_ID, NewQty);
        }

        //Update qty Entered All Table One Time
        public static bool UpdateStoclTakeDetails(DataTable table)
        {
            return clsStocktakeDetailDataAccess.UpdateStoclTakeDetails(table);
        }

        public static DataTable GetFinalStocktakeReport(int StocktakeID)
        {
            return clsStocktakeDetailDataAccess.GetFinalStocktakeReport(StocktakeID);
        }
        public static bool DeleteDetail()
        {
            return clsStocktakeDetailDataAccess.DeleteDetail();
        }
        public static DataTable GetAllStocktakeDetailsBystocktake_id(int stocktake_id)
        {
            return Data_Access_Layer.clsStocktakeDetailDataAccess.GetAllStocktakeDetailsBystocktake_id(stocktake_id);
        }
        public static DataTable GetAllStocktakeDetails()
        {
            return Data_Access_Layer.clsStocktakeDetailDataAccess.GetAllStocktakeDetails();
        }
        public static int Getstocktake_idIsOpen()
        {
            return clsStocktakeDetailDataAccess.Getstocktake_idIsOpen();
        }
        public static DataTable dtStockTakeProduct = new DataTable();

        public static bool UpdatestocktakeStatus_idIsOpen(int stocktake_id, int status)
        {
            return clsStocktakeDetailDataAccess.UpdatestocktakeStatus_idIsOpen(stocktake_id, status);
        }

        
        public static bool ExecuteFinalCommitAndArchive(int StocktakeID, DataTable dt)
        {
            return clsStocktakeDetailDataAccess.ExecuteFinalCommitAndArchive(StocktakeID, dt);
        }
    }
}
