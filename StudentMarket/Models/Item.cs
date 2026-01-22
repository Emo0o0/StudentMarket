using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentMarket.Models
{
    public class Item
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        public string Description { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
        public bool IsSold { get; set; } = false;

        public string SellerId { get; set; }
        public ApplicationUser Seller { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; }

        public ICollection<ItemTag> ItemTags { get; set; }
    }
}
