using EngineeringCenterCatalog.Data;
using EngineeringCenterCatalog.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EngineeringCenterCatalog.Pages.Editor.Publications
{
    public class DetailsModel : PageModel
    {
        private readonly CatalogContext _context;

        public DetailsModel(CatalogContext context)
        {
            _context = context;
        }

        public Publication Publication { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var publication = await LoadAsync(id);
            if (publication == null)
            {
                return NotFound();
            }

            Publication = publication;
            return Page();
        }

        public async Task<IActionResult> OnPostTogglePublishAsync(int id)
        {
            var publication = await _context.Publications.FindAsync(id);
            if (publication == null)
            {
                return NotFound();
            }

            publication.IsPublished = !publication.IsPublished;
            await _context.SaveChangesAsync();

            TempData["Message"] = publication.IsPublished ? "Запись опубликована." : "Запись снята с публикации.";
            return RedirectToPage(new { id });
        }

        public async Task<IActionResult> OnPostToggleArchiveAsync(int id)
        {
            var publication = await _context.Publications.FindAsync(id);
            if (publication == null)
            {
                return NotFound();
            }

            publication.IsArchived = !publication.IsArchived;
            await _context.SaveChangesAsync();

            TempData["Message"] = publication.IsArchived ? "Запись перенесена в архив." : "Запись восстановлена из архива.";
            return RedirectToPage(new { id });
        }

        private Task<Publication?> LoadAsync(int id)
        {
            return _context.Publications
                .AsNoTracking()
                .Include(p => p.DocumentType)
                .Include(p => p.Topic)
                .Include(p => p.Copies)
                    .ThenInclude(c => c.Shelf)
                    .ThenInclude(s => s!.Rack)
                    .ThenInclude(r => r!.Room)
                .FirstOrDefaultAsync(p => p.Id == id);
        }
    }
}
