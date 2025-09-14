using System;

namespace Pharmacy_Management_Sysytem.Models
{
    /// <summary>
    /// Represents a medicine in the pharmacy management system
    /// </summary>
    public class Medicine
    {
        /// <summary>
        /// Gets or sets the unique identifier for the medicine
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the medicine ID (business identifier)
        /// </summary>
        public string MedicineId { get; set; }

        /// <summary>
        /// Gets or sets the name of the medicine
        /// </summary>
        public string MedicineName { get; set; }

        /// <summary>
        /// Gets or sets the medicine number/batch number
        /// </summary>
        public string MedicineNumber { get; set; }

        /// <summary>
        /// Gets or sets the date when the medicine was manufactured
        /// </summary>
        public DateTime ManufactureDate { get; set; }

        /// <summary>
        /// Gets or sets the expiration date of the medicine
        /// </summary>
        public DateTime ExpirationDate { get; set; }

        /// <summary>
        /// Gets or sets the quantity of medicine in stock
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Gets or sets the price per unit of the medicine
        /// </summary>
        public decimal PricePerUnit { get; set; }

        /// <summary>
        /// Gets or sets the date when the medicine was added to the system
        /// </summary>
        public DateTime AddedDate { get; set; }

        /// <summary>
        /// Gets or sets whether the medicine is active in the system
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Gets a value indicating whether the medicine is expired
        /// </summary>
        public bool IsExpired => ExpirationDate < DateTime.Now;

        /// <summary>
        /// Gets a value indicating whether the medicine is valid (not expired)
        /// </summary>
        public bool IsValid => !IsExpired;

        /// <summary>
        /// Gets the total value of the medicine stock
        /// </summary>
        public decimal TotalValue => Quantity * PricePerUnit;

        /// <summary>
        /// Initializes a new instance of the Medicine class
        /// </summary>
        public Medicine()
        {
            AddedDate = DateTime.Now;
            IsActive = true;
        }

        /// <summary>
        /// Initializes a new instance of the Medicine class with specified parameters
        /// </summary>
        /// <param name="medicineId">The medicine ID</param>
        /// <param name="medicineName">The medicine name</param>
        /// <param name="medicineNumber">The medicine number</param>
        /// <param name="manufactureDate">The manufacture date</param>
        /// <param name="expirationDate">The expiration date</param>
        /// <param name="quantity">The quantity</param>
        /// <param name="pricePerUnit">The price per unit</param>
        public Medicine(string medicineId, string medicineName, string medicineNumber, 
                       DateTime manufactureDate, DateTime expirationDate, int quantity, decimal pricePerUnit)
        {
            MedicineId = medicineId;
            MedicineName = medicineName;
            MedicineNumber = medicineNumber;
            ManufactureDate = manufactureDate;
            ExpirationDate = expirationDate;
            Quantity = quantity;
            PricePerUnit = pricePerUnit;
            AddedDate = DateTime.Now;
            IsActive = true;
        }
    }
}
