using System;
using System.Data;
using System.Data.SqlClient;
using Pharmacy_Management_Sysytem.Common;

namespace Pharmacy_Management_Sysytem.DataAccess
{
    /// <summary>
    /// Provides database connection management for the pharmacy management system
    /// </summary>
    public class DatabaseConnection : IDatabaseConnection
    {
        private readonly string _connectionString;

        /// <summary>
        /// Initializes a new instance of the DatabaseConnection class
        /// </summary>
        public DatabaseConnection()
        {
            _connectionString = Configuration.ConnectionString;
        }

        /// <summary>
        /// Initializes a new instance of the DatabaseConnection class with a specific connection string
        /// </summary>
        /// <param name="connectionString">The database connection string</param>
        public DatabaseConnection(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        /// <summary>
        /// Gets a database connection
        /// </summary>
        /// <returns>A database connection</returns>
        public IDbConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }

        /// <summary>
        /// Tests the database connection
        /// </summary>
        /// <returns>True if connection is successful, false otherwise</returns>
        public bool TestConnection()
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    return connection.State == ConnectionState.Open;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
