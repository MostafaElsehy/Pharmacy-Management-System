using System.Collections.Generic;
using Pharmacy_Management_Sysytem.Common;
using Pharmacy_Management_Sysytem.Models;

namespace Pharmacy_Management_Sysytem.BusinessLogic
{
    /// <summary>
    /// Service interface for User business logic operations
    /// </summary>
    public interface IUserService
    {
        /// <summary>
        /// Authenticates a user with username and password
        /// </summary>
        /// <param name="userName">The username</param>
        /// <param name="password">The password</param>
        /// <returns>Result containing the authenticated user</returns>
        Result<User> AuthenticateUser(string userName, string password);

        /// <summary>
        /// Creates a new user
        /// </summary>
        /// <param name="user">The user to create</param>
        /// <returns>Result indicating success or failure</returns>
        Result CreateUser(User user);

        /// <summary>
        /// Updates an existing user
        /// </summary>
        /// <param name="user">The user to update</param>
        /// <returns>Result indicating success or failure</returns>
        Result UpdateUser(User user);

        /// <summary>
        /// Deletes a user by ID
        /// </summary>
        /// <param name="userId">The user ID to delete</param>
        /// <returns>Result indicating success or failure</returns>
        Result DeleteUser(int userId);

        /// <summary>
        /// Gets all users
        /// </summary>
        /// <returns>Result containing list of users</returns>
        Result<List<User>> GetAllUsers();

        /// <summary>
        /// Gets a user by ID
        /// </summary>
        /// <param name="userId">The user ID</param>
        /// <returns>Result containing the user</returns>
        Result<User> GetUserById(int userId);

        /// <summary>
        /// Gets users by role
        /// </summary>
        /// <param name="role">The user role</param>
        /// <returns>Result containing list of users</returns>
        Result<List<User>> GetUsersByRole(string role);

        /// <summary>
        /// Gets the count of users by role
        /// </summary>
        /// <param name="role">The user role</param>
        /// <returns>Number of users with the specified role</returns>
        int GetUserCountByRole(string role);

        /// <summary>
        /// Validates user data
        /// </summary>
        /// <param name="user">The user to validate</param>
        /// <returns>Result indicating validation success or failure</returns>
        Result ValidateUser(User user);
    }
}
