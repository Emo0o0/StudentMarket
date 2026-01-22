using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentMarket.Models
{
    public class Transaction
    {
        public int Id { get; set; }

        public int ItemId { get; set; }
        public Item Item { get; set; }

        public string BuyerId { get; set; }
        public ApplicationUser Buyer { get; set; }

        public string SellerId { get; set; }
        public ApplicationUser Seller { get; set; }

        public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        // Fake Payment Info (Don't store real CC info in production!)
        public string PaymentMethod { get; set; } // "Card", "Cash"
        public string ShippingAddress { get; set; }
    }
}