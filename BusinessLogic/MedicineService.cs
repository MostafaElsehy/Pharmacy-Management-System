using System;
using System.Collections.Generic;
using System.Linq;
using Pharmacy_Management_Sysytem.Common;
using Pharmacy_Management_Sysytem.DataAccess;
using Pharmacy_Management_Sysytem.Models;

namespace Pharmacy_Management_Sysytem.BusinessLogic
{
    /// <summary>
    /// Service for Medicine business logic operations
    /// </summary>
    public class MedicineService : IMedicineService
    {
        private readonly IMedicineRepository _medicineRepository;

        /// <summary>
        /// Initializes a new instance of the MedicineService class
        /// </summary>
        /// <param name="medicineRepository">The medicine repository</param>
        public MedicineService(IMedicineRepository medicineRepository)
        {
            _medicineRepository = medicineRepository ?? throw new ArgumentNullException(nameof(medicineRepository));
        }

        /// <summary>
        /// Creates a new medicine
        /// </summary>
        /// <param name="medicine">The medicine to create</param>
        /// <returns>Result indicating success or failure</returns>
        public Result CreateMedicine(Medicine medicine)
        {
            try
            {
                var validationResult = ValidateMedicine(medicine);
                if (!validationResult.IsSuccess)
                {
                    return validationResult;
                }

                return _medicineRepository.Add(medicine);
            }
            catch (Exception ex)
            {
                return Result.Failure("Error creating medicine", ex.Message);
            }
        }

        /// <summary>
        /// Updates an existing medicine
        /// </summary>
        /// <param name="medicine">The medicine to update</param>
        /// <returns>Result indicating success or failure</returns>
        public Result UpdateMedicine(Medicine medicine)
        {
            try
            {
                var validationResult = ValidateMedicine(medicine);
                if (!validationResult.IsSuccess)
                {
                    return validationResult;
                }

                var existingMedicine = _medicineRepository.GetByMedicineId(medicine.MedicineId);
                if (!existingMedicine.IsSuccess)
                {
                    return Result.Failure("Medicine not found");
                }

                return _medicineRepository.Update(medicine);
            }
            catch (Exception ex)
            {
                return Result.Failure("Error updating medicine", ex.Message);
            }
        }

        /// <summary>
        /// Deletes a medicine by ID
        /// </summary>
        /// <param name="medicineId">The medicine ID to delete</param>
        /// <returns>Result indicating success or failure</returns>
        public Result DeleteMedicine(int medicineId)
        {
            try
            {
                if (medicineId <= 0)
                {
                    return Result.Failure("Invalid medicine ID");
                }

                if (!_medicineRepository.Exists(medicineId))
                {
                    return Result.Failure("Medicine not found");
                }

                return _medicineRepository.Delete(medicineId);
            }
            catch (Exception ex)
            {
                return Result.Failure("Error deleting medicine", ex.Message);
            }
        }

        /// <summary>
        /// Gets all medicines
        /// </summary>
        /// <returns>Result containing list of medicines</returns>
        public Result<List<Medicine>> GetAllMedicines()
        {
            try
            {
                return _medicineRepository.GetAll();
            }
            catch (Exception ex)
            {
                return Result<List<Medicine>>.Failure("Error retrieving medicines", ex.Message);
            }
        }

        /// <summary>
        /// Gets a medicine by ID
        /// </summary>
        /// <param name="medicineId">The medicine ID</param>
        /// <returns>Result containing the medicine</returns>
        public Result<Medicine> GetMedicineById(int medicineId)
        {
            try
            {
                if (medicineId <= 0)
                {
                    return Result<Medicine>.Failure("Invalid medicine ID");
                }

                return _medicineRepository.GetById(medicineId);
            }
            catch (Exception ex)
            {
                return Result<Medicine>.Failure("Error retrieving medicine", ex.Message);
            }
        }

        /// <summary>
        /// Gets a medicine by its medicine ID
        /// </summary>
        /// <param name="medicineId">The medicine ID</param>
        /// <returns>Result containing the medicine</returns>
        public Result<Medicine> GetMedicineByMedicineId(string medicineId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(medicineId))
                {
                    return Result<Medicine>.Failure("Medicine ID is required");
                }

                return _medicineRepository.GetByMedicineId(medicineId);
            }
            catch (Exception ex)
            {
                return Result<Medicine>.Failure("Error retrieving medicine", ex.Message);
            }
        }

        /// <summary>
        /// Gets medicines by name (supports partial matching)
        /// </summary>
        /// <param name="medicineName">The medicine name or partial name</param>
        /// <returns>Result containing list of medicines</returns>
        public Result<List<Medicine>> GetMedicinesByName(string medicineName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(medicineName))
                {
                    return Result<List<Medicine>>.Failure("Medicine name is required");
                }

                return _medicineRepository.GetByName(medicineName);
            }
            catch (Exception ex)
            {
                return Result<List<Medicine>>.Failure("Error retrieving medicines by name", ex.Message);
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
                return _medicineRepository.GetValidMedicines();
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
                return _medicineRepository.GetExpiredMedicines();
            }
            catch (Exception ex)
            {
                return Result<List<Medicine>>.Failure("Error retrieving expired medicines", ex.Message);
            }
        }

        /// <summary>
        /// Gets medicines with low stock
        /// </summary>
        /// <param name="threshold">The stock threshold (default: 10)</param>
        /// <returns>Result containing list of medicines with low stock</returns>
        public Result<List<Medicine>> GetLowStockMedicines(int threshold = 10)
        {
            try
            {
                if (threshold < 0)
                {
                    return Result<List<Medicine>>.Failure("Threshold must be non-negative");
                }

                return _medicineRepository.GetLowStockMedicines(threshold);
            }
            catch (Exception ex)
            {
                return Result<List<Medicine>>.Failure("Error retrieving low stock medicines", ex.Message);
            }
        }

        /// <summary>
        /// Processes a medicine sale and updates stock
        /// </summary>
        /// <param name="medicineId">The medicine ID</param>
        /// <param name="quantity">The quantity to sell</param>
        /// <returns>Result indicating success or failure</returns>
        public Result ProcessSale(string medicineId, int quantity)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(medicineId))
                {
                    return Result.Failure("Medicine ID is required");
                }

                if (quantity <= 0)
                {
                    return Result.Failure("Quantity must be greater than zero");
                }

                // Check if medicine exists and has sufficient stock
                var medicineResult = _medicineRepository.GetByMedicineId(medicineId);
                if (!medicineResult.IsSuccess)
                {
                    return Result.Failure("Medicine not found");
                }

                var medicine = medicineResult.Data;
                if (medicine.Quantity < quantity)
                {
                    return Result.Failure($"Insufficient stock. Available: {medicine.Quantity}, Requested: {quantity}");
                }

                if (medicine.IsExpired)
                {
                    return Result.Failure("Cannot sell expired medicine");
                }

                // Update stock
                return _medicineRepository.UpdateStock(medicineId, quantity);
            }
            catch (Exception ex)
            {
                return Result.Failure("Error processing sale", ex.Message);
            }
        }

        /// <summary>
        /// Gets medicine statistics
        /// </summary>
        /// <returns>Result containing medicine statistics</returns>
        public Result<MedicineStatistics> GetMedicineStatistics()
        {
            try
            {
                var allMedicinesResult = _medicineRepository.GetAll();
                if (!allMedicinesResult.IsSuccess)
                {
                    return Result<MedicineStatistics>.Failure("Error retrieving medicine statistics", allMedicinesResult.ErrorMessage);
                }

                var medicines = allMedicinesResult.Data;
                var statistics = new MedicineStatistics
                {
                    TotalMedicines = medicines.Count,
                    ValidMedicines = _medicineRepository.GetValidMedicineCount(),
                    ExpiredMedicines = _medicineRepository.GetExpiredMedicineCount(),
                    LowStockMedicines = _medicineRepository.GetLowStockMedicines(10).Data?.Count ?? 0,
                    TotalValue = medicines.Sum(m => m.TotalValue)
                };

                return Result<MedicineStatistics>.Success(statistics);
            }
            catch (Exception ex)
            {
                return Result<MedicineStatistics>.Failure("Error calculating medicine statistics", ex.Message);
            }
        }

        /// <summary>
        /// Validates medicine data
        /// </summary>
        /// <param name="medicine">The medicine to validate</param>
        /// <returns>Result indicating validation success or failure</returns>
        public Result ValidateMedicine(Medicine medicine)
        {
            if (medicine == null)
            {
                return Result.Failure("Medicine cannot be null");
            }

            if (string.IsNullOrWhiteSpace(medicine.MedicineId))
            {
                return Result.Failure("Medicine ID is required");
            }

            if (string.IsNullOrWhiteSpace(medicine.MedicineName))
            {
                return Result.Failure("Medicine name is required");
            }

            if (string.IsNullOrWhiteSpace(medicine.MedicineNumber))
            {
                return Result.Failure("Medicine number is required");
            }

            if (medicine.ManufactureDate == default(DateTime))
            {
                return Result.Failure("Manufacture date is required");
            }

            if (medicine.ExpirationDate == default(DateTime))
            {
                return Result.Failure("Expiration date is required");
            }

            if (medicine.ExpirationDate <= medicine.ManufactureDate)
            {
                return Result.Failure("Expiration date must be after manufacture date");
            }

            if (medicine.Quantity < 0)
            {
                return Result.Failure("Quantity cannot be negative");
            }

            if (medicine.PricePerUnit < 0)
            {
                return Result.Failure("Price per unit cannot be negative");
            }

            return Result.Success();
        }
    }
}
