using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace FastSocietiesManagement
{
    public static class DatabaseConfig
    {
        // Replace 'YOUR_SERVER_NAME' with the Server Name you copied from SSMS
        private static readonly string connectionString = @"Data Source=DESKTOP-G3PT36A\SQLEXPRESS;Initial Catalog=FASTSocietiesDB;Integrated Security=True;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Connect Timeout=30;Encrypt=False;TrustServerCertificate=True;Packet Size=4096;Command Timeout=0";

        // This method hands out a fresh connection whenever a form needs one
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}