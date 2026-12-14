using EngineeringCenterCatalog.Data;
using EngineeringCenterCatalog.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EngineeringCenterCatalog.Pages.Catalog
{
    [Authorize]
    public class DownloadModel : PageModel
    {
        private readonly CatalogContext _context;
        private readonly PdfStorage _pdf;

        public DownloadModel(CatalogContext context, PdfStorage pdf)
        {
            _context = context;
            _pdf = pdf;
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var publication = await _context.Publications.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);

            if (publication == null || publication.PdfFileName == null)
            {
                return NotFound();
            }

            var visible = publication.IsPublished && !publication.IsArchived;
            if (!visible && !User.IsInRole("Editor"))
            {
                return NotFound();
            }

            var path = _pdf.GetPath(publication.PdfFileName);
            if (!System.IO.File.Exists(path))
            {
                return NotFound();
            }

            var name = string.Concat(publication.Title.Where(c => !Path.GetInvalidFileNameChars().Contains(c)));
            if (name.Length > 80)
            {
                name = name.Substring(0, 80);
            }

            return PhysicalFile(path, "application/pdf", name + ".pdf");
        }
    }
}
