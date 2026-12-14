using EngineeringCenterCatalog.Data;
using EngineeringCenterCatalog.Models;
using EngineeringCenterCatalog.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EngineeringCenterCatalog.Pages.Editor.Racks
{
    public class EditModel : PageModel
    {
        private readonly CatalogContext _context;

        public EditModel(CatalogContext context)
        {
            _context = context;
        }

        public Rack Rack { get; set; } = default!;
        public Room Room { get; set; } = default!;
        public List<Shelf> Shelves { get; set; } = new();
        public RoomMapViewModel Map { get; set; } = default!;
        public int NextShelfNumber { get; set; } = 1;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            return await LoadAsync(id) ? Page() : NotFound();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            if (!await LoadAsync(id))
            {
                return NotFound();
            }

            var bound = await TryUpdateModelAsync(Rack, "Rack", r => r.Number, r => r.Name, r => r.X, r => r.Y, r => r.Width, r => r.Height);

            if (bound)
            {
                if (Rack.X + Rack.Width > Room.PlanWidth || Rack.Y + Rack.Height > Room.PlanHeight)
                {
                    ModelState.AddModelError(string.Empty, $"Стеллаж выходит за границы схемы ({Room.PlanWidth} × {Room.PlanHeight}).");
                }
                if (await _context.Racks.AnyAsync(r => r.RoomId == Rack.RoomId && r.Number == Rack.Number && r.Id != Rack.Id))
                {
                    ModelState.AddModelError("Rack.Number", "В этом помещении уже есть стеллаж с таким обозначением");
                }
            }

            if (!bound || !ModelState.IsValid)
            {
                return Page();
            }

            await _context.SaveChangesAsync();

            TempData["Message"] = "Изменения сохранены.";
            return RedirectToPage(new { id });
        }

        public async Task<IActionResult> OnPostAddShelfAsync(int id, int shelfNumber, string? shelfName)
        {
            var rack = await _context.Racks.Include(r => r.Shelves).FirstOrDefaultAsync(r => r.Id == id);
            if (rack == null)
            {
                return NotFound();
            }

            if (shelfNumber < 1 || shelfNumber > 100)
            {
                TempData["Error"] = "Номер полки должен быть от 1 до 100.";
            }
            else if (rack.Shelves.Any(s => s.Number == shelfNumber))
            {
                TempData["Error"] = $"Полка с номером {shelfNumber} уже существует.";
            }
            else
            {
                _context.Shelves.Add(new Shelf { RackId = id, Number = shelfNumber, Name = Clean(shelfName) });
                await _context.SaveChangesAsync();
                TempData["Message"] = "Полка добавлена.";
            }

            return RedirectToPage(new { id });
        }

        public async Task<IActionResult> OnPostSaveShelfAsync(int id, int shelfId, int shelfNumber, string? shelfName)
        {
            var shelf = await _context.Shelves.Include(s => s.Rack).ThenInclude(r => r!.Shelves).FirstOrDefaultAsync(s => s.Id == shelfId && s.RackId == id);
            if (shelf == null)
            {
                return NotFound();
            }

            if (shelfNumber < 1 || shelfNumber > 100)
            {
                TempData["Error"] = "Номер полки должен быть от 1 до 100.";
            }
            else if (shelf.Rack!.Shelves.Any(s => s.Number == shelfNumber && s.Id != shelfId))
            {
                TempData["Error"] = $"Полка с номером {shelfNumber} уже существует.";
            }
            else
            {
                shelf.Number = shelfNumber;
                shelf.Name = Clean(shelfName);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Полка сохранена.";
            }

            return RedirectToPage(new { id });
        }

        public async Task<IActionResult> OnPostDeleteShelfAsync(int id, int shelfId)
        {
            var shelf = await _context.Shelves.Include(s => s.Copies).FirstOrDefaultAsync(s => s.Id == shelfId && s.RackId == id);
            if (shelf == null)
            {
                return NotFound();
            }

            if (shelf.Copies.Any())
            {
                TempData["Error"] = "Нельзя удалить полку, на которой есть экземпляры. Сначала переместите их.";
            }
            else
            {
                _context.Shelves.Remove(shelf);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Полка удалена.";
            }

            return RedirectToPage(new { id });
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var rack = await _context.Racks.Include(r => r.Shelves).ThenInclude(s => s.Copies).FirstOrDefaultAsync(r => r.Id == id);
            if (rack == null)
            {
                return NotFound();
            }

            if (rack.Shelves.Any(s => s.Copies.Any()))
            {
                TempData["Error"] = "Нельзя удалить стеллаж, на полках которого есть экземпляры. Сначала переместите их.";
                return RedirectToPage(new { id });
            }

            var roomId = rack.RoomId;
            _context.Shelves.RemoveRange(rack.Shelves);
            _context.Racks.Remove(rack);
            await _context.SaveChangesAsync();

            TempData["Message"] = "Стеллаж удалён.";
            return RedirectToPage("/Editor/Rooms/Details", new { id = roomId });
        }

        private async Task<bool> LoadAsync(int id)
        {
            var rack = await _context.Racks
                .Include(r => r.Shelves)
                    .ThenInclude(s => s.Copies)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (rack == null)
            {
                return false;
            }

            var room = await _context.Rooms.Include(r => r.Racks).FirstAsync(r => r.Id == rack.RoomId);

            Rack = rack;
            Room = room;
            Shelves = rack.Shelves.OrderBy(s => s.Number).ToList();
            NextShelfNumber = Shelves.Any() ? Shelves.Max(s => s.Number) + 1 : 1;
            Map = new RoomMapViewModel { Room = room, HighlightRackId = rack.Id };
            return true;
        }

        private static string? Clean(string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }
    }
}
