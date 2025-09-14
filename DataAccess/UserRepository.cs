using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Pharmacy_Management_Sysytem.Common;
using Pharmacy_Management_Sysytem.Models;

namespace Pharmacy_Management_Sysytem.DataAccess
{
    /// <summary>
    /// Repository for User data access operations
    /// </summary>
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        /// <summary>
        /// Initializes a new instance of the UserRepository class
        /// </summary>
        /// <param name="databaseConnection">The database connection</param>
        public UserRepository(IDatabaseConnection databaseConnection) 
            : base(databaseConnection, "users")
        {
        }

        /// <summary>
        /// Maps a DataRow to a User entity
        /// </summary>
        /// <param name="row">The DataRow to map</param>
        /// <returns>The mapped User entity</returns>
        protected override User MapDataRowToEntity(DataRow row)
        {
            return new User
            {
                Id = Convert.ToInt32(row["id"]),
                UserRole = row["userRole"].ToString(),
                UserName = row["userName"].ToString(),
                Password = row["pass"].ToString(),
                CreatedDate = DateTime.Now, // Default value since column doesn't exist
                IsActive = true // Default value since column doesn't exist
            };
        }

        /// <summary>
        /// Adds a new user
        /// </summary>
        /// <param name="entity">The user to add</param>
        /// <returns>Result indicating success or failure</returns>
        public override Result Add(User entity)
        {
            try
            {
                if (UserNameExists(entity.UserName))
                {
                    return Result.Failure("Username already exists");
                }

                var query = @"INSERT INTO users (userRole, userName, pass) 
                             VALUES (@UserRole, @UserName, @Password)";
                
                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@UserRole", entity.UserRole),
                    new SqlParameter("@UserName", entity.UserName),
                    new SqlParameter("@Password", entity.Password)
                };

                var rowsAffected = ExecuteNonQuery(query, parameters);
                return rowsAffected > 0 ? Result.Success() : Result.Failure("Failed to add user");
            }
            catch (Exception ex)
            {
                return Result.Failure("Error adding user", ex.Message);
            }
        }

        /// <summary>
        /// Updates an existing user
        /// </summary>
        /// <param name="entity">The user to update</param>
        /// <returns>Result indicating success or failure</returns>
        public override Result Update(User entity)
        {
            try
            {
                var query = @"UPDATE users SET userRole = @UserRole, userName = @UserName, 
                             pass = @Password WHERE id = @Id";
                
                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@Id", entity.Id),
                    new SqlParameter("@UserRole", entity.UserRole),
                    new SqlParameter("@UserName", entity.UserName),
                    new SqlParameter("@Password", entity.Password)
                };

                var rowsAffected = ExecuteNonQuery(query, parameters);
                return rowsAffected > 0 ? Result.Success() : Result.Failure("Failed to update user");
            }
            catch (Exception ex)
            {
                return Result.Failure("Error updating user", ex.Message);
            }
        }

        /// <summary>
        /// Gets a user by username
        /// </summary>
        /// <param name="userName">The username</param>
        /// <returns>Result containing the user</returns>
        public Result<User> GetByUserName(string userName)
        {
            try
            {
                var query = "SELECT * FROM users WHERE userName = @UserName";
                var parameters = new SqlParameter[] { new SqlParameter("@UserName", userName) };
                var dataTable = ExecuteQuery(query, parameters);

                if (dataTable.Rows.Count == 0)
                {
                    return Result<User>.Failure($"No user found with username {userName}");
                }

                var user = MapDataRowToEntity(dataTable.Rows[0]);
                return Result<User>.Success(user);
            }
            catch (Exception ex)
            {
                return Result<User>.Failure($"Error retrieving user with username {userName}", ex.Message);
            }
        }

        /// <summary>
        /// Authenticates a user with username and password
        /// </summary>
        /// <param name="userName">The username</param>
        /// <param name="password">The password</param>
        /// <returns>Result containing the authenticated user</returns>
        public Result<User> Authenticate(string userName, string password)
        {
            try
            {
                var query = "SELECT * FROM users WHERE userName = @UserName AND pass = @Password";
                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@UserName", userName),
                    new SqlParameter("@Password", password)
                };
                var dataTable = ExecuteQuery(query, parameters);

                if (dataTable.Rows.Count == 0)
                {
                    return Result<User>.Failure($"No user found with username '{userName}' and password");
                }

                var user = MapDataRowToEntity(dataTable.Rows[0]);
                return Result<User>.Success(user);
            }
            catch (Exception ex)
            {
                return Result<User>.Failure("Error authenticating user", ex.Message);
            }
        }

        /// <summary>
        /// Gets all users by role
        /// </summary>
        /// <param name="role">The user role</param>
        /// <returns>Result containing list of users</returns>
        public Result<List<User>> GetByRole(string role)
        {
            try
            {
                var query = "SELECT * FROM users WHERE userRole = @Role";
                var parameters = new SqlParameter[] { new SqlParameter("@Role", role) };
                var dataTable = ExecuteQuery(query, parameters);
                var users = dataTable.Rows.Cast<DataRow>().Select(MapDataRowToEntity).ToList();
                return Result<List<User>>.Success(users);
            }
            catch (Exception ex)
            {
                return Result<List<User>>.Failure($"Error retrieving users with role {role}", ex.Message);
            }
        }

        /// <summary>
        /// Checks if a username already exists
        /// </summary>
        /// <param name="userName">The username to check</param>
        /// <returns>True if username exists, false otherwise</returns>
        public bool UserNameExists(string userName)
        {
            try
            {
                var query = "SELECT COUNT(1) FROM users WHERE userName = @UserName";
                var parameters = new SqlParameter[] { new SqlParameter("@UserName", userName) };
                var result = ExecuteScalar(query, parameters);
                return Convert.ToInt32(result) > 0;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Gets the count of users by role
        /// </summary>
        /// <param name="role">The user role</param>
        /// <returns>Number of users with the specified role</returns>
        public int GetUserCountByRole(string role)
        {
            try
            {
                var query = "SELECT COUNT(1) FROM users WHERE userRole = @Role";
                var parameters = new SqlParameter[] { new SqlParameter("@Role", role) };
                var result = ExecuteScalar(query, parameters);
                return Convert.ToInt32(result);
            }
            catch
            {
                return 0;
            }
        }
    }
}
