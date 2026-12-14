using System.ComponentModel.DataAnnotations;

namespace EngineeringCenterCatalog.Models;

public class DocumentType
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введите наименование")]
    [StringLength(100, ErrorMessage = "Не более 100 символов")]
    [Display(Name = "Наименование")]
    public string Name { get; set; } = string.Empty;

    public ICollection<Publication> Publications { get; set; } = new List<Publication>();
}
