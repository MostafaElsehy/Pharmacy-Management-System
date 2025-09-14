namespace Pharmacy_Management_Sysytem.Common
{
    /// <summary>
    /// Provides configuration settings for the pharmacy management system
    /// </summary>
    public static class Configuration
    {
        /// <summary>
        /// Gets the database connection string from configuration
        /// </summary>
        public static string ConnectionString
        {
            get
            {
                // For development, using a default connection string
                // In production, this should come from app.config or environment variables
                return "data source=MOSTAFAELSEHY;database=pharmacy;integrated security=True";
            }
        }

        /// <summary>
        /// Gets the default administrator username
        /// </summary>
        public static string DefaultAdminUsername => "Mostafa";

        /// <summary>
        /// Gets the default administrator password
        /// </summary>
        public static string DefaultAdminPassword => "Mostafa";

        /// <summary>
        /// Gets the application name
        /// </summary>
        public static string ApplicationName => "Pharmacy Management System";

        /// <summary>
        /// Gets the application version
        /// </summary>
        public static string ApplicationVersion => "2.0.0";
    }
}
