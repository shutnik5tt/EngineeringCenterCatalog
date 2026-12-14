using EngineeringCenterCatalog.Data;
using EngineeringCenterCatalog.Models;
using EngineeringCenterCatalog.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EngineeringCenterCatalog.Pages.Editor.Publications
{
    public class CreateModel : PageModel
    {
        private readonly CatalogContext _context;
        private readonly SelectListService _lists;
        private readonly PublicationValidator _validator;
        private readonly PdfStorage _pdf;

        public CreateModel(CatalogContext context, SelectListService lists, PublicationValidator validator, PdfStorage pdf)
        {
            _pdf = pdf;
            _context = context;
            _lists = lists;
            _validator = validator;
        }

        public Publication Publication { get; set; } = new();

        [BindProperty]
        public IFormFile? PdfFile { get; set; }

        public async Task OnGetAsync()
        {
            await LoadListsAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var publication = new Publication();
            var bound = await TryUpdateModelAsync(publication, "Publication",
                p => p.SourceKey, p => p.Title, p => p.Authors, p => p.Year, p => p.DocumentTypeId,
                p => p.TopicId, p => p.Publisher, p => p.Bibliography, p => p.ISBN, p => p.DOI,
                p => p.Annotation, p => p.Keywords, p => p.SourceLink, p => p.IsPublished);

            Publication = publication;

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

            if (PdfFile != null && PdfFile.Length > 0)
            {
                publication.PdfFileName = await _pdf.SaveAsync(PdfFile);
            }

            _context.Publications.Add(publication);
            await _context.SaveChangesAsync();

            TempData["Message"] = "Издание добавлено.";
            return RedirectToPage("./Details", new { id = publication.Id });
        }

        private async Task LoadListsAsync()
        {
            ViewData["DocumentTypes"] = await _lists.DocumentTypesAsync();
            ViewData["Topics"] = await _lists.TopicsAsync();
        }
    }
}
