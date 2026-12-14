using System.ComponentModel.DataAnnotations;

namespace EngineeringCenterCatalog.Models;

public class Copy
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введите инвентарный номер")]
    [StringLength(50, ErrorMessage = "Не более 50 символов")]
    [Display(Name = "Инвентарный номер")]
    public string InventoryNumber { get; set; } = string.Empty;

    [Display(Name = "Состояние")]
    public CopyStatus Status { get; set; } = CopyStatus.InStock;

    public int PublicationId { get; set; }
    public Publication? Publication { get; set; }

    [Display(Name = "Место хранения")]
    public int? ShelfId { get; set; }
    public Shelf? Shelf { get; set; }
}
