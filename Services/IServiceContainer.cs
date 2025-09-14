using Pharmacy_Management_Sysytem.BusinessLogic;
using Pharmacy_Management_Sysytem.DataAccess;

namespace Pharmacy_Management_Sysytem.Services
{
    /// <summary>
    /// Interface for service container providing dependency injection
    /// </summary>
    public interface IServiceContainer
    {
        /// <summary>
        /// Gets the user service
        /// </summary>
        IUserService UserService { get; }

        /// <summary>
        /// Gets the medicine service
        /// </summary>
        IMedicineService MedicineService { get; }

        /// <summary>
        /// Gets the user repository
        /// </summary>
        IUserRepository UserRepository { get; }

        /// <summary>
        /// Gets the medicine repository
        /// </summary>
        IMedicineRepository MedicineRepository { get; }

        /// <summary>
        /// Gets the database connection
        /// </summary>
        IDatabaseConnection DatabaseConnection { get; }
    }
}
