using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_Project
{
    internal class SqlDbDataAccess
    {
        private const string connectionString = @"Server=localhost\ANIKSQL;Initial Catalog=Vehicle_Service_Center_Management_System;
                                                User Id=sa;Password=hehe;TrustServerCertificate=True;Integrated Security=False;";

        public SqlCommand GetQuery(string query)
        {
            var connection = new SqlConnection(connectionString);
            SqlCommand cmd = new SqlCommand(query, connection);         
            
            return cmd;
        }

    }
}
