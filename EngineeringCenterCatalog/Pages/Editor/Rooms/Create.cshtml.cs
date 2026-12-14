using EngineeringCenterCatalog.Data;
using EngineeringCenterCatalog.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EngineeringCenterCatalog.Pages.Editor.Rooms
{
    public class CreateModel : PageModel
    {
        private readonly CatalogContext _context;

        public CreateModel(CatalogContext context)
        {
            _context = context;
        }

        public Room Room { get; set; } = new();

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var room = new Room();
            var bound = await TryUpdateModelAsync(room, "Room",
                r => r.Name, r => r.Description, r => r.PlanWidth, r => r.PlanHeight, r => r.IsPublic, r => r.IsDemo);
            Room = room;

            if (bound && await _context.Rooms.AnyAsync(r => r.Name == room.Name))
            {
                ModelState.AddModelError("Room.Name", "Помещение с таким наименованием уже существует");
            }

            if (!bound || !ModelState.IsValid)
            {
                return Page();
            }

            _context.Rooms.Add(room);
            await _context.SaveChangesAsync();

            TempData["Message"] = "Помещение добавлено. Теперь добавьте стеллажи.";
            return RedirectToPage("./Details", new { id = room.Id });
        }
    }
}
