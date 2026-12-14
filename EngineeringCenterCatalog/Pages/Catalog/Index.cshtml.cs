using EngineeringCenterCatalog.Data;
using EngineeringCenterCatalog.Models;
using EngineeringCenterCatalog.Services;
using EngineeringCenterCatalog.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EngineeringCenterCatalog.Pages.Catalog
{
    public class IndexModel : PageModel
    {
        private const int PageSize = 9;

        private readonly CatalogContext _context;
        private readonly SelectListService _lists;

        public IndexModel(CatalogContext context, SelectListService lists)
        {
            _context = context;
            _lists = lists;
        }

        [BindProperty(SupportsGet = true)]
        public string? SearchString { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? DocumentTypeId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? TopicId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? Year { get; set; }

        [BindProperty(SupportsGet = true)]
        public int PageNumber { get; set; } = 1;

        public List<Publication> Publications { get; set; } = new();
        public SelectList DocumentTypes { get; set; } = default!;
        public SelectList Topics { get; set; } = default!;
        public SelectList Years { get; set; } = default!;
        public PagerViewModel Pager { get; set; } = new();
        public int TotalCount { get; set; }

        public async Task OnGetAsync()
        {
            DocumentTypes = await _lists.DocumentTypesAsync();
            Topics = await _lists.TopicsAsync();

            var visible = _context.Publications.AsNoTracking().Where(p => p.IsPublished && !p.IsArchived);

            var years = await visible
                .Where(p => p.Year != null)
                .Select(p => p.Year!.Value)
                .Distinct()
                .OrderByDescending(y => y)
                .ToListAsync();
            Years = new SelectList(years);

            var query = visible;

            if (!string.IsNullOrWhiteSpace(SearchString))
            {
                var text = SearchString.Trim();
                query = query.Where(p =>
                    p.Title.Contains(text)
                    || (p.Authors != null && p.Authors.Contains(text))
                    || (p.Keywords != null && p.Keywords.Contains(text))
                    || (p.ISBN != null && p.ISBN.Contains(text))
                    || (p.DOI != null && p.DOI.Contains(text)));
            }

            if (DocumentTypeId != null)
            {
                query = query.Where(p => p.DocumentTypeId == DocumentTypeId);
            }

            if (TopicId != null)
            {
                query = query.Where(p => p.TopicId == TopicId);
            }

            if (Year != null)
            {
                query = query.Where(p => p.Year == Year);
            }

            TotalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(TotalCount / (double)PageSize);

            if (PageNumber > totalPages)
            {
                PageNumber = totalPages;
            }
            if (PageNumber < 1)
            {
                PageNumber = 1;
            }

            Publications = await query
                .Include(p => p.DocumentType)
                .Include(p => p.Topic)
                .Include(p => p.Copies)
                .OrderByDescending(p => p.Year)
                .ThenBy(p => p.Title)
                .Skip((PageNumber - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            var values = new Dictionary<string, string>();
            if (!string.IsNullOrWhiteSpace(SearchString)) values["SearchString"] = SearchString.Trim();
            if (DocumentTypeId != null) values["DocumentTypeId"] = DocumentTypeId.Value.ToString();
            if (TopicId != null) values["TopicId"] = TopicId.Value.ToString();
            if (Year != null) values["Year"] = Year.Value.ToString();

            Pager = new PagerViewModel
            {
                PageName = "/Catalog/Index",
                PageNumber = PageNumber,
                TotalPages = totalPages,
                Values = values
            };
        }
    }
}
