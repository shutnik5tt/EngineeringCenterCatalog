using EngineeringCenterCatalog.Data;
using EngineeringCenterCatalog.Models;
using EngineeringCenterCatalog.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EngineeringCenterCatalog.Pages.Editor.Publications
{
    public class EditModel : PageModel
    {
        private readonly CatalogContext _context;
        private readonly SelectListService _lists;
        private readonly PublicationValidator _validator;
        private readonly PdfStorage _pdf;

        public EditModel(CatalogContext context, SelectListService lists, PublicationValidator validator, PdfStorage pdf)
        {
            _pdf = pdf;
            _context = context;
            _lists = lists;
            _validator = validator;
        }

        public Publication Publication { get; set; } = default!;

        [BindProperty]
        public IFormFile? PdfFile { get; set; }

        [BindProperty]
        public bool RemovePdf { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var publication = await _context.Publications.FindAsync(id);
            if (publication == null)
            {
                return NotFound();
            }

            Publication = publication;
            await LoadListsAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var publication = await _context.Publications.FindAsync(id);
            if (publication == null)
            {
                return NotFound();
            }

            Publication = publication;

            var bound = await TryUpdateModelAsync(publication, "Publication",
                p => p.SourceKey, p => p.Title, p => p.Authors, p => p.Year, p => p.DocumentTypeId,
                p => p.TopicId, p => p.Publisher, p => p.Bibliography, p => p.ISBN, p => p.DOI,
                p => p.Annotation, p => p.Keywords, p => p.SourceLink, p => p.IsPublished);

            if (bound)
            {
                await _validator.ValidateAsync(publication, ModelState);
            }

            if (PdfFile != null && PdfFile.Length > 0)
            {
                var error = _pdf.Check(PdfFile);
                if (error != null)
                {
                    ModelState.AddModelError("PdfFile", error);
                }
            }

            if (!bound || !ModelState.IsValid)
            {
                await LoadListsAsync();
                return Page();
            }

            if (string.IsNullOrWhiteSpace(publication.Bibliography))
            {
                publication.Bibliography = BibliographyBuilder.Build(publication);
            }

            var oldPdf = publication.PdfFileName;
            var pdfChanged = false;

            if (PdfFile != null && PdfFile.Length > 0)
            {
                publication.PdfFileName = await _pdf.SaveAsync(PdfFile);
                pdfChanged = true;
            }
            else if (RemovePdf)
            {
                publication.PdfFileName = null;
                pdfChanged = true;
            }

            await _context.SaveChangesAsync();

            if (pdfChanged)
            {
                _pdf.Delete(oldPdf);
            }

            TempData["Message"] = "Изменения сохранены.";
            return RedirectToPage("./Details", new { id = publication.Id });
        }

        private async Task LoadListsAsync()
        {
            ViewData["DocumentTypes"] = await _lists.DocumentTypesAsync();
            ViewData["Topics"] = await _lists.TopicsAsync();
        }
    }
}
