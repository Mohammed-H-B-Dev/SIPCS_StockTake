using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic_Layer
{
    public class clsProduct 
    {

        public clsProduct() { }

        public DataTable GetAllProducts()
        {
            return Data_Access_Layer.clsProductDataAccess.GetAllProducts();
        }


    }
}
