using EngineeringCenterCatalog.Data;
using EngineeringCenterCatalog.Models;
using EngineeringCenterCatalog.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EngineeringCenterCatalog.Pages.Editor.Rooms
{
    public class DetailsModel : PageModel
    {
        private readonly CatalogContext _context;

        public DetailsModel(CatalogContext context)
        {
            _context = context;
        }

        public Room Room { get; set; } = default!;
        public RoomMapViewModel Map { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var room = await _context.Rooms
                .AsNoTracking()
                .Include(r => r.Racks)
                    .ThenInclude(r => r.Shelves)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (room == null)
            {
                return NotFound();
            }

            Room = room;

            var pattern = Url.Page("/Editor/Racks/Edit", new { id = 0 })!.Replace("/0", "/{id}");
            Map = new RoomMapViewModel { Room = room, LinkPattern = pattern };

            return Page();
        }
    }
}
