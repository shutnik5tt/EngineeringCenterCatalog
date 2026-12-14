using EngineeringCenterCatalog.Data;
using EngineeringCenterCatalog.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EngineeringCenterCatalog.Pages.Editor.Racks
{
    public class CreateModel : PageModel
    {
        private readonly CatalogContext _context;

        public CreateModel(CatalogContext context)
        {
            _context = context;
        }

        [BindProperty(SupportsGet = true)]
        public int RoomId { get; set; }

        public Rack Rack { get; set; } = new();
        public string RoomName { get; set; } = string.Empty;
        public int PlanWidth { get; set; }
        public int PlanHeight { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            return await LoadRoomAsync() ? Page() : NotFound();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var room = await _context.Rooms.AsNoTracking().FirstOrDefaultAsync(r => r.Id == RoomId);
            if (room == null)
            {
                return NotFound();
            }

            RoomName = room.Name;
            PlanWidth = room.PlanWidth;
            PlanHeight = room.PlanHeight;

            var rack = new Rack();
            var bound = await TryUpdateModelAsync(rack, "Rack", r => r.Number, r => r.Name, r => r.X, r => r.Y, r => r.Width, r => r.Height);
            Rack = rack;

            if (bound)
            {
                if (rack.X + rack.Width > room.PlanWidth || rack.Y + rack.Height > room.PlanHeight)
                {
                    ModelState.AddModelError(string.Empty, $"Стеллаж выходит за границы схемы ({room.PlanWidth} × {room.PlanHeight}).");
                }
                if (await _context.Racks.AnyAsync(r => r.RoomId == RoomId && r.Number == rack.Number))
                {
                    ModelState.AddModelError("Rack.Number", "В этом помещении уже есть стеллаж с таким обозначением");
                }
            }

            if (!bound || !ModelState.IsValid)
            {
                return Page();
            }

            rack.RoomId = RoomId;
            _context.Racks.Add(rack);
            await _context.SaveChangesAsync();

            TempData["Message"] = "Стеллаж добавлен. Теперь добавьте полки.";
            return RedirectToPage("./Edit", new { id = rack.Id });
        }

        private async Task<bool> LoadRoomAsync()
        {
            var room = await _context.Rooms.AsNoTracking().FirstOrDefaultAsync(r => r.Id == RoomId);
            if (room == null)
            {
                return false;
            }

            RoomName = room.Name;
            PlanWidth = room.PlanWidth;
            PlanHeight = room.PlanHeight;
            return true;
        }
    }
}
