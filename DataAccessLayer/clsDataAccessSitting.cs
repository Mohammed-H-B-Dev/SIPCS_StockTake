using System.Configuration;

namespace Data_Access_Layer
{
    public class clsDataAccessSitting
    {
       public static string ConnectionString = ConfigurationManager.ConnectionStrings["MyConnectionDB"].ConnectionString;

        //public static string ConnectionString = "Server =.; Database = HotelManagementSystem;User Id = sa; Password=sa123456;";
    }
}
