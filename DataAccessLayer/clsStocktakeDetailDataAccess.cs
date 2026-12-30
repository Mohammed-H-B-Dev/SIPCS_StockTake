using System;
using System.Data;
using System.Data.SqlClient;

namespace Data_Access_Layer
{
  
    public static class clsStocktakeDetailDataAccess
    {
        public static bool GetDetailByID(int DetailID, ref int StocktakeID, ref int ProductID,
            ref decimal SystemQtyAtTime, ref decimal ActualQtyEntered, ref decimal ProductPriceAtTime,
            ref decimal Variance, ref decimal VarianceValue)
        {
            bool IsFound = false;
            string query = "SELECT * FROM StocktakeDetails WHERE detail_id = @DetailID;";

            using (SqlConnection conn = new SqlConnection(clsDataAccessSitting.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@DetailID", DetailID);

                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                IsFound = true;
                                StocktakeID = (int)reader["stocktake_id"];
                                ProductID = (int)reader["product_id"];
                                SystemQtyAtTime = Convert.ToDecimal(reader["system_qty_at_time"]);
                                ActualQtyEntered = Convert.ToDecimal(reader["actual_qty_entered"]);
                                ProductPriceAtTime = Convert.ToDecimal(reader["product_price_at_time"]);

                                // جلب الحقول المحسوبة تلقائياً من قاعدة البيانات
                                Variance = Convert.ToDecimal(reader["variance"]);
                                VarianceValue = Convert.ToDecimal(reader["variance_value"]);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        clsUntil.HandelEventViewerExceptions("clsStocktakeDetailDataAccess - GetDetailByID", ex.Message, System.Diagnostics.EventLogEntryType.Error);
                        IsFound = false;
                    }
                }
            }
            return IsFound;
        }

        public static int AddNewDetail(int StocktakeID, int ProductID, decimal SystemQtyAtTime, decimal ActualQtyEntered, decimal ProductPriceAtTime)
        {
            int InsertedID = -1;
            // لاحظ: لا نرسل الحقول المحسوبة هنا، الـ SQL يتكفل بها
            string query = @"INSERT INTO StocktakeDetails (stocktake_id, product_id, system_qty_at_time, actual_qty_entered, product_price_at_time) 
                         VALUES (@StocktakeID, @ProductID, @SystemQtyAtTime, @ActualQtyEntered, @ProductPriceAtTime);
                         SELECT SCOPE_IDENTITY();";

            using (SqlConnection conn = new SqlConnection(clsDataAccessSitting.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@StocktakeID", StocktakeID);
                    cmd.Parameters.AddWithValue("@ProductID", ProductID);
                    cmd.Parameters.AddWithValue("@SystemQtyAtTime", SystemQtyAtTime);
                    cmd.Parameters.AddWithValue("@ActualQtyEntered", ActualQtyEntered);
                    cmd.Parameters.AddWithValue("@ProductPriceAtTime", ProductPriceAtTime);

                    try
                    {
                        conn.Open();
                        object result = cmd.ExecuteScalar();
                        if (result != null && int.TryParse(result.ToString(), out int id))
                        {
                            InsertedID = id;
                        }
                    }
                    catch (Exception ex)
                    {
                        clsUntil.HandelEventViewerExceptions("clsStocktakeDetailDataAccess - AddNewDetail", ex.Message, System.Diagnostics.EventLogEntryType.Error);
                    }
                }
            }
            return InsertedID;
        }

        public static bool UpdateDetail(int DetailID, int StocktakeID, int ProductID, decimal SystemQtyAtTime, decimal ActualQtyEntered, decimal ProductPriceAtTime)
        {
            bool IsUpdated = false;
            string query = @"UPDATE StocktakeDetails 
                         SET stocktake_id = @StocktakeID, product_id = @ProductID, 
                             system_qty_at_time = @SystemQtyAtTime, actual_qty_entered = @ActualQtyEntered, 
                             product_price_at_time = @ProductPriceAtTime 
                         WHERE detail_id = @DetailID;";

            using (SqlConnection conn = new SqlConnection(clsDataAccessSitting.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@DetailID", DetailID);
                    cmd.Parameters.AddWithValue("@StocktakeID", StocktakeID);
                    cmd.Parameters.AddWithValue("@ProductID", ProductID);
                    cmd.Parameters.AddWithValue("@SystemQtyAtTime", SystemQtyAtTime);
                    cmd.Parameters.AddWithValue("@ActualQtyEntered", ActualQtyEntered);
                    cmd.Parameters.AddWithValue("@ProductPriceAtTime", ProductPriceAtTime);

                    try
                    {
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        IsUpdated = (rowsAffected > 0);
                    }
                    catch (Exception ex)
                    {
                        clsUntil.HandelEventViewerExceptions("clsStocktakeDetailDataAccess - UpdateDetail", ex.Message, System.Diagnostics.EventLogEntryType.Error);
                    }
                }
            }
            return IsUpdated;
        }

        public static bool DeleteDetail( )
        {
            bool IsDeleted = false;
            string query = "DELETE FROM StocktakeDetails";

            using (SqlConnection conn = new SqlConnection(clsDataAccessSitting.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {

                    try
                    {
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        IsDeleted = (rowsAffected > 0);
                    }
                    catch (Exception ex)
                    {
                        clsUntil.HandelEventViewerExceptions("clsStocktakeDetailDataAccess - DeleteDetail", ex.Message, System.Diagnostics.EventLogEntryType.Error);
                    }
                }
            }
            return IsDeleted;
        }

        public static DataTable GetAllStocktakeDetailsBystocktake_id(int stocktake_id)
        {
            DataTable dt = new DataTable();
            // استعلام SQL لجلب جميع التفاصيل التي يوجد فيها فرق بين الكمية الفعلية والكمية النظامية
            string query = @"select * from ve_StockTakeDetails
where stocktake_id=@stocktake_id and variance <> 0; ";
            

            using (SqlConnection conn = new SqlConnection(clsDataAccessSitting.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@stocktake_id",SqlDbType.Int).Value=stocktake_id;
                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                dt.Load(reader);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        clsUntil.HandelEventViewerExceptions("clsStocktakeDetailDataAccess - GetAllStocktakeDetails", ex.Message, System.Diagnostics.EventLogEntryType.Error);
                    }
                }
            }
            return dt;
        }
        public static DataTable GetAllStocktakeDetails()
        {
            DataTable dt = new DataTable();
            // استعلام SQL لجلب جميع التفاصيل التي يوجد فيها فرق بين الكمية الفعلية والكمية النظامية
            string query = @"select * from ve_StockTakeDetails ; ";


            using (SqlConnection conn = new SqlConnection(clsDataAccessSitting.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                dt.Load(reader);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        clsUntil.HandelEventViewerExceptions("clsStocktakeDetailDataAccess - GetAllStocktakeDetails", ex.Message, System.Diagnostics.EventLogEntryType.Error);
                    }
                }
            }
            return dt;
        }

        public static int Getstocktake_idIsOpen()
        {
            int stocktake_id = 0;


            using (SqlConnection conn = new SqlConnection(clsDataAccessSitting.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_CheckIsStockTakeOpen", conn))
                {
                    cmd.CommandType =CommandType.StoredProcedure;


                    SqlParameter outputIdParam = new SqlParameter("@stocktake_id", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(outputIdParam);

                    try
                    {
                        conn.Open();
                        cmd.ExecuteNonQuery();
                      
                            stocktake_id =(int) cmd.Parameters["@stocktake_id"].Value;
                        
                    }
                    catch (Exception ex)
                    {
                        clsUntil.HandelEventViewerExceptions("clsStocktakeDetailDataAccess - Getstocktake_idIsOpen", ex.Message, System.Diagnostics.EventLogEntryType.Error);
                    }
                }
            }
            return stocktake_id;
        }
        public static bool UpdatestocktakeStatus_idIsOpen(int stocktake_id,int status)
        {
            bool isUpdate = false; 

            using (SqlConnection conn = new SqlConnection(clsDataAccessSitting.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_UpdateStatusStockTake", conn))
                {
                    cmd.CommandType =CommandType.StoredProcedure;


                    cmd.Parameters.AddWithValue("@stocktake_id", stocktake_id);
                    cmd.Parameters.AddWithValue("@status", status);

                    try
                    {
                        conn.Open();
                      
                        isUpdate =(cmd.ExecuteNonQuery()>0);
                    }
                    catch (Exception ex)
                    {
                        clsUntil.HandelEventViewerExceptions("clsStocktakeDetailDataAccess - AddNewDetail", ex.Message, System.Diagnostics.EventLogEntryType.Error);
                    }
                }
            }
            return isUpdate;
        }

        /// <summary>
        /// يقوم بتنفيذ الإجراء المخزن sp_HandleStocktake وجلب تفاصيل الجرد الحالي في DataTable
        /// بشكل عام تقوم بعمل جرد جديد وتعبئة جدول المخزن فية تفاصيل لاجرد 
        /// </summary>
        /// <returns>DataTable يحتوي على بيانات الـ View المسترجعة</returns>
        public static DataTable ExecuteStocktakeAndGetDetails()
        {

            DataTable dtResult = new DataTable();

            using (SqlConnection conn = new SqlConnection(clsDataAccessSitting.ConnectionString))
            {
            
                using (SqlCommand cmd = new SqlCommand("sp_HandleStocktake", conn))
                {

                    cmd.CommandType = CommandType.StoredProcedure;
                  
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        try
                        {
                            conn.Open();
                            // تنفيذ الأمر وتعبئة الـ DataTable بالبيانات القادمة من الـ View
                            adapter.Fill(dtResult);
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
                }
            }

            // إرجاع الجدول محمل بالبيانات كاملة
            return dtResult;
        }


        public static bool UpdateActual_qty_Entered(int stocktake_id,int product_id, decimal actual_qty_entered)
        {

            int RowsAffected = -1;

            using (SqlConnection conn = new SqlConnection(clsDataAccessSitting.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_UpdateActual_qty_Entered", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    //cmd.Parameters.AddWithValue("@stocktake_id", stocktake_id);
                    //cmd.Parameters.AddWithValue("@product_id", product_id);
                    //cmd.Parameters.AddWithValue("@NewQty", NewQty);

                    cmd.Parameters.Add("@stocktake_id", SqlDbType.Int).Value = stocktake_id;
                    cmd.Parameters.Add("@product_id", SqlDbType.Int).Value = product_id;
                    cmd.Parameters.Add("@actual_qty_entered", SqlDbType.Decimal).Value = actual_qty_entered; // أو SqlDbType.Int حسب قاعدة البيانات


                    try
                        {
                        conn.Open();
                          RowsAffected = cmd.ExecuteNonQuery();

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
            }

            // إرجاع الجدول محمل بالبيانات كاملة
            return (RowsAffected>0);
        }
        /// <summary>
        /// يقوم باعتماد الجرد نهائياً، وترحيل المنتجات والمستخدمين إلى جداول الهيستوري ومسح المسودة.
        /// </summary>
        public static bool ExecuteFinalCommitAndArchive(int StocktakeID,DataTable dt)
        {
            bool IsSuccess = false;

            // استدعاء الإجراء المخزن الموحد الذي يقوم بالترحيل والتنظيف
            string procedureName = "[sp_CommitAndArchiveStocktake]";

            using (SqlConnection conn = new SqlConnection(clsDataAccessSitting.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(procedureName, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // البارامترات المطلوبة للترحيل والربط
                    cmd.Parameters.AddWithValue("@StocktakeID", StocktakeID);
                    cmd.Parameters.AddWithValue("@TypeStocktakeUsers", dt);

                    try
                    {
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();

                        // بما أن البروسيجير يحتوي على عمليات INSERT و DELETE متعددة، فإذا تأثرت أسطر يعني أن العملية تمت
                        IsSuccess = (rowsAffected > 0);
                    }
                    catch (Exception ex)
                    {
                        clsUntil.HandelEventViewerExceptions("clsStocktakeFinalDataAccess - ExecuteFinalCommitAndArchive", ex.Message, System.Diagnostics.EventLogEntryType.Error);
                        IsSuccess = false;
                    }
                }
            }
            return IsSuccess;
        }


        public static DataTable GetFinalStocktakeDetails(int StocktakeID)
        {
            DataTable dt = new DataTable();
            string query = "SELECT * FROM StocktakeFinalDetails WHERE stocktake_id = @StocktakeID;";

            using (SqlConnection conn = new SqlConnection(clsDataAccessSitting.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@StocktakeID", StocktakeID);

                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                dt.Load(reader);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        clsUntil.HandelEventViewerExceptions("clsStocktakeFinalDataAccess - GetFinalStocktakeDetails", ex.Message, System.Diagnostics.EventLogEntryType.Error);
                    }
                }
            }
            return dt;
        }

        public static DataTable GetFinalStocktakeReport(int StocktakeID)
        {
            DataTable dt = new DataTable();
            string ProcedureName = "sp_GetStockTakeReport";
            
            using (SqlConnection conn = new SqlConnection(clsDataAccessSitting.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(ProcedureName, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // البارامترات المطلوبة للترحيل والربط
                    cmd.Parameters.AddWithValue("@stocktake_id", StocktakeID);

                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                dt.Load(reader);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        clsUntil.HandelEventViewerExceptions("clsStocktakeFinalDataAccess - GetFinalStocktakeReport", ex.Message, System.Diagnostics.EventLogEntryType.Error);
                    }
                }
            }
            return dt;
        }




        public static bool UpdateStoclTakeDetails(DataTable dtForSql)
        {


            int RowsAffected = -1;
            using (SqlConnection conn = new SqlConnection(clsDataAccessSitting.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("[sp_UpdateStocktakeDetails]", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

              

                    SqlParameter sqlTableParameter = cmd.Parameters.AddWithValue("@InsertTable", dtForSql);

                    sqlTableParameter.SqlDbType=SqlDbType.Structured;
                    sqlTableParameter.TypeName ="[udt_StocktakeDetails]";

                    try
                    {
                        conn.Open();
                        RowsAffected=cmd.ExecuteNonQuery();
                        System.Diagnostics.Debug.WriteLine($"Rows Affected: {RowsAffected}");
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
            }

            // إرجاع الجدول محمل بالبيانات كاملة
            return (RowsAffected>0);
        }

    }
}
