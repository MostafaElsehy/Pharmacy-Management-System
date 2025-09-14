using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Pharmacy_Management_Sysytem.Common;

namespace Pharmacy_Management_Sysytem.DataAccess
{
    /// <summary>
    /// Base repository class providing common database operations
    /// </summary>
    /// <typeparam name="T">The entity type</typeparam>
    public abstract class BaseRepository<T> : IRepository<T> where T : class
    {
        protected readonly IDatabaseConnection _databaseConnection;
        protected readonly string _tableName;

        /// <summary>
        /// Initializes a new instance of the BaseRepository class
        /// </summary>
        /// <param name="databaseConnection">The database connection</param>
        /// <param name="tableName">The table name</param>
        protected BaseRepository(IDatabaseConnection databaseConnection, string tableName)
        {
            _databaseConnection = databaseConnection ?? throw new ArgumentNullException(nameof(databaseConnection));
            _tableName = tableName ?? throw new ArgumentNullException(nameof(tableName));
        }

        /// <summary>
        /// Executes a query and returns a DataTable
        /// </summary>
        /// <param name="query">The SQL query</param>
        /// <param name="parameters">Optional SQL parameters</param>
        /// <returns>DataTable with query results</returns>
        protected DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            using (var connection = _databaseConnection.GetConnection())
            {
                using (var command = new SqlCommand(query, connection as SqlConnection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    using (var adapter = new SqlDataAdapter(command))
                    {
                        var dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        return dataTable;
                    }
                }
            }
        }

        /// <summary>
        /// Executes a non-query command (INSERT, UPDATE, DELETE)
        /// </summary>
        /// <param name="query">The SQL command</param>
        /// <param name="parameters">Optional SQL parameters</param>
        /// <returns>Number of affected rows</returns>
        protected int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            using (var connection = _databaseConnection.GetConnection())
            {
                connection.Open();
                using (var command = new SqlCommand(query, connection as SqlConnection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    return command.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Executes a scalar query and returns the result
        /// </summary>
        /// <param name="query">The SQL query</param>
        /// <param name="parameters">Optional SQL parameters</param>
        /// <returns>The scalar result</returns>
        protected object ExecuteScalar(string query, SqlParameter[] parameters = null)
        {
            using (var connection = _databaseConnection.GetConnection())
            {
                connection.Open();
                using (var command = new SqlCommand(query, connection as SqlConnection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    return command.ExecuteScalar();
                }
            }
        }

        /// <summary>
        /// Maps a DataRow to an entity
        /// </summary>
        /// <param name="row">The DataRow to map</param>
        /// <returns>The mapped entity</returns>
        protected abstract T MapDataRowToEntity(DataRow row);

        /// <summary>
        /// Gets all entities from the table
        /// </summary>
        /// <returns>Result containing list of entities</returns>
        public virtual Result<List<T>> GetAll()
        {
            try
            {
                var query = $"SELECT * FROM {_tableName}";
                var dataTable = ExecuteQuery(query);
                var entities = dataTable.Rows.Cast<DataRow>().Select(MapDataRowToEntity).ToList();
                return Result<List<T>>.Success(entities);
            }
            catch (Exception ex)
            {
                return Result<List<T>>.Failure($"Error retrieving all {_tableName} records", ex.Message);
            }
        }

        /// <summary>
        /// Gets an entity by its ID
        /// </summary>
        /// <param name="id">The entity ID</param>
        /// <returns>Result containing the entity</returns>
        public virtual Result<T> GetById(int id)
        {
            try
            {
                var query = $"SELECT * FROM {_tableName} WHERE Id = @Id";
                var parameters = new SqlParameter[] { new SqlParameter("@Id", id) };
                var dataTable = ExecuteQuery(query, parameters);

                if (dataTable.Rows.Count == 0)
                {
                    return Result<T>.Failure($"No {_tableName} found with ID {id}");
                }

                var entity = MapDataRowToEntity(dataTable.Rows[0]);
                return Result<T>.Success(entity);
            }
            catch (Exception ex)
            {
                return Result<T>.Failure($"Error retrieving {_tableName} with ID {id}", ex.Message);
            }
        }

        /// <summary>
        /// Checks if an entity exists
        /// </summary>
        /// <param name="id">The entity ID</param>
        /// <returns>True if entity exists, false otherwise</returns>
        public virtual bool Exists(int id)
        {
            try
            {
                var query = $"SELECT COUNT(1) FROM {_tableName} WHERE Id = @Id";
                var parameters = new SqlParameter[] { new SqlParameter("@Id", id) };
                var result = ExecuteScalar(query, parameters);
                return Convert.ToInt32(result) > 0;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Deletes an entity by its ID
        /// </summary>
        /// <param name="id">The entity ID</param>
        /// <returns>Result indicating success or failure</returns>
        public virtual Result Delete(int id)
        {
            try
            {
                var query = $"DELETE FROM {_tableName} WHERE Id = @Id";
                var parameters = new SqlParameter[] { new SqlParameter("@Id", id) };
                var rowsAffected = ExecuteNonQuery(query, parameters);

                if (rowsAffected == 0)
                {
                    return Result.Failure($"No {_tableName} found with ID {id}");
                }

                return Result.Success();
            }
            catch (Exception ex)
            {
                return Result.Failure($"Error deleting {_tableName} with ID {id}", ex.Message);
            }
        }

        /// <summary>
        /// Adds a new entity (must be implemented by derived classes)
        /// </summary>
        /// <param name="entity">The entity to add</param>
        /// <returns>Result indicating success or failure</returns>
        public abstract Result Add(T entity);

        /// <summary>
        /// Updates an existing entity (must be implemented by derived classes)
        /// </summary>
        /// <param name="entity">The entity to update</param>
        /// <returns>Result indicating success or failure</returns>
        public abstract Result Update(T entity);
    }
}
