using EngineeringCenterCatalog.Data;
using EngineeringCenterCatalog.Models;
using EngineeringCenterCatalog.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EngineeringCenterCatalog.Pages.Editor.Publications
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
        public string Status { get; set; } = "active";

        [BindProperty(SupportsGet = true)]
        public int PageNumber { get; set; } = 1;

        public List<Publication> Publications { get; set; } = new();
        public PagerViewModel Pager { get; set; } = new();
        public int TotalCount { get; set; }

        public async Task OnGetAsync()
        {
            var query = _context.Publications.AsNoTracking().AsQueryable();

            if (Status == "archived")
            {
                query = query.Where(p => p.IsArchived);
            }
            else if (Status != "all")
            {
                query = query.Where(p => !p.IsArchived);
            }

            if (!string.IsNullOrWhiteSpace(SearchString))
            {
                var text = SearchString.Trim();
                query = query.Where(p =>
                    p.Title.Contains(text)
                    || (p.Authors != null && p.Authors.Contains(text))
                    || (p.SourceKey != null && p.SourceKey.Contains(text))
                    || (p.ISBN != null && p.ISBN.Contains(text))
                    || (p.DOI != null && p.DOI.Contains(text)));
            }

            TotalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(TotalCount / (double)PageSize);
            if (PageNumber > totalPages) PageNumber = totalPages;
            if (PageNumber < 1) PageNumber = 1;

            Publications = await query
                .Include(p => p.DocumentType)
                .Include(p => p.Copies)
                .OrderByDescending(p => p.Id)
                .Skip((PageNumber - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            var values = new Dictionary<string, string> { ["Status"] = Status };
            if (!string.IsNullOrWhiteSpace(SearchString)) values["SearchString"] = SearchString.Trim();

            Pager = new PagerViewModel
            {
                PageName = "/Editor/Publications/Index",
                PageNumber = PageNumber,
                TotalPages = totalPages,
                Values = values
            };
        }
    }
}
