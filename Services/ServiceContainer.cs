using Pharmacy_Management_Sysytem.BusinessLogic;
using Pharmacy_Management_Sysytem.DataAccess;

namespace Pharmacy_Management_Sysytem.Services
{
    /// <summary>
    /// Service container providing dependency injection for the pharmacy management system
    /// </summary>
    public class ServiceContainer : IServiceContainer
    {
        private readonly IDatabaseConnection _databaseConnection;
        private readonly IUserRepository _userRepository;
        private readonly IMedicineRepository _medicineRepository;
        private readonly IUserService _userService;
        private readonly IMedicineService _medicineService;

        /// <summary>
        /// Initializes a new instance of the ServiceContainer class
        /// </summary>
        public ServiceContainer()
        {
            // Initialize database connection
            _databaseConnection = new DatabaseConnection();

            // Initialize repositories
            _userRepository = new UserRepository(_databaseConnection);
            _medicineRepository = new MedicineRepository(_databaseConnection);

            // Initialize services
            _userService = new UserService(_userRepository);
            _medicineService = new MedicineService(_medicineRepository);
        }

        /// <summary>
        /// Gets the user service
        /// </summary>
        public IUserService UserService => _userService;

        /// <summary>
        /// Gets the medicine service
        /// </summary>
        public IMedicineService MedicineService => _medicineService;

        /// <summary>
        /// Gets the user repository
        /// </summary>
        public IUserRepository UserRepository => _userRepository;

        /// <summary>
        /// Gets the medicine repository
        /// </summary>
        public IMedicineRepository MedicineRepository => _medicineRepository;

        /// <summary>
        /// Gets the database connection
        /// </summary>
        public IDatabaseConnection DatabaseConnection => _databaseConnection;
    }
}
