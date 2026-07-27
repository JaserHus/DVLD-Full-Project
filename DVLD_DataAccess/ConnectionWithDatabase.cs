using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
    public class ConnectionWithDatabase
    {
        public static string ConnectionString()
        {
            return "Server =.; Database = DVLD; User Id = sa; Password =123456;";
        }
    }



}
