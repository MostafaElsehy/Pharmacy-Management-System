using System.Collections.Generic;
using Pharmacy_Management_Sysytem.Common;
using Pharmacy_Management_Sysytem.Models;

namespace Pharmacy_Management_Sysytem.DataAccess
{
    /// <summary>
    /// Repository interface for User data access operations
    /// </summary>
    public interface IUserRepository : IRepository<User>
    {
        /// <summary>
        /// Gets a user by username
        /// </summary>
        /// <param name="userName">The username</param>
        /// <returns>Result containing the user</returns>
        Result<User> GetByUserName(string userName);

        /// <summary>
        /// Authenticates a user with username and password
        /// </summary>
        /// <param name="userName">The username</param>
        /// <param name="password">The password</param>
        /// <returns>Result containing the authenticated user</returns>
        Result<User> Authenticate(string userName, string password);

        /// <summary>
        /// Gets all users by role
        /// </summary>
        /// <param name="role">The user role</param>
        /// <returns>Result containing list of users</returns>
        Result<List<User>> GetByRole(string role);

        /// <summary>
        /// Checks if a username already exists
        /// </summary>
        /// <param name="userName">The username to check</param>
        /// <returns>True if username exists, false otherwise</returns>
        bool UserNameExists(string userName);

        /// <summary>
        /// Gets the count of users by role
        /// </summary>
        /// <param name="role">The user role</param>
        /// <returns>Number of users with the specified role</returns>
        int GetUserCountByRole(string role);
    }
}
