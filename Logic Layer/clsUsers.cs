using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic_Layer
{
    public   class clsUsers
    {

        public clsUsers() { }

        public static DataTable GetAllUsers()
        {
            return Data_Access_Layer.clsUserDataAccess.GetAllUsers();
        }
    }
}
