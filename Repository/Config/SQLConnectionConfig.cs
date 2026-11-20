using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository.Config
{
    public class SQLConnectionConfig : ISQLConnectionConfig
    {
        string _connectionString;
        public SQLConnectionConfig(string connectionString)
        {
            _connectionString = connectionString;
        }

        public SqlConnection CreateConnection()
        {
            var connection = new SqlConnection(_connectionString);
            if (connection.State != System.Data.ConnectionState.Open)
            {
                connection.Open();
            }
 
            return connection;
        }

        // Implement ISQLConnectionConfig members
        public string Drive()
        {
            return string.Empty;
        }

        public string Brake()
        {
            return string.Empty;
        }

        public void Start()
        {
            // no-op
        }

        public void Stop()
        {
            // no-op
        }
    }
}
