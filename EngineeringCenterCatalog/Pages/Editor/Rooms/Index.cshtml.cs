using EngineeringCenterCatalog.Data;
using EngineeringCenterCatalog.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EngineeringCenterCatalog.Pages.Editor.Rooms
{
    public class IndexModel : PageModel
    {
        private readonly CatalogContext _context;

        public IndexModel(CatalogContext context)
        {
            _context = context;
        }

        public List<Room> Items { get; set; } = new();

        public async Task OnGetAsync()
        {
            Items = await _context.Rooms.AsNoTracking().Include(r => r.Racks).OrderBy(r => r.Name).ToListAsync();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var room = await _context.Rooms.Include(r => r.Racks).FirstOrDefaultAsync(r => r.Id == id);
            if (room == null)
            {
                return NotFound();
            }

            if (room.Racks.Any())
            {
                TempData["Error"] = "Нельзя удалить помещение, в котором есть стеллажи. Сначала удалите стеллажи.";
                return RedirectToPage();
            }

            _context.Rooms.Remove(room);
            await _context.SaveChangesAsync();

            TempData["Message"] = "Помещение удалено.";
            return RedirectToPage();
        }
    }
}
