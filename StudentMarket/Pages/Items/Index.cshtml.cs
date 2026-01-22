using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentMarket.Data;
using StudentMarket.Models;

namespace StudentMarket.Pages.Items
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Item> Items { get; set; }

        [BindProperty(SupportsGet = true)]
        public string SearchString { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? CategoryId { get; set; }

        [BindProperty(SupportsGet = true)]
        public List<int> FilterTagIds { get; set; } = new List<int>();
        public List<Tag> AllTags { get; set; }

        public SelectList Tags { get; set; }

        [BindProperty(SupportsGet = true)]
        public string SortOrder { get; set; }

        public SelectList Categories { get; set; }

        public async Task OnGetAsync()
        {
            var itemsQuery = _context.Items
                .Include(i => i.Category)
                .Include(i => i.Seller)
                .Include(i => i.ItemTags)
                    .ThenInclude(it => it.Tag)
                .AsQueryable();

            if (!string.IsNullOrEmpty(SearchString))
            {
                itemsQuery = itemsQuery.Where(s =>
                s.Title.Contains(SearchString) ||
                s.Description.Contains(SearchString));
            }

            if (CategoryId.HasValue)
            {
                itemsQuery = itemsQuery.Where(x => x.CategoryId == CategoryId);
            }

            if (FilterTagIds != null && FilterTagIds.Any())
                itemsQuery = itemsQuery
                    .Where(i => i.ItemTags.Any(it => FilterTagIds.Contains(it.TagId)));

            switch (SortOrder)
            {
                case "price_asc":
                    itemsQuery = itemsQuery.OrderBy(s => s.Price);
                    break;
                case "price_desc":
                    itemsQuery = itemsQuery.OrderByDescending(s => s.Price);
                    break;
                case "date_asc":
                    itemsQuery = itemsQuery.OrderBy(s => s.CreatedOn);
                    break;
                default:
                    itemsQuery = itemsQuery.OrderByDescending(s => s.CreatedOn);
                    break;
            }

            Items = await itemsQuery.ToListAsync();

            Categories = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name");
            AllTags = await _context.Tags.ToListAsync();

        }
    }
}
