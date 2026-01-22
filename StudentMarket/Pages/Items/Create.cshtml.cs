using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentMarket.Data;
using StudentMarket.Models;

namespace StudentMarket.Pages.Items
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
        public Item Item { get; set; }
        public SelectList CategoryOptions { get; set; }

        [BindProperty]
        public List<int> SelectedTagIds { get; set; } = new List<int>();

        public List<Tag> AvailableTags { get; set; }

        public async Task<IActionResult> OnGet() 
        {
            CategoryOptions = new SelectList(_context.Categories, "Id", "Name");
            AvailableTags = await _context.Tags.ToListAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            ModelState.Remove("Item.Seller");
            ModelState.Remove("Item.Category");
            ModelState.Remove("Item.ItemTags");
            ModelState.Remove("Item.SellerId");
            ModelState.Remove("SelectedTagIds");

            if (!ModelState.IsValid)
            {
                CategoryOptions = new SelectList(_context.Categories, "Id", "Name");
                AvailableTags = await _context.Tags.ToListAsync();
                return Page();
            }

            var user = await _userManager.GetUserAsync(User);
            Item.SellerId = user.Id;
            Item.CreatedOn = DateTime.UtcNow;

            _context.Items.Add(Item);
            await _context.SaveChangesAsync();

            if (SelectedTagIds.Any())
            {
                foreach (var tagId in SelectedTagIds)
                {
                    _context.ItemTags.Add(new ItemTag { ItemId = Item.Id, TagId = tagId });
                }
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
