using Microsoft.AspNetCore.Identity;

namespace StudentMarket.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }

        public int FacultyId { get; set; }
        public Faculty Faculty { get; set; }

        public ICollection<Item> ItemsForSale { get; set; }
        public ICollection<Message> MessagesSent { get; set; }
        public ICollection<Message> MessagesReceived { get; set; }
    }
}
