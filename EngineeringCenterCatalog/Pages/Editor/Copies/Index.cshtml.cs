using EngineeringCenterCatalog.Data;
using EngineeringCenterCatalog.Models;
using EngineeringCenterCatalog.Services;
using EngineeringCenterCatalog.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EngineeringCenterCatalog.Pages.Editor.Copies
{
    public class IndexModel : PageModel
    {
        private const int PageSize = 20;

        private readonly CatalogContext _context;

        public IndexModel(CatalogContext context)
        {
            _context = context;
        }

        [BindProperty(SupportsGet = true)]
        public string? SearchString { get; set; }

        [BindProperty(SupportsGet = true)]
        public CopyStatus? Status { get; set; }

        [BindProperty(SupportsGet = true)]
        public int PageNumber { get; set; } = 1;

        public List<Copy> Copies { get; set; } = new();
        public List<SelectListItem> StatusItems { get; } = SelectListService.StatusItems();
        public PagerViewModel Pager { get; set; } = new();
        public int TotalCount { get; set; }

        public async Task OnGetAsync()
        {
            var query = _context.Copies.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(SearchString))
            {
                var text = SearchString.Trim();
                query = query.Where(c => c.InventoryNumber.Contains(text) || c.Publication!.Title.Contains(text));
            }

            if (Status != null)
            {
                query = query.Where(c => c.Status == Status);
            }

            TotalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(TotalCount / (double)PageSize);
            if (PageNumber > totalPages) PageNumber = totalPages;
            if (PageNumber < 1) PageNumber = 1;

            Copies = await query
                .Include(c => c.Publication)
                .Include(c => c.Shelf)
                    .ThenInclude(s => s!.Rack)
                    .ThenInclude(r => r!.Room)
                .OrderBy(c => c.InventoryNumber)
                .Skip((PageNumber - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            var values = new Dictionary<string, string>();
            if (!string.IsNullOrWhiteSpace(SearchString)) values["SearchString"] = SearchString.Trim();
            if (Status != null) values["Status"] = Status.Value.ToString();

            Pager = new PagerViewModel
            {
                PageName = "/Editor/Copies/Index",
                PageNumber = PageNumber,
                TotalPages = totalPages,
                Values = values
            };
        }
    }
}
