using EngineeringCenterCatalog.Data;
using EngineeringCenterCatalog.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EngineeringCenterCatalog.Pages.Editor.Rooms
{
    public class EditModel : PageModel
    {
        private readonly CatalogContext _context;

        public EditModel(CatalogContext context)
        {
            _context = context;
        }

        public Room Room { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var room = await _context.Rooms.FindAsync(id);
            if (room == null)
            {
                return NotFound();
            }

            Room = room;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var room = await _context.Rooms.Include(r => r.Racks).FirstOrDefaultAsync(r => r.Id == id);
            if (room == null)
            {
                return NotFound();
            }

            Room = room;

            var bound = await TryUpdateModelAsync(room, "Room",
                r => r.Name, r => r.Description, r => r.PlanWidth, r => r.PlanHeight, r => r.IsPublic, r => r.IsDemo);

            if (bound)
            {
                if (await _context.Rooms.AnyAsync(r => r.Name == room.Name && r.Id != room.Id))
                {
                    ModelState.AddModelError("Room.Name", "Помещение с таким наименованием уже существует");
                }

                var outside = room.Racks.FirstOrDefault(r => r.X + r.Width > room.PlanWidth || r.Y + r.Height > room.PlanHeight);
                if (outside != null)
                {
                    ModelState.AddModelError("Room.PlanWidth", $"Стеллаж {outside.Number} выходит за границы схемы. Увеличьте размеры или измените стеллаж.");
                }
            }

            if (!bound || !ModelState.IsValid)
            {
                return Page();
            }

            await _context.SaveChangesAsync();

            TempData["Message"] = "Изменения сохранены.";
            return RedirectToPage("./Details", new { id = room.Id });
        }
    }
}
