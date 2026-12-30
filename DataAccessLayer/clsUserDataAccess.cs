using System;
using System.Data;
using System.Data.SqlClient;
namespace Data_Access_Layer
{


    public static class clsUserDataAccess
    {
        public static DataTable GetAllUsers()
        {

            string query = @"select * from Users;";

            DataTable dt = new DataTable();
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
                        clsUntil.HandelEventViewerExceptions("clsProductDataAccess - UpdateProduct", ex.Message, System.Diagnostics.EventLogEntryType.Error);
                    }
                }
            }
            return dt;
        }

        public static bool GetUserByID(int UserID, ref string Username, ref string Password, ref string Role)
        {
            bool IsFound = false;
            string query = "SELECT * FROM Users WHERE user_id = @UserID;";

            using (SqlConnection conn = new SqlConnection(clsDataAccessSitting.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", UserID);

                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                IsFound = true;
                                Username = (string)reader["username"];
                                Password = (string)reader["password"];

                                // معالجة الـ DBNull في حال كانت الصلاحية فارغة بالنظام
                                Role = (reader["role"] != DBNull.Value) ? (string)reader["role"] : "";
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // تسجيل الخطأ في الـ Event Viewer بنفس أسلوبك الخاص
                        clsUntil.HandelEventViewerExceptions("clsUserDataAccess - GetUserByID [Get By ID]", ex.Message, System.Diagnostics.EventLogEntryType.Error);
                        IsFound = false;
                    }
                }
            }
            return IsFound;
        }



        public static int AddNewUser(string Username, string Password,string Name, string Role)
        {
            int InsertedID = -1;
            string query = @"INSERT INTO Users (username, password,name, role) 
                         VALUES (@Username, @Password,@Name, @Role);
                         SELECT SCOPE_IDENTITY();";

            using (SqlConnection conn = new SqlConnection(clsDataAccessSitting.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", Username);
                    cmd.Parameters.AddWithValue("@Password", Password);
                    cmd.Parameters.AddWithValue("@Name", Name);
                    cmd.Parameters.AddWithValue("@Role", Role);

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
                        clsUntil.HandelEventViewerExceptions("clsUserDataAccess - AddNewUser", ex.Message, System.Diagnostics.EventLogEntryType.Error);
                    }
                }
            }
            return InsertedID;
        }

        public static bool UpdateUser(int UserID, string Username, string Password,string Name , string Role)
        {
            bool IsUpdated = false;
            string query = @"UPDATE Users 
                         SET username = @Username, password = @Password,name =@Name, role = @Role 
                         WHERE user_id = @UserID;";

            using (SqlConnection conn = new SqlConnection(clsDataAccessSitting.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", UserID);
                    cmd.Parameters.AddWithValue("@Username", Username);
                    cmd.Parameters.AddWithValue("@Password", Password);
                    cmd.Parameters.AddWithValue("@Name", Name);

                    cmd.Parameters.AddWithValue("@Role",Role);

                    try
                    {
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        IsUpdated = (rowsAffected > 0);
                    }
                    catch (Exception ex)
                    {
                        clsUntil.HandelEventViewerExceptions("clsUserDataAccess - UpdateUser", ex.Message, System.Diagnostics.EventLogEntryType.Error);
                    }
                }
            }
            return IsUpdated;
        }

        public static bool DeleteUser(int UserID)
        {
            bool IsDeleted = false;
            string query = "DELETE FROM Users WHERE user_id = @UserID;";

            using (SqlConnection conn = new SqlConnection(clsDataAccessSitting.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", UserID);

                    try
                    {
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        IsDeleted = (rowsAffected > 0);
                    }
                    catch (Exception ex)
                    {
                        clsUntil.HandelEventViewerExceptions("clsUserDataAccess - DeleteUser", ex.Message, System.Diagnostics.EventLogEntryType.Error);
                    }
                }
            }
            return IsDeleted;
        }
    }


}