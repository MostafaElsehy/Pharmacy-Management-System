using System.Collections.Generic;
using Pharmacy_Management_Sysytem.Common;
using Pharmacy_Management_Sysytem.Models;

namespace Pharmacy_Management_Sysytem.DataAccess
{
    /// <summary>
    /// Repository interface for Medicine data access operations
    /// </summary>
    public interface IMedicineRepository : IRepository<Medicine>
    {
        /// <summary>
        /// Gets a medicine by its medicine ID
        /// </summary>
        /// <param name="medicineId">The medicine ID</param>
        /// <returns>Result containing the medicine</returns>
        Result<Medicine> GetByMedicineId(string medicineId);

        /// <summary>
        /// Gets medicines by name (supports partial matching)
        /// </summary>
        /// <param name="medicineName">The medicine name or partial name</param>
        /// <returns>Result containing list of medicines</returns>
        Result<List<Medicine>> GetByName(string medicineName);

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
        /// Gets medicines with low stock (quantity below threshold)
        /// </summary>
        /// <param name="threshold">The stock threshold</param>
        /// <returns>Result containing list of medicines with low stock</returns>
        Result<List<Medicine>> GetLowStockMedicines(int threshold = 10);

        /// <summary>
        /// Updates medicine quantity after a sale
        /// </summary>
        /// <param name="medicineId">The medicine ID</param>
        /// <param name="quantitySold">The quantity sold</param>
        /// <returns>Result indicating success or failure</returns>
        Result UpdateStock(string medicineId, int quantitySold);

        /// <summary>
        /// Checks if a medicine ID already exists
        /// </summary>
        /// <param name="medicineId">The medicine ID to check</param>
        /// <returns>True if medicine ID exists, false otherwise</returns>
        bool MedicineIdExists(string medicineId);

        /// <summary>
        /// Gets the total count of valid medicines
        /// </summary>
        /// <returns>Number of valid medicines</returns>
        int GetValidMedicineCount();

        /// <summary>
        /// Gets the total count of expired medicines
        /// </summary>
        /// <returns>Number of expired medicines</returns>
        int GetExpiredMedicineCount();
    }
}
