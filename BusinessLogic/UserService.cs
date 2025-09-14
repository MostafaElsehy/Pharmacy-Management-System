using System;
using System.Collections.Generic;
using System.Linq;
using Pharmacy_Management_Sysytem.Common;
using Pharmacy_Management_Sysytem.DataAccess;
using Pharmacy_Management_Sysytem.Models;

namespace Pharmacy_Management_Sysytem.BusinessLogic
{
    /// <summary>
    /// Service for User business logic operations
    /// </summary>
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        /// <summary>
        /// Initializes a new instance of the UserService class
        /// </summary>
        /// <param name="userRepository">The user repository</param>
        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
        }

        /// <summary>
        /// Authenticates a user with username and password
        /// </summary>
        /// <param name="userName">The username</param>
        /// <param name="password">The password</param>
        /// <returns>Result containing the authenticated user</returns>
        public Result<User> AuthenticateUser(string userName, string password)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userName))
                {
                    return Result<User>.Failure("Username is required");
                }

                if (string.IsNullOrWhiteSpace(password))
                {
                    return Result<User>.Failure("Password is required");
                }

                var result = _userRepository.Authenticate(userName, password);
                
                // Add debugging information
                if (!result.IsSuccess)
                {
                    return Result<User>.Failure($"Authentication failed: {result.ErrorMessage}");
                }
                
                return result;
            }
            catch (Exception ex)
            {
                return Result<User>.Failure("Error during authentication", ex.Message);
            }
        }

        /// <summary>
        /// Creates a new user
        /// </summary>
        /// <param name="user">The user to create</param>
        /// <returns>Result indicating success or failure</returns>
        public Result CreateUser(User user)
        {
            try
            {
                var validationResult = ValidateUser(user);
                if (!validationResult.IsSuccess)
                {
                    return validationResult;
                }

                return _userRepository.Add(user);
            }
            catch (Exception ex)
            {
                return Result.Failure("Error creating user", ex.Message);
            }
        }

        /// <summary>
        /// Updates an existing user
        /// </summary>
        /// <param name="user">The user to update</param>
        /// <returns>Result indicating success or failure</returns>
        public Result UpdateUser(User user)
        {
            try
            {
                var validationResult = ValidateUser(user);
                if (!validationResult.IsSuccess)
                {
                    return validationResult;
                }

                if (!_userRepository.Exists(user.Id))
                {
                    return Result.Failure("User not found");
                }

                return _userRepository.Update(user);
            }
            catch (Exception ex)
            {
                return Result.Failure("Error updating user", ex.Message);
            }
        }

        /// <summary>
        /// Deletes a user by ID
        /// </summary>
        /// <param name="userId">The user ID to delete</param>
        /// <returns>Result indicating success or failure</returns>
        public Result DeleteUser(int userId)
        {
            try
            {
                if (userId <= 0)
                {
                    return Result.Failure("Invalid user ID");
                }

                if (!_userRepository.Exists(userId))
                {
                    return Result.Failure("User not found");
                }

                return _userRepository.Delete(userId);
            }
            catch (Exception ex)
            {
                return Result.Failure("Error deleting user", ex.Message);
            }
        }

        /// <summary>
        /// Gets all users
        /// </summary>
        /// <returns>Result containing list of users</returns>
        public Result<List<User>> GetAllUsers()
        {
            try
            {
                return _userRepository.GetAll();
            }
            catch (Exception ex)
            {
                return Result<List<User>>.Failure("Error retrieving users", ex.Message);
            }
        }

        /// <summary>
        /// Gets a user by ID
        /// </summary>
        /// <param name="userId">The user ID</param>
        /// <returns>Result containing the user</returns>
        public Result<User> GetUserById(int userId)
        {
            try
            {
                if (userId <= 0)
                {
                    return Result<User>.Failure("Invalid user ID");
                }

                return _userRepository.GetById(userId);
            }
            catch (Exception ex)
            {
                return Result<User>.Failure("Error retrieving user", ex.Message);
            }
        }

        /// <summary>
        /// Gets users by role
        /// </summary>
        /// <param name="role">The user role</param>
        /// <returns>Result containing list of users</returns>
        public Result<List<User>> GetUsersByRole(string role)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(role))
                {
                    return Result<List<User>>.Failure("Role is required");
                }

                if (!UserRole.IsValidRole(role))
                {
                    return Result<List<User>>.Failure("Invalid user role");
                }

                return _userRepository.GetByRole(role);
            }
            catch (Exception ex)
            {
                return Result<List<User>>.Failure("Error retrieving users by role", ex.Message);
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
                if (string.IsNullOrWhiteSpace(role) || !UserRole.IsValidRole(role))
                {
                    return 0;
                }

                return _userRepository.GetUserCountByRole(role);
            }
            catch
            {
                return 0;
            }
        }

        /// <summary>
        /// Validates user data
        /// </summary>
        /// <param name="user">The user to validate</param>
        /// <returns>Result indicating validation success or failure</returns>
        public Result ValidateUser(User user)
        {
            if (user == null)
            {
                return Result.Failure("User cannot be null");
            }

            if (string.IsNullOrWhiteSpace(user.UserName))
            {
                return Result.Failure("Username is required");
            }

            if (user.UserName.Length < 3)
            {
                return Result.Failure("Username must be at least 3 characters long");
            }

            if (string.IsNullOrWhiteSpace(user.Password))
            {
                return Result.Failure("Password is required");
            }

            if (user.Password.Length < 4)
            {
                return Result.Failure("Password must be at least 4 characters long");
            }

            if (string.IsNullOrWhiteSpace(user.UserRole))
            {
                return Result.Failure("User role is required");
            }

            if (!UserRole.IsValidRole(user.UserRole))
            {
                return Result.Failure("Invalid user role. Must be Administrator or Pharmacist");
            }

            return Result.Success();
        }

    }
}
