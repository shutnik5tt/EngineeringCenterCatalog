using EngineeringCenterCatalog.Data;
using EngineeringCenterCatalog.Models;
using EngineeringCenterCatalog.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EngineeringCenterCatalog.Pages
{
    public class MapModel : PageModel
    {
        private readonly CatalogContext _context;

        public MapModel(CatalogContext context)
        {
            _context = context;
        }

        [BindProperty(SupportsGet = true)]
        public int? RoomId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? RackId { get; set; }

        public List<Room> Rooms { get; set; } = new();
        public Room? Room { get; set; }
        public Rack? SelectedRack { get; set; }
        public List<Copy> RackCopies { get; set; } = new();
        public RoomMapViewModel Map { get; set; } = new();

        public async Task OnGetAsync()
        {
            Rooms = await _context.Rooms.AsNoTracking().Where(r => r.IsPublic).OrderBy(r => r.Name).ToListAsync();

            var selectedId = RoomId ?? Rooms.FirstOrDefault()?.Id;
            if (selectedId == null || !Rooms.Any(r => r.Id == selectedId))
            {
                selectedId = Rooms.FirstOrDefault()?.Id;
            }
            if (selectedId == null)
            {
                return;
            }

            Room = await _context.Rooms.AsNoTracking().Include(r => r.Racks).FirstAsync(r => r.Id == selectedId);

            if (RackId != null)
            {
                SelectedRack = await _context.Racks
                    .AsNoTracking()
                    .Include(r => r.Shelves)
                    .FirstOrDefaultAsync(r => r.Id == RackId && r.RoomId == Room.Id);
            }

            if (SelectedRack != null)
            {
                RackCopies = await _context.Copies
                    .AsNoTracking()
                    .Include(c => c.Publication)
                    .Where(c => c.Shelf!.RackId == SelectedRack.Id
                        && c.Status != CopyStatus.WrittenOff
                        && c.Publication!.IsPublished
                        && !c.Publication.IsArchived)
                    .OrderBy(c => c.InventoryNumber)
                    .ToListAsync();
            }

            var pattern = Url.Page("/Map", new { roomId = Room.Id, rackId = 0 })!.Replace("rackId=0", "rackId={id}");

            Map = new RoomMapViewModel
            {
                Room = Room,
                HighlightRackId = SelectedRack?.Id,
                LinkPattern = pattern
            };
        }
    }
}
