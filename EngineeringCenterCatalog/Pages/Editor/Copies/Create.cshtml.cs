using EngineeringCenterCatalog.Data;
using EngineeringCenterCatalog.Models;
using EngineeringCenterCatalog.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EngineeringCenterCatalog.Pages.Editor.Copies
{
    public class CreateModel : PageModel
    {
        private readonly CatalogContext _context;
        private readonly SelectListService _lists;

        public CreateModel(CatalogContext context, SelectListService lists)
        {
            _context = context;
            _lists = lists;
        }

        [BindProperty(SupportsGet = true)]
        public int PublicationId { get; set; }

        public Copy Copy { get; set; } = new();
        public string PublicationTitle { get; set; } = string.Empty;
        public List<SelectListItem> StatusItems { get; } = SelectListService.StatusItems();
        public List<SelectListItem> ShelfItems { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            if (!await LoadAsync())
            {
                return NotFound();
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!await LoadAsync())
            {
                return NotFound();
            }

            var copy = new Copy();
            var bound = await TryUpdateModelAsync(copy, "Copy", c => c.InventoryNumber, c => c.Status, c => c.ShelfId);
            Copy = copy;

            if (bound)
            {
                if (await _context.Copies.AnyAsync(c => c.InventoryNumber == copy.InventoryNumber))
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
                return Page();
            }

            copy.PublicationId = PublicationId;
            if (copy.Status == CopyStatus.WrittenOff)
            {
                copy.ShelfId = null;
            }

            _context.Copies.Add(copy);
            await _context.SaveChangesAsync();

            TempData["Message"] = "Экземпляр добавлен.";
            return RedirectToPage("/Editor/Publications/Details", new { id = PublicationId });
        }

        private async Task<bool> LoadAsync()
        {
            var publication = await _context.Publications.AsNoTracking().FirstOrDefaultAsync(p => p.Id == PublicationId);
            if (publication == null)
            {
                return false;
            }

            PublicationTitle = publication.Title;
            ShelfItems = await _lists.ShelvesAsync();
            return true;
        }
    }
}
