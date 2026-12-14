using EngineeringCenterCatalog.Data;
using EngineeringCenterCatalog.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EngineeringCenterCatalog.Services;

public class SelectListService
{
    private readonly CatalogContext _context;

    public SelectListService(CatalogContext context)
    {
        _context = context;
    }

    public async Task<SelectList> DocumentTypesAsync(int? selectedId = null)
    {
        var items = await _context.DocumentTypes.AsNoTracking().OrderBy(d => d.Name).ToListAsync();
        return new SelectList(items, "Id", "Name", selectedId);
    }

    public async Task<SelectList> TopicsAsync(int? selectedId = null)
    {
        var items = await _context.Topics.AsNoTracking().OrderBy(t => t.Name).ToListAsync();
        return new SelectList(items, "Id", "Name", selectedId);
    }

    public async Task<List<SelectListItem>> ShelvesAsync()
    {
        var shelves = await _context.Shelves
            .AsNoTracking()
            .Include(s => s.Rack)
            .ThenInclude(r => r!.Room)
            .OrderBy(s => s.Rack!.Room!.Name)
            .ThenBy(s => s.Rack!.Number)
            .ThenBy(s => s.Number)
            .ToListAsync();

        var groups = new Dictionary<string, SelectListGroup>();
        var result = new List<SelectListItem>();

        foreach (var shelf in shelves)
        {
            var roomName = shelf.Rack!.Room!.Name;
            if (!groups.TryGetValue(roomName, out var group))
            {
                group = new SelectListGroup { Name = roomName };
                groups[roomName] = group;
            }

            result.Add(new SelectListItem
            {
                Value = shelf.Id.ToString(),
                Text = $"Стеллаж {shelf.Rack.Number}, полка {shelf.Number}",
                Group = group
            });
        }

        return result;
    }

    public static List<SelectListItem> StatusItems()
    {
        return Enum.GetValues<CopyStatus>()
            .Select(s => new SelectListItem(s.ToText(), s.ToString()))
            .ToList();
    }
}
