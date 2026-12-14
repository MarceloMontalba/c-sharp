using System.Data.SqlClient;

namespace Ejercicio1
{
    internal abstract class DbConnection
    {
        protected SqlConnection _connection;

        public DbConnection(string server, string database, string user, string password)
        {
            string config = $"Data Source={server}; Initial Catalog={database};";
            config += $"User={user}; Password={password}; TrustServerCertificate=True;";

            _connection = new SqlConnection(config);
        }

        public void Connect()
        {
            _connection.Open();
        }

        public void Close()
        {
            if (_connection != null && _connection.State == System.Data.ConnectionState.Open)
            {
                _connection.Close();
            }
        }
    }
}
