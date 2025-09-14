using System.Data;

namespace Pharmacy_Management_Sysytem.DataAccess
{
    /// <summary>
    /// Interface for database connection management
    /// </summary>
    public interface IDatabaseConnection
    {
        /// <summary>
        /// Gets a database connection
        /// </summary>
        /// <returns>A database connection</returns>
        IDbConnection GetConnection();

        /// <summary>
        /// Tests the database connection
        /// </summary>
        /// <returns>True if connection is successful, false otherwise</returns>
        bool TestConnection();
    }
}
