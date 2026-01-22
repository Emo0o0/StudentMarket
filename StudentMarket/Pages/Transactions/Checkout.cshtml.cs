using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StudentMarket.Data;
using StudentMarket.Models;
using System.ComponentModel.DataAnnotations;

namespace StudentMarket.Pages.Transactions
{
    [Authorize]
    public class CheckoutModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CheckoutModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public Item Item { get; set; }

        public class InputModel
        {
            [Required]
            public string ShippingAddress { get; set; }
            [Required]
            public string CardNumber { get; set; }
            [Required]
            public string CardHolder { get; set; }
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Item = await _context.Items.Include(i => i.Seller).FirstOrDefaultAsync(i => i.Id == id);

            if (Item == null || Item.IsSold) return NotFound();

            var user = await _userManager.GetUserAsync(User);
            if (Item.SellerId == user.Id) return RedirectToPage("/Items/Details", new { id });

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var item = await _context.Items.FindAsync(id);

            if (item == null || item.IsSold) return NotFound();

            if (!ModelState.IsValid)
            {
                Item = item;
                return Page();
            }

            var transaction = new Transaction
            {
                ItemId = item.Id,
                BuyerId = user.Id,
                SellerId = item.SellerId,
                Amount = item.Price,
                TransactionDate = DateTime.UtcNow,
                PaymentMethod = "Credit Card",
                ShippingAddress = Input.ShippingAddress
            };

            _context.Transactions.Add(transaction);

            item.IsSold = true;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Purchase successful! You bought " + item.Title;
            return RedirectToPage("/Items/Index");
        }
    }
}