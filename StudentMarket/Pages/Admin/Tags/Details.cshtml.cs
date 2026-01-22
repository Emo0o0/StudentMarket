using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StudentMarket.Data;
using StudentMarket.Models;

namespace StudentMarket.Pages.Admin.Tags
{
    [Authorize(Roles = "Admin")]
    public class DetailsModel : PageModel
    {
        private readonly StudentMarket.Data.ApplicationDbContext _context;

        public DetailsModel(StudentMarket.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public Tag Tag { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tag = await _context.Tags.FirstOrDefaultAsync(m => m.Id == id);

            if (tag is not null)
            {
                Tag = tag;

                return Page();
            }

            return NotFound();
        }
    }
}
