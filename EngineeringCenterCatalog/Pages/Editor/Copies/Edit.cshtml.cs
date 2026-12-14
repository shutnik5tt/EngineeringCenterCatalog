using EngineeringCenterCatalog.Data;
using EngineeringCenterCatalog.Models;
using EngineeringCenterCatalog.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EngineeringCenterCatalog.Pages.Editor.Copies
{
    public class EditModel : PageModel
    {
        private readonly CatalogContext _context;
        private readonly SelectListService _lists;

        public EditModel(CatalogContext context, SelectListService lists)
        {
            _context = context;
            _lists = lists;
        }

        public Copy Copy { get; set; } = default!;
        public string PublicationTitle { get; set; } = string.Empty;
        public List<SelectListItem> StatusItems { get; } = SelectListService.StatusItems();
        public List<SelectListItem> ShelfItems { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var copy = await _context.Copies.Include(c => c.Publication).FirstOrDefaultAsync(c => c.Id == id);
            if (copy == null)
            {
                return NotFound();
            }

            Copy = copy;
            await LoadListsAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var copy = await _context.Copies.Include(c => c.Publication).FirstOrDefaultAsync(c => c.Id == id);
            if (copy == null)
            {
                return NotFound();
            }

            Copy = copy;

            var bound = await TryUpdateModelAsync(copy, "Copy", c => c.InventoryNumber, c => c.Status, c => c.ShelfId);

            if (bound)
            {
                if (await _context.Copies.AnyAsync(c => c.InventoryNumber == copy.InventoryNumber && c.Id != copy.Id))
                {
                    ModelState.AddModelError("Copy.InventoryNumber", "Экземпляр с таким инвентарным номером уже существует");
                }
                if (copy.ShelfId != null && !await _context.Shelves.AnyAsync(s => s.Id == copy.ShelfId))
                {
                    ModelState.AddModelError("Copy.ShelfId", "Выберите место хранения из списка");
                }
            }

            if (!bound || !ModelState.IsValid)
            {
                await LoadListsAsync();
                return Page();
            }

            if (copy.Status == CopyStatus.WrittenOff)
            {
                copy.ShelfId = null;
            }

            await _context.SaveChangesAsync();

            TempData["Message"] = "Изменения сохранены.";
            return RedirectToPage("/Editor/Publications/Details", new { id = copy.PublicationId });
        }

        private async Task LoadListsAsync()
        {
            PublicationTitle = Copy.Publication?.Title ?? string.Empty;
            ShelfItems = await _lists.ShelvesAsync();
        }
    }
}
