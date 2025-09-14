namespace Pharmacy_Management_Sysytem.Models
{
    /// <summary>
    /// Defines the available user roles in the pharmacy management system
    /// </summary>
    public static class UserRole
    {
        /// <summary>
        /// Administrator role with full system access
        /// </summary>
        public const string Administrator = "Administrator";

        /// <summary>
        /// Pharmacist role with limited access to medicine operations
        /// </summary>
        public const string Pharmacist = "Pharmacist";

        /// <summary>
        /// Gets all available user roles
        /// </summary>
        /// <returns>Array of available user roles</returns>
        public static string[] GetAllRoles()
        {
            return new string[] { Administrator, Pharmacist };
        }

        /// <summary>
        /// Validates if the provided role is valid
        /// </summary>
        /// <param name="role">The role to validate</param>
        /// <returns>True if the role is valid, false otherwise</returns>
        public static bool IsValidRole(string role)
        {
            return role == Administrator || role == Pharmacist;
        }
    }
}
