using System.Security.Claims;
using EngineeringCenterCatalog.Data;
using EngineeringCenterCatalog.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EngineeringCenterCatalog.Pages
{
    [Authorize]
    public class FavoritesModel : PageModel
    {
        private readonly CatalogContext _context;

        public FavoritesModel(CatalogContext context)
        {
            _context = context;
        }

        public List<Publication> Items { get; set; } = new();

        public async Task OnGetAsync()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            Items = await _context.Publications
                .Include(p => p.DocumentType)
                .Where(p => p.IsPublished && !p.IsArchived
                    && _context.Favorites.Any(f => f.UserId == userId && f.PublicationId == p.Id))
                .OrderBy(p => p.Title)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostRemoveAsync(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var favorite = await _context.Favorites.FirstOrDefaultAsync(f => f.UserId == userId && f.PublicationId == id);
            if (favorite != null)
            {
                _context.Favorites.Remove(favorite);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }
    }
}
