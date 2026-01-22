using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StudentMarket.Data;
using StudentMarket.Models;

namespace StudentMarket.Pages.Messages
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public IndexModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IList<Message> ReceivedMessages { get; set; }
        public IList<Message> SentMessages { get; set; }
        public async Task OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);

            ReceivedMessages = await _context.Messages
                .Include(m => m.Sender)
                .Where(m => m.ReceiverId == user.Id)
                .OrderByDescending(m => m.SentAt)
                .ToListAsync();

            SentMessages = await _context.Messages
                .Include(m => m.Receiver)
                .Where(m => m.SenderId == user.Id)
                .OrderByDescending(m => m.SentAt)
                .ToListAsync();
        }
    }
}
