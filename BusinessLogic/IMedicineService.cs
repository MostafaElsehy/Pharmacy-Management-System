using System.Collections.Generic;
using Pharmacy_Management_Sysytem.Common;
using Pharmacy_Management_Sysytem.Models;

namespace Pharmacy_Management_Sysytem.BusinessLogic
{
    /// <summary>
    /// Service interface for Medicine business logic operations
    /// </summary>
    public interface IMedicineService
    {
        /// <summary>
        /// Creates a new medicine
        /// </summary>
        /// <param name="medicine">The medicine to create</param>
        /// <returns>Result indicating success or failure</returns>
        Result CreateMedicine(Medicine medicine);

        /// <summary>
        /// Updates an existing medicine
        /// </summary>
        /// <param name="medicine">The medicine to update</param>
        /// <returns>Result indicating success or failure</returns>
        Result UpdateMedicine(Medicine medicine);

        /// <summary>
        /// Deletes a medicine by ID
        /// </summary>
        /// <param name="medicineId">The medicine ID to delete</param>
        /// <returns>Result indicating success or failure</returns>
        Result DeleteMedicine(int medicineId);

        /// <summary>
        /// Gets all medicines
        /// </summary>
        /// <returns>Result containing list of medicines</returns>
        Result<List<Medicine>> GetAllMedicines();

        /// <summary>
        /// Gets a medicine by ID
        /// </summary>
        /// <param name="medicineId">The medicine ID</param>
        /// <returns>Result containing the medicine</returns>
        Result<Medicine> GetMedicineById(int medicineId);

        /// <summary>
        /// Gets a medicine by its medicine ID
        /// </summary>
        /// <param name="medicineId">The medicine ID</param>
        /// <returns>Result containing the medicine</returns>
        Result<Medicine> GetMedicineByMedicineId(string medicineId);

        /// <summary>
        /// Gets medicines by name (supports partial matching)
        /// </summary>
        /// <param name="medicineName">The medicine name or partial name</param>
        /// <returns>Result containing list of medicines</returns>
        Result<List<Medicine>> GetMedicinesByName(string medicineName);

        /// <summary>
        /// Gets all valid (non-expired) medicines
        /// </summary>
        /// <returns>Result containing list of valid medicines</returns>
        Result<List<Medicine>> GetValidMedicines();

        /// <summary>
        /// Gets all expired medicines
        /// </summary>
        /// <returns>Result containing list of expired medicines</returns>
        Result<List<Medicine>> GetExpiredMedicines();

        /// <summary>
        /// Gets medicines with low stock
        /// </summary>
        /// <param name="threshold">The stock threshold (default: 10)</param>
        /// <returns>Result containing list of medicines with low stock</returns>
        Result<List<Medicine>> GetLowStockMedicines(int threshold = 10);

        /// <summary>
        /// Processes a medicine sale and updates stock
        /// </summary>
        /// <param name="medicineId">The medicine ID</param>
        /// <param name="quantity">The quantity to sell</param>
        /// <returns>Result indicating success or failure</returns>
        Result ProcessSale(string medicineId, int quantity);

        /// <summary>
        /// Gets medicine statistics
        /// </summary>
        /// <returns>Result containing medicine statistics</returns>
        Result<MedicineStatistics> GetMedicineStatistics();

        /// <summary>
        /// Validates medicine data
        /// </summary>
        /// <param name="medicine">The medicine to validate</param>
        /// <returns>Result indicating validation success or failure</returns>
        Result ValidateMedicine(Medicine medicine);
    }

    /// <summary>
    /// Represents medicine statistics
    /// </summary>
    public class MedicineStatistics
    {
        /// <summary>
        /// Gets or sets the total number of medicines
        /// </summary>
        public int TotalMedicines { get; set; }

        /// <summary>
        /// Gets or sets the number of valid medicines
        /// </summary>
        public int ValidMedicines { get; set; }

        /// <summary>
        /// Gets or sets the number of expired medicines
        /// </summary>
        public int ExpiredMedicines { get; set; }

        /// <summary>
        /// Gets or sets the number of low stock medicines
        /// </summary>
        public int LowStockMedicines { get; set; }

        /// <summary>
        /// Gets or sets the total value of all medicines
        /// </summary>
        public decimal TotalValue { get; set; }
    }
}
