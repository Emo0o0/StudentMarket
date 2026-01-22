using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StudentMarket.Data;
using StudentMarket.Models;

namespace StudentMarket.Pages.Items
{
    [Authorize]
    public class DeleteModel : PageModel
    {

        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DeleteModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [BindProperty]
        public Item Item { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            Item = await _context.Items
                .Include(i => i.Category)
                .Include(i => i.Seller)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (Item == null) return NotFound();

            var currentUser = await _userManager.GetUserAsync(User);
            if (Item.SellerId != currentUser.Id && !User.IsInRole("Admin")) return Forbid();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null) return NotFound();

            var item = await _context.Items.FindAsync(id);

            if (item != null)
            {
                var currentUser = await _userManager.GetUserAsync(User);
                if (item.SellerId != currentUser.Id && !User.IsInRole("Admin")) return Forbid();

                _context.Items.Remove(item);
                await _context.SaveChangesAsync();
            }
            return RedirectToPage("./Index");
        }
    }
}
