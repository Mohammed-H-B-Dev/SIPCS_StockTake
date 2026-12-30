using System;
using System.Data;
using System.Data.SqlClient;
namespace Data_Access_Layer
{
    
    public static class clsProductDataAccess
    {

           public static DataTable GetAllProducts()
        {
           
            string query = @"select * from ProductDetails;";

            DataTable dt= new DataTable();
            using (SqlConnection conn = new SqlConnection(clsDataAccessSitting.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                   
                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if(reader.HasRows)
                            {
                                dt.Load(reader);
                            }
                         
                          
                        }

                    }
                    catch (Exception ex)
                    {
                        clsUntil.HandelEventViewerExceptions("clsProductDataAccess - UpdateProduct", ex.Message, System.Diagnostics.EventLogEntryType.Error);
                    }
                }
            }
            return dt;
        }

        public static bool GetProductByID(int ProductID, ref string ProductName, ref int CategoryID, ref int UnitID, ref decimal SystemQuantity, ref decimal Price)
        {
            bool IsFound = false;
            string query = "SELECT * FROM Products WHERE product_id = @ProductID;";

            using (SqlConnection conn = new SqlConnection(clsDataAccessSitting.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ProductID", ProductID);

                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                IsFound = true;
                                ProductName = (string)reader["product_name"];
                                CategoryID = (int)reader["category_id"];
                                UnitID = (int)reader["unit_id"];
                                SystemQuantity = Convert.ToDecimal(reader["system_quantity"]);
                                Price = Convert.ToDecimal(reader["price"]);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        clsUntil.HandelEventViewerExceptions("clsProductDataAccess - GetProductByID", ex.Message, System.Diagnostics.EventLogEntryType.Error);
                        IsFound = false;
                    }
                }
            }
            return IsFound;
        }

        public static int AddNewProduct(string ProductName, int CategoryID, int UnitID, decimal SystemQuantity, decimal Price)
        {
            int InsertedID = -1;
            string query = @"INSERT INTO Products (product_name, category_id, unit_id, system_quantity, price) 
                         VALUES (@ProductName, @CategoryID, @UnitID, @SystemQuantity, @Price);
                         SELECT SCOPE_IDENTITY();";

            using (SqlConnection conn = new SqlConnection(clsDataAccessSitting.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ProductName", ProductName);
                    cmd.Parameters.AddWithValue("@CategoryID", CategoryID);
                    cmd.Parameters.AddWithValue("@UnitID", UnitID);
                    cmd.Parameters.AddWithValue("@SystemQuantity", SystemQuantity);
                    cmd.Parameters.AddWithValue("@Price", Price);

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
                        clsUntil.HandelEventViewerExceptions("clsProductDataAccess - AddNewProduct", ex.Message, System.Diagnostics.EventLogEntryType.Error);
                    }
                }
            }
            return InsertedID;
        }

        public static bool UpdateProduct(int ProductID, string ProductName, int CategoryID, int UnitID, decimal SystemQuantity, decimal Price)
        {
            bool IsUpdated = false;
            string query = @"UPDATE Products 
                         SET product_name = @ProductName, category_id = @CategoryID, unit_id = @UnitID, system_quantity = @SystemQuantity, price = @Price 
                         WHERE product_id = @ProductID;";

            using (SqlConnection conn = new SqlConnection(clsDataAccessSitting.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ProductID", ProductID);
                    cmd.Parameters.AddWithValue("@ProductName", ProductName);
                    cmd.Parameters.AddWithValue("@CategoryID", CategoryID);
                    cmd.Parameters.AddWithValue("@UnitID", UnitID);
                    cmd.Parameters.AddWithValue("@SystemQuantity", SystemQuantity);
                    cmd.Parameters.AddWithValue("@Price", Price);

                    try
                    {
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        IsUpdated = (rowsAffected > 0);
                    }
                    catch (Exception ex)
                    {
                        clsUntil.HandelEventViewerExceptions("clsProductDataAccess - UpdateProduct", ex.Message, System.Diagnostics.EventLogEntryType.Error);
                    }
                }
            }
            return IsUpdated;
        }

        public static bool DeleteProduct(int ProductID)
        {
            bool IsDeleted = false;
            string query = "DELETE FROM Products WHERE product_id = @ProductID;";

            using (SqlConnection conn = new SqlConnection(clsDataAccessSitting.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ProductID", ProductID);

                    try
                    {
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        IsDeleted = (rowsAffected > 0);
                    }
                    catch (Exception ex)
                    {
                        clsUntil.HandelEventViewerExceptions("clsProductDataAccess - DeleteProduct", ex.Message, System.Diagnostics.EventLogEntryType.Error);
                    }
                }
            }
            return IsDeleted;
        }
    }
}
