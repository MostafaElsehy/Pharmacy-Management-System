using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Pharmacy_Management_Sysytem.Common;
using Pharmacy_Management_Sysytem.Models;

namespace Pharmacy_Management_Sysytem.DataAccess
{
    /// <summary>
    /// Repository for Medicine data access operations
    /// </summary>
    public class MedicineRepository : BaseRepository<Medicine>, IMedicineRepository
    {
        /// <summary>
        /// Initializes a new instance of the MedicineRepository class
        /// </summary>
        /// <param name="databaseConnection">The database connection</param>
        public MedicineRepository(IDatabaseConnection databaseConnection) 
            : base(databaseConnection, "medicine")
        {
        }

        /// <summary>
        /// Maps a DataRow to a Medicine entity
        /// </summary>
        /// <param name="row">The DataRow to map</param>
        /// <returns>The mapped Medicine entity</returns>
        protected override Medicine MapDataRowToEntity(DataRow row)
        {
            return new Medicine
            {
                Id = Convert.ToInt32(row["ID"]),
                MedicineId = row["MedicineID"].ToString(),
                MedicineName = row["MedicineName"].ToString(),
                MedicineNumber = row["MedicineNumber"].ToString(),
                ManufactureDate = Convert.ToDateTime(row["ManufactureDate"]),
                ExpirationDate = Convert.ToDateTime(row["ExpirationDate"]),
                Quantity = Convert.ToInt32(row["Quantity"]),
                PricePerUnit = Convert.ToDecimal(row["PricePerUnit"]),
                AddedDate = DateTime.Now, // Default value since column doesn't exist
                IsActive = true // Default value since column doesn't exist
            };
        }

        /// <summary>
        /// Adds a new medicine
        /// </summary>
        /// <param name="entity">The medicine to add</param>
        /// <returns>Result indicating success or failure</returns>
        public override Result Add(Medicine entity)
        {
            try
            {
                if (MedicineIdExists(entity.MedicineId))
                {
                    return Result.Failure("Medicine ID already exists");
                }

                var query = @"INSERT INTO medicine (MedicineID, MedicineName, MedicineNumber, ManufactureDate, 
                             ExpirationDate, Quantity, PricePerUnit) 
                             VALUES (@MedicineId, @MedicineName, @MedicineNumber, @ManufactureDate, 
                             @ExpirationDate, @Quantity, @PricePerUnit)";
                
                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@MedicineId", entity.MedicineId),
                    new SqlParameter("@MedicineName", entity.MedicineName),
                    new SqlParameter("@MedicineNumber", entity.MedicineNumber),
                    new SqlParameter("@ManufactureDate", entity.ManufactureDate),
                    new SqlParameter("@ExpirationDate", entity.ExpirationDate),
                    new SqlParameter("@Quantity", entity.Quantity),
                    new SqlParameter("@PricePerUnit", entity.PricePerUnit)
                };

                var rowsAffected = ExecuteNonQuery(query, parameters);
                return rowsAffected > 0 ? Result.Success() : Result.Failure("Failed to add medicine");
            }
            catch (Exception ex)
            {
                return Result.Failure("Error adding medicine", ex.Message);
            }
        }

        /// <summary>
        /// Updates an existing medicine
        /// </summary>
        /// <param name="entity">The medicine to update</param>
        /// <returns>Result indicating success or failure</returns>
        public override Result Update(Medicine entity)
        {
            try
            {
                var query = @"UPDATE medicine SET MedicineName = @MedicineName, MedicineNumber = @MedicineNumber, 
                             ManufactureDate = @ManufactureDate, ExpirationDate = @ExpirationDate, 
                             Quantity = @Quantity, PricePerUnit = @PricePerUnit 
                             WHERE MedicineID = @MedicineId";
                
                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@MedicineId", entity.MedicineId),
                    new SqlParameter("@MedicineName", entity.MedicineName),
                    new SqlParameter("@MedicineNumber", entity.MedicineNumber),
                    new SqlParameter("@ManufactureDate", entity.ManufactureDate),
                    new SqlParameter("@ExpirationDate", entity.ExpirationDate),
                    new SqlParameter("@Quantity", entity.Quantity),
                    new SqlParameter("@PricePerUnit", entity.PricePerUnit)
                };

                var rowsAffected = ExecuteNonQuery(query, parameters);
                return rowsAffected > 0 ? Result.Success() : Result.Failure("Failed to update medicine");
            }
            catch (Exception ex)
            {
                return Result.Failure("Error updating medicine", ex.Message);
            }
        }

        /// <summary>
        /// Gets a medicine by its medicine ID
        /// </summary>
        /// <param name="medicineId">The medicine ID</param>
        /// <returns>Result containing the medicine</returns>
        public Result<Medicine> GetByMedicineId(string medicineId)
        {
            try
            {
                var query = "SELECT * FROM medicine WHERE MedicineID = @MedicineId";
                var parameters = new SqlParameter[] { new SqlParameter("@MedicineId", medicineId) };
                var dataTable = ExecuteQuery(query, parameters);

                if (dataTable.Rows.Count == 0)
                {
                    return Result<Medicine>.Failure($"No medicine found with ID {medicineId}");
                }

                var medicine = MapDataRowToEntity(dataTable.Rows[0]);
                return Result<Medicine>.Success(medicine);
            }
            catch (Exception ex)
            {
                return Result<Medicine>.Failure($"Error retrieving medicine with ID {medicineId}", ex.Message);
            }
        }

        /// <summary>
        /// Gets medicines by name (supports partial matching)
        /// </summary>
        /// <param name="medicineName">The medicine name or partial name</param>
        /// <returns>Result containing list of medicines</returns>
        public Result<List<Medicine>> GetByName(string medicineName)
        {
            try
            {
                var query = "SELECT * FROM medicine WHERE MedicineName LIKE @MedicineName";
                var parameters = new SqlParameter[] { new SqlParameter("@MedicineName", $"{medicineName}%") };
                var dataTable = ExecuteQuery(query, parameters);
                var medicines = dataTable.Rows.Cast<DataRow>().Select(MapDataRowToEntity).ToList();
                return Result<List<Medicine>>.Success(medicines);
            }
            catch (Exception ex)
            {
                return Result<List<Medicine>>.Failure($"Error retrieving medicines with name {medicineName}", ex.Message);
            }
        }

        /// <summary>
        /// Gets all valid (non-expired) medicines
        /// </summary>
        /// <returns>Result containing list of valid medicines</returns>
        public Result<List<Medicine>> GetValidMedicines()
        {
            try
            {
                var query = "SELECT * FROM medicine WHERE ExpirationDate > GETDATE()";
                var dataTable = ExecuteQuery(query);
                var medicines = dataTable.Rows.Cast<DataRow>().Select(MapDataRowToEntity).ToList();
                return Result<List<Medicine>>.Success(medicines);
            }
            catch (Exception ex)
            {
                return Result<List<Medicine>>.Failure("Error retrieving valid medicines", ex.Message);
            }
        }

        /// <summary>
        /// Gets all expired medicines
        /// </summary>
        /// <returns>Result containing list of expired medicines</returns>
        public Result<List<Medicine>> GetExpiredMedicines()
        {
            try
            {
                var query = "SELECT * FROM medicine WHERE ExpirationDate <= GETDATE()";
                var dataTable = ExecuteQuery(query);
                var medicines = dataTable.Rows.Cast<DataRow>().Select(MapDataRowToEntity).ToList();
                return Result<List<Medicine>>.Success(medicines);
            }
            catch (Exception ex)
            {
                return Result<List<Medicine>>.Failure("Error retrieving expired medicines", ex.Message);
            }
        }

        /// <summary>
        /// Gets medicines with low stock (quantity below threshold)
        /// </summary>
        /// <param name="threshold">The stock threshold</param>
        /// <returns>Result containing list of medicines with low stock</returns>
        public Result<List<Medicine>> GetLowStockMedicines(int threshold = 10)
        {
            try
            {
                var query = "SELECT * FROM medicine WHERE Quantity <= @Threshold";
                var parameters = new SqlParameter[] { new SqlParameter("@Threshold", threshold) };
                var dataTable = ExecuteQuery(query, parameters);
                var medicines = dataTable.Rows.Cast<DataRow>().Select(MapDataRowToEntity).ToList();
                return Result<List<Medicine>>.Success(medicines);
            }
            catch (Exception ex)
            {
                return Result<List<Medicine>>.Failure("Error retrieving low stock medicines", ex.Message);
            }
        }

        /// <summary>
        /// Updates medicine quantity after a sale
        /// </summary>
        /// <param name="medicineId">The medicine ID</param>
        /// <param name="quantitySold">The quantity sold</param>
        /// <returns>Result indicating success or failure</returns>
        public Result UpdateStock(string medicineId, int quantitySold)
        {
            try
            {
                var query = "UPDATE medicine SET Quantity = Quantity - @QuantitySold WHERE MedicineID = @MedicineId AND Quantity >= @QuantitySold";
                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@MedicineId", medicineId),
                    new SqlParameter("@QuantitySold", quantitySold)
                };

                var rowsAffected = ExecuteNonQuery(query, parameters);
                return rowsAffected > 0 ? Result.Success() : Result.Failure("Insufficient stock or medicine not found");
            }
            catch (Exception ex)
            {
                return Result.Failure("Error updating medicine stock", ex.Message);
            }
        }

        /// <summary>
        /// Checks if a medicine ID already exists
        /// </summary>
        /// <param name="medicineId">The medicine ID to check</param>
        /// <returns>True if medicine ID exists, false otherwise</returns>
        public bool MedicineIdExists(string medicineId)
        {
            try
            {
                var query = "SELECT COUNT(1) FROM medicine WHERE MedicineID = @MedicineId";
                var parameters = new SqlParameter[] { new SqlParameter("@MedicineId", medicineId) };
                var result = ExecuteScalar(query, parameters);
                return Convert.ToInt32(result) > 0;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Gets the total count of valid medicines
        /// </summary>
        /// <returns>Number of valid medicines</returns>
        public int GetValidMedicineCount()
        {
            try
            {
                var query = "SELECT COUNT(1) FROM medicine WHERE ExpirationDate > GETDATE()";
                var result = ExecuteScalar(query);
                return Convert.ToInt32(result);
            }
            catch
            {
                return 0;
            }
        }

        /// <summary>
        /// Gets the total count of expired medicines
        /// </summary>
        /// <returns>Number of expired medicines</returns>
        public int GetExpiredMedicineCount()
        {
            try
            {
                var query = "SELECT COUNT(1) FROM medicine WHERE ExpirationDate <= GETDATE()";
                var result = ExecuteScalar(query);
                return Convert.ToInt32(result);
            }
            catch
            {
                return 0;
            }
        }
    }
}
