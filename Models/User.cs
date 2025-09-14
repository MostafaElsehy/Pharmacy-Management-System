using System;

namespace Pharmacy_Management_Sysytem.Models
{
    /// <summary>
    /// Represents a user in the pharmacy management system
    /// </summary>
    public class User
    {
        /// <summary>
        /// Gets or sets the unique identifier for the user
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the role of the user (Administrator or Pharmacist)
        /// </summary>
        public string UserRole { get; set; }

        /// <summary>
        /// Gets or sets the username for authentication
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// Gets or sets the password for authentication
        /// </summary>
        public string Password { get; set; }

        /// <summary>
        /// Gets or sets the date when the user was created
        /// </summary>
        public DateTime CreatedDate { get; set; }

        /// <summary>
        /// Gets or sets whether the user account is active
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Initializes a new instance of the User class
        /// </summary>
        public User()
        {
            CreatedDate = DateTime.Now;
            IsActive = true;
        }

        /// <summary>
        /// Initializes a new instance of the User class with specified parameters
        /// </summary>
        /// <param name="userRole">The role of the user</param>
        /// <param name="userName">The username</param>
        /// <param name="password">The password</param>
        public User(string userRole, string userName, string password)
        {
            UserRole = userRole;
            UserName = userName;
            Password = password;
            CreatedDate = DateTime.Now;
            IsActive = true;
        }
    }
}
