using System.Security.Claims;
using EngineeringCenterCatalog.Data;
using EngineeringCenterCatalog.Models;
using EngineeringCenterCatalog.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EngineeringCenterCatalog.Pages.Catalog
{
    public class DetailsModel : PageModel
    {
        private readonly CatalogContext _context;

        public DetailsModel(CatalogContext context)
        {
            _context = context;
        }

        [BindProperty(SupportsGet = true)]
        public int? CopyId { get; set; }

        public bool IsFavorite { get; set; }

        public Publication Publication { get; set; } = default!;
        public List<Copy> VisibleCopies { get; set; } = new();
        public Copy? SelectedCopy { get; set; }
        public RoomMapViewModel? Map { get; set; }

        public bool IsLocationPublic(Copy copy)
        {
            return copy.Shelf?.Rack?.Room?.IsPublic == true;
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var publication = await _context.Publications
                .AsNoTracking()
                .Include(p => p.DocumentType)
                .Include(p => p.Topic)
                .Include(p => p.Copies)
                    .ThenInclude(c => c.Shelf)
                    .ThenInclude(s => s!.Rack)
                    .ThenInclude(r => r!.Room)
                .FirstOrDefaultAsync(p => p.Id == id && p.IsPublished && !p.IsArchived);

            if (publication == null)
            {
                return NotFound();
            }

            Publication = publication;

            VisibleCopies = publication.Copies
                .Where(c => c.Status != CopyStatus.WrittenOff)
                .OrderBy(c => c.InventoryNumber)
                .ToList();

            var locatedCopies = VisibleCopies.Where(IsLocationPublic).ToList();
            SelectedCopy = locatedCopies.FirstOrDefault(c => c.Id == CopyId) ?? locatedCopies.FirstOrDefault();

            if (SelectedCopy != null)
            {
                var shelf = SelectedCopy.Shelf!;
                var room = await _context.Rooms
                    .AsNoTracking()
                    .Include(r => r.Racks)
                    .FirstAsync(r => r.Id == shelf.Rack!.RoomId);

                Map = new RoomMapViewModel
                {
                    Room = room,
                    HighlightRackId = shelf.RackId,
                    HighlightShelfNumber = shelf.Number
                };
            }

            if (User.Identity?.IsAuthenticated == true)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                IsFavorite = await _context.Favorites.AnyAsync(f => f.UserId == userId && f.PublicationId == id);
            }

            return Page();
        }

        public async Task<IActionResult> OnPostFavoriteAsync(int id)
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return Challenge();
            }

            var publication = await _context.Publications.FirstOrDefaultAsync(p => p.Id == id && p.IsPublished && !p.IsArchived);
            if (publication == null)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var favorite = await _context.Favorites.FirstOrDefaultAsync(f => f.UserId == userId && f.PublicationId == id);

            if (favorite == null)
            {
                _context.Favorites.Add(new Favorite { UserId = userId!, PublicationId = id });
                TempData["Message"] = "Добавлено в избранное.";
            }
            else
            {
                _context.Favorites.Remove(favorite);
                TempData["Message"] = "Убрано из избранного.";
            }

            await _context.SaveChangesAsync();
            return RedirectToPage(new { id });
        }
    }
}
