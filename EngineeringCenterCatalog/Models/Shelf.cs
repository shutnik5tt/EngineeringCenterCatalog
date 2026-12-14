using System.ComponentModel.DataAnnotations;

namespace EngineeringCenterCatalog.Models;

public class Shelf
{
    public int Id { get; set; }

    public int RackId { get; set; }
    public Rack? Rack { get; set; }

    [Range(1, 100, ErrorMessage = "Номер полки от 1 до 100")]
    [Display(Name = "Номер полки")]
    public int Number { get; set; }

    [StringLength(100, ErrorMessage = "Не более 100 символов")]
    [Display(Name = "Наименование")]
    public string? Name { get; set; }

    public ICollection<Copy> Copies { get; set; } = new List<Copy>();

    public string LocationText => $"{Rack?.Room?.Name}, стеллаж {Rack?.Number}, полка {Number}";
}
