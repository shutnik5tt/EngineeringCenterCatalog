using EngineeringCenterCatalog.Data;
using EngineeringCenterCatalog.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;

namespace EngineeringCenterCatalog.Services;

public class PublicationValidator
{
    private readonly CatalogContext _context;

    public PublicationValidator(CatalogContext context)
    {
        _context = context;
    }

    public async Task ValidateAsync(Publication publication, ModelStateDictionary modelState)
    {
        if (!string.IsNullOrWhiteSpace(publication.SourceKey)
            && await _context.Publications.AnyAsync(p => p.SourceKey == publication.SourceKey && p.Id != publication.Id))
        {
            modelState.AddModelError("Publication.SourceKey", "Запись с таким ключом уже существует");
        }

        if (!string.IsNullOrWhiteSpace(publication.ISBN)
            && await _context.Publications.AnyAsync(p => p.ISBN == publication.ISBN && p.Id != publication.Id))
        {
            modelState.AddModelError("Publication.ISBN", "Запись с таким ISBN уже существует");
        }

        if (!string.IsNullOrWhiteSpace(publication.DOI)
            && await _context.Publications.AnyAsync(p => p.DOI == publication.DOI && p.Id != publication.Id))
        {
            modelState.AddModelError("Publication.DOI", "Запись с таким DOI уже существует");
        }

        if (!await _context.DocumentTypes.AnyAsync(d => d.Id == publication.DocumentTypeId))
        {
            modelState.AddModelError("Publication.DocumentTypeId", "Выберите вид документа");
        }

        if (publication.TopicId != null && !await _context.Topics.AnyAsync(t => t.Id == publication.TopicId))
        {
            modelState.AddModelError("Publication.TopicId", "Выберите тематику из списка");
        }
    }
}
