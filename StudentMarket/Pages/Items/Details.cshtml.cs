using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StudentMarket.Data;
using StudentMarket.Models;

namespace StudentMarket.Pages.Items
{
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DetailsModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public Item Item { get; set; }
        public bool IsBuyer { get; set; } = false;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            Item = await _context.Items
                .Include(i => i.Category)
                .Include(i => i.Seller)
                .Include(i => i.ItemTags)
                .ThenInclude(it => it.Tag)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (Item == null) return NotFound();

            if (User.Identity.IsAuthenticated && Item.IsSold)
            {
                var currentUser = await _userManager.GetUserAsync(User);
                var transaction = await _context.Transactions
                    .FirstOrDefaultAsync(t => t.ItemId == Item.Id && t.BuyerId == currentUser.Id);

                if (transaction != null)
                {
                    IsBuyer = true;
                }
            }

            return Page();
        }
    }
}
