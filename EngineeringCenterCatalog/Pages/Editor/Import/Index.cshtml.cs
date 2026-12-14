using EngineeringCenterCatalog.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EngineeringCenterCatalog.Pages.Editor.Import
{
    public class IndexModel : PageModel
    {
        private const long MaxFileSize = 5 * 1024 * 1024;

        private readonly ImportService _importService;

        public IndexModel(ImportService importService)
        {
            _importService = importService;
        }

        public ImportReport? Report { get; set; }
        public Guid? Token { get; set; }
        public bool IsResult { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnGetTemplateAsync()
        {
            var bytes = await _importService.BuildTemplateAsync();
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "import_template.xlsx");
        }

        public async Task<IActionResult> OnPostPreviewAsync(IFormFile? upload)
        {
            if (upload == null || upload.Length == 0)
            {
                ModelState.AddModelError(string.Empty, "Выберите файл XLSX.");
                return Page();
            }

            if (!Path.GetExtension(upload.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError(string.Empty, "Допускаются только файлы формата XLSX.");
                return Page();
            }

            if (upload.Length > MaxFileSize)
            {
                ModelState.AddModelError(string.Empty, "Размер файла не должен превышать 5 МБ.");
                return Page();
            }

            var token = Guid.NewGuid();
            var path = GetTempPath(token);

            await using (var stream = System.IO.File.Create(path))
            {
                await upload.CopyToAsync(stream);
            }

            Report = await _importService.RunAsync(path, false, false);

            if (Report.FileError != null)
            {
                System.IO.File.Delete(path);
                return Page();
            }

            Token = token;
            return Page();
        }

        public async Task<IActionResult> OnPostConfirmAsync(Guid token, bool allowUpdates)
        {
            var path = GetTempPath(token);

            if (!System.IO.File.Exists(path))
            {
                TempData["Error"] = "Загруженный файл не найден. Загрузите его заново.";
                return RedirectToPage();
            }

            Report = await _importService.RunAsync(path, true, allowUpdates);
            System.IO.File.Delete(path);

            IsResult = true;
            return Page();
        }

        private static string GetTempPath(Guid token)
        {
            return Path.Combine(Path.GetTempPath(), "catalog_import_" + token.ToString("N") + ".xlsx");
        }
    }
}
