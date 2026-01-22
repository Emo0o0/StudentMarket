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
    public class EditModel : PageModel
    {

        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public EditModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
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

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            Item = await _context.Items
                .Include(i => i.ItemTags)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (Item == null) return NotFound();

            var currentUser = await _userManager.GetUserAsync(User);
            if(Item.SellerId != currentUser.Id && !User.IsInRole("Admin"))
                return Forbid();

            AvailableTags = await _context.Tags.ToListAsync();
            CategoryOptions = new SelectList(_context.Categories, "Id", "Name");

            SelectedTagIds = Item.ItemTags.Select(it => it.TagId).ToList();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            ModelState.Remove("Item.Seller");
            ModelState.Remove("Item.Category");
            ModelState.Remove("Item.SellerId");
            ModelState.Remove("Item.ItemTags"); 
            ModelState.Remove("Item.CreatedOn");
            ModelState.Remove("SelectedTagIds");
            if (!ModelState.IsValid)
            {
                AvailableTags = await _context.Tags.ToListAsync();
                CategoryOptions = new SelectList(_context.Categories, "Id", "Name");
                return Page();
            }

            var itemToUpdate = await _context.Items
                .Include(i => i.ItemTags)
                .FirstOrDefaultAsync(m => m.Id == Item.Id);

            if (itemToUpdate == null) return NotFound();

            var currentUser = await _userManager.GetUserAsync(User);
            if (itemToUpdate.SellerId != currentUser.Id && !User.IsInRole("Admin")) 
                return Forbid();

            itemToUpdate.Title = Item.Title;
            itemToUpdate.Description = Item.Description;
            itemToUpdate.Price = Item.Price;
            itemToUpdate.CategoryId = Item.CategoryId;

            _context.ItemTags.RemoveRange(itemToUpdate.ItemTags);

            if (SelectedTagIds != null)
                foreach (var tagId in SelectedTagIds)
                    _context.ItemTags.Add(new ItemTag { ItemId = itemToUpdate.Id, TagId = tagId });

            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
