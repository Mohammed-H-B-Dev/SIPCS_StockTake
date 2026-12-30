using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SelfInv_Project
{
    internal static class Program
    {
        public static string ConnectionString = ConfigurationManager.ConnectionStrings["MyConnectionDB"].ConnectionString;

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            bool isReady = false;
            try
            {
                var conn = new SqlConnection(ConnectionString);
                conn.Open();
                isReady= conn.State==System.Data.ConnectionState.Open;


            }catch(SqlException sex)
            {
                MessageBox.Show("Error accord when connected with data base:\n"+sex.Message, "Error",MessageBoxButtons.OK,MessageBoxIcon.Error);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error accord when connected with data base:"+ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        

            if (isReady)
                Application.Run(new frmStockTake());
          
        }
    }
}
