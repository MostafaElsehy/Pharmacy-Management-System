using System;

namespace Pharmacy_Management_Sysytem.Models
{
    /// <summary>
    /// Represents a purchase transaction in the pharmacy management system
    /// </summary>
    public class Purchase
    {
        /// <summary>
        /// Gets or sets the unique identifier for the purchase
        /// </summary>
        public int PurchaseId { get; set; }

        /// <summary>
        /// Gets or sets the medicine ID associated with this purchase
        /// </summary>
        public string MedicineId { get; set; }

        /// <summary>
        /// Gets or sets the name of the medicine
        /// </summary>
        public string MedicineName { get; set; }

        /// <summary>
        /// Gets or sets the quantity of medicine purchased
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Gets or sets the price per unit at the time of purchase
        /// </summary>
        public decimal PricePerUnit { get; set; }

        /// <summary>
        /// Gets or sets the total price for this purchase
        /// </summary>
        public decimal TotalPrice { get; set; }

        /// <summary>
        /// Gets or sets the date when the purchase was made
        /// </summary>
        public DateTime DateOfBuy { get; set; }

        /// <summary>
        /// Gets or sets whether the purchase has been completed (bought)
        /// </summary>
        public bool IsBought { get; set; }

        /// <summary>
        /// Gets or sets the user ID who made the purchase
        /// </summary>
        public int? UserId { get; set; }

        /// <summary>
        /// Initializes a new instance of the Purchase class
        /// </summary>
        public Purchase()
        {
            DateOfBuy = DateTime.Now;
            IsBought = false;
        }

        /// <summary>
        /// Initializes a new instance of the Purchase class with specified parameters
        /// </summary>
        /// <param name="medicineId">The medicine ID</param>
        /// <param name="medicineName">The medicine name</param>
        /// <param name="quantity">The quantity</param>
        /// <param name="pricePerUnit">The price per unit</param>
        public Purchase(string medicineId, string medicineName, int quantity, decimal pricePerUnit)
        {
            MedicineId = medicineId;
            MedicineName = medicineName;
            Quantity = quantity;
            PricePerUnit = pricePerUnit;
            TotalPrice = quantity * pricePerUnit;
            DateOfBuy = DateTime.Now;
            IsBought = false;
        }
    }
}
