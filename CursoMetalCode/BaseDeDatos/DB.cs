using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Text;

namespace BaseDeDatos
{
    public class DB
    {
        private string _connectionstring;
        protected SqlConnection _connection;

        public DB(string server, string db, string user, string password)
        {
            _connectionstring = $"Data Source={server};Initial Catalog={db};" +
               $"User={user};Password={password}";
            _connection = new SqlConnection(_connectionstring);
        }
        
        public void Connection()
        {
            _connection.Open();
        }
    }
}
