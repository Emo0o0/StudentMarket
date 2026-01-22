using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StudentMarket.Data;
using StudentMarket.Models;

namespace StudentMarket.Pages.Admin
{
    [Authorize(Roles = "Admin")]
    public class UsersModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public UsersModel(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public IList<ApplicationUser> Users { get; set; }

        public async Task OnGetAsync()
        {
            Users = await _context.Users
                .Include(u => u.Faculty)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostDeleteAsync(string id)
        {
            if (id == null) return NotFound();

            var userToDelete = await _userManager.FindByIdAsync(id);

            if (userToDelete != null)
            {
                if (User.Identity.Name == userToDelete.UserName)
                {
                    TempData["Error"] = "You cannot delete your own admin account.";
                    return RedirectToPage();
                }


                var userItems = _context.Items.Where(i => i.SellerId == id);
                _context.Items.RemoveRange(userItems);

                var sentMessages = _context.Messages.Where(m => m.SenderId == id);
                _context.Messages.RemoveRange(sentMessages);

                var receivedMessages = _context.Messages.Where(m => m.ReceiverId == id);
                _context.Messages.RemoveRange(receivedMessages);

                await _context.SaveChangesAsync();


                var result = await _userManager.DeleteAsync(userToDelete);

                if (result.Succeeded)
                {
                    TempData["Success"] = "User and all their data deleted successfully.";
                }
                else
                {
                    TempData["Error"] = "Error deleting user: " + string.Join(", ", result.Errors.Select(e => e.Description));
                }
            }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostToggleAdminAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            if (await _userManager.IsInRoleAsync(user, "Admin"))
            {
                await _userManager.RemoveFromRoleAsync(user, "Admin");
                TempData["Success"] = "User demoted.";
            }
            else
            {
                await _userManager.AddToRoleAsync(user, "Admin");
                TempData["Success"] = "User promoted to Admin.";
            }
            return RedirectToPage();
        }
    }
}