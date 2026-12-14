using EngineeringCenterCatalog.Data;
using EngineeringCenterCatalog.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EngineeringCenterCatalog.Pages.Editor.DocumentTypes
{
    public class IndexModel : PageModel
    {
        private readonly CatalogContext _context;

        public IndexModel(CatalogContext context)
        {
            _context = context;
        }

        public List<DocumentType> Items { get; set; } = new();
        public Dictionary<int, int> Usage { get; set; } = new();

        public int GetUsage(int id)
        {
            return Usage.TryGetValue(id, out var count) ? count : 0;
        }

        public async Task OnGetAsync()
        {
            Items = await _context.DocumentTypes.AsNoTracking().OrderBy(i => i.Name).ToListAsync();
            Usage = await _context.Publications
                .GroupBy(p => p.DocumentTypeId)
                .Select(g => new { Id = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Id, x => x.Count);
        }

        public async Task<IActionResult> OnPostAddAsync(string? name)
        {
            name = name?.Trim();

            if (string.IsNullOrEmpty(name))
            {
                TempData["Error"] = "Введите наименование.";
            }
            else if (name.Length > 100)
            {
                TempData["Error"] = "Наименование не должно быть длиннее 100 символов.";
            }
            else if (await _context.DocumentTypes.AnyAsync(i => i.Name == name))
            {
                TempData["Error"] = "Такое значение уже есть в справочнике.";
            }
            else
            {
                _context.DocumentTypes.Add(new DocumentType { Name = name });
                await _context.SaveChangesAsync();
                TempData["Message"] = "Значение добавлено.";
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostRenameAsync(int id, string? name)
        {
            var item = await _context.DocumentTypes.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }

            name = name?.Trim();

            if (string.IsNullOrEmpty(name))
            {
                TempData["Error"] = "Введите наименование.";
            }
            else if (name.Length > 100)
            {
                TempData["Error"] = "Наименование не должно быть длиннее 100 символов.";
            }
            else if (await _context.DocumentTypes.AnyAsync(i => i.Name == name && i.Id != id))
            {
                TempData["Error"] = "Такое значение уже есть в справочнике.";
            }
            else
            {
                item.Name = name;
                await _context.SaveChangesAsync();
                TempData["Message"] = "Значение сохранено.";
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var item = await _context.DocumentTypes.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }

            var used = await _context.Publications.CountAsync(p => p.DocumentTypeId == id);
            if (used > 0)
            {
                TempData["Error"] = $"Нельзя удалить значение: оно используется в записях ({used}).";
                return RedirectToPage();
            }

            _context.DocumentTypes.Remove(item);
            await _context.SaveChangesAsync();

            TempData["Message"] = "Значение удалено.";
            return RedirectToPage();
        }
    }
}
