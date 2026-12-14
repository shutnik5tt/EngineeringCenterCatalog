using System.ComponentModel.DataAnnotations;

namespace EngineeringCenterCatalog.Models;

public class Publication
{
    public const string IsbnPattern = @"^[0-9][0-9\- ]{8,15}[0-9Xx]$";
    public const string DoiPattern = @"^10\.\S+$";

    public int Id { get; set; }

    [StringLength(100, ErrorMessage = "Не более 100 символов")]
    [Display(Name = "Ключ в исходном списке")]
    public string? SourceKey { get; set; }

    [Required(ErrorMessage = "Название обязательно")]
    [StringLength(500, ErrorMessage = "Не более 500 символов")]
    [Display(Name = "Название")]
    public string Title { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Не более 500 символов")]
    [Display(Name = "Авторы")]
    public string? Authors { get; set; }

    [Range(1000, 2100, ErrorMessage = "Укажите год от 1000 до 2100")]
    [Display(Name = "Год выпуска")]
    public int? Year { get; set; }

    [Display(Name = "Вид документа")]
    [Range(1, int.MaxValue, ErrorMessage = "Выберите вид документа")]
    public int DocumentTypeId { get; set; }
    public DocumentType? DocumentType { get; set; }

    [Display(Name = "Тематика")]
    public int? TopicId { get; set; }
    public Topic? Topic { get; set; }

    [StringLength(300, ErrorMessage = "Не более 300 символов")]
    [Display(Name = "Издатель или журнал")]
    public string? Publisher { get; set; }

    [StringLength(1000, ErrorMessage = "Не более 1000 символов")]
    [Display(Name = "Библиографическое описание")]
    public string? Bibliography { get; set; }

    [StringLength(20, ErrorMessage = "Не более 20 символов")]
    [RegularExpression(IsbnPattern, ErrorMessage = "Неверный формат ISBN")]
    [Display(Name = "ISBN")]
    public string? ISBN { get; set; }

    [StringLength(200, ErrorMessage = "Не более 200 символов")]
    [RegularExpression(DoiPattern, ErrorMessage = "DOI должен начинаться с «10.»")]
    [Display(Name = "DOI")]
    public string? DOI { get; set; }

    [Display(Name = "Аннотация")]
    public string? Annotation { get; set; }

    [StringLength(500, ErrorMessage = "Не более 500 символов")]
    [Display(Name = "Ключевые слова")]
    public string? Keywords { get; set; }

    [StringLength(500, ErrorMessage = "Не более 500 символов")]
    [Url(ErrorMessage = "Введите корректную ссылку (http или https)")]
    [Display(Name = "Ссылка на официальный источник")]
    public string? SourceLink { get; set; }

    [Display(Name = "Опубликовано в каталоге")]
    public bool IsPublished { get; set; }

    [Display(Name = "В архиве")]
    public bool IsArchived { get; set; }

    public string? PdfFileName { get; set; }

    public ICollection<Copy> Copies { get; set; } = new List<Copy>();

    public bool HasPdf => !string.IsNullOrEmpty(PdfFileName);

    public int AvailableCopies => Copies.Count(c => c.Status == CopyStatus.InStock);

    public bool HasPhysicalCopies => Copies.Any(c => c.Status != CopyStatus.WrittenOff);

    public string? OfficialUrl => !string.IsNullOrWhiteSpace(DOI) ? "https://doi.org/" + DOI.Trim() : SourceLink;
}
