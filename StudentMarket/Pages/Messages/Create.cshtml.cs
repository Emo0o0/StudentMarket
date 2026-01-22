using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentMarket.Data;
using StudentMarket.Models;

namespace StudentMarket.Pages.Messages
{
    [Authorize]
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CreateModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [BindProperty]
        public Message Message { get; set; }
        public string ReceiverName { get; set; }

        [BindProperty]
        public int? ItemId { get; set; }

        public async Task<IActionResult> OnGetAsync(string receiverId, int? itemId)
        {
            if (string.IsNullOrEmpty(receiverId)) return NotFound();

            var receiver = await _userManager.FindByIdAsync(receiverId);
            if (receiver == null) return NotFound();

            ReceiverName = receiver.FullName;
            ItemId = itemId;

            Message = new Message { ReceiverId = receiverId };
            
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            ModelState.Remove("Message.Sender");
            ModelState.Remove("Message.Receiver");
            ModelState.Remove("Message.SenderId");

            if (!ModelState.IsValid) return Page();

            var user = await _userManager.GetUserAsync(User);

            Message.SenderId = user.Id;
            Message.SentAt = DateTime.UtcNow;

            _context.Messages.Add(Message);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Message sent successfully!";

            if (ItemId.HasValue)
                return RedirectToPage("/Items/Details", new { id = ItemId });
            else
                return RedirectToPage("./Index");
        }
    }
}
