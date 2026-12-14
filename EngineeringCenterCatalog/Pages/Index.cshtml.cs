using EngineeringCenterCatalog.Data;
using EngineeringCenterCatalog.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EngineeringCenterCatalog.Pages
{
    public class IndexModel : PageModel
    {
        private readonly CatalogContext _context;

        public IndexModel(CatalogContext context)
        {
            _context = context;
        }

        public int PublicationCount { get; set; }
        public int CopyCount { get; set; }
        public int RoomCount { get; set; }
        public List<Publication> Latest { get; set; } = new();

        public async Task OnGetAsync()
        {
            var visible = _context.Publications.Where(p => p.IsPublished && !p.IsArchived);

            PublicationCount = await visible.CountAsync();
            CopyCount = await _context.Copies.CountAsync(c => c.Status == CopyStatus.InStock && c.Publication!.IsPublished && !c.Publication.IsArchived);
            RoomCount = await _context.Rooms.CountAsync(r => r.IsPublic);

            Latest = await visible
                .AsNoTracking()
                .Include(p => p.DocumentType)
                .Include(p => p.Topic)
                .Include(p => p.Copies)
                .OrderByDescending(p => p.Id)
                .Take(4)
                .ToListAsync();
        }
    }
}
