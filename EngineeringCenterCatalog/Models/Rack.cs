using System.ComponentModel.DataAnnotations;

namespace EngineeringCenterCatalog.Models;

public class Rack
{
    public int Id { get; set; }

    public int RoomId { get; set; }
    public Room? Room { get; set; }

    [Required(ErrorMessage = "Введите обозначение стеллажа")]
    [StringLength(20, ErrorMessage = "Не более 20 символов")]
    [Display(Name = "Обозначение")]
    public string Number { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "Не более 100 символов")]
    [Display(Name = "Наименование")]
    public string? Name { get; set; }

    [Range(0, 3000, ErrorMessage = "Значение от 0 до 3000")]
    [Display(Name = "Координата X")]
    public int X { get; set; }

    [Range(0, 3000, ErrorMessage = "Значение от 0 до 3000")]
    [Display(Name = "Координата Y")]
    public int Y { get; set; }

    [Range(10, 3000, ErrorMessage = "Значение от 10 до 3000")]
    [Display(Name = "Ширина")]
    public int Width { get; set; } = 120;

    [Range(10, 3000, ErrorMessage = "Значение от 10 до 3000")]
    [Display(Name = "Высота")]
    public int Height { get; set; } = 60;

    public ICollection<Shelf> Shelves { get; set; } = new List<Shelf>();
}
