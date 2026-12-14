using EngineeringCenterCatalog.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EngineeringCenterCatalog.Pages.Editor
{
    public class IndexModel : PageModel
    {
        private readonly CatalogContext _context;

        public IndexModel(CatalogContext context)
        {
            _context = context;
        }

        public int PublicationCount { get; set; }
        public int PublishedCount { get; set; }
        public int ArchivedCount { get; set; }
        public int CopyCount { get; set; }

        public async Task OnGetAsync()
        {
            PublicationCount = await _context.Publications.CountAsync();
            PublishedCount = await _context.Publications.CountAsync(p => p.IsPublished && !p.IsArchived);
            ArchivedCount = await _context.Publications.CountAsync(p => p.IsArchived);
            CopyCount = await _context.Copies.CountAsync();
        }
    }
}
