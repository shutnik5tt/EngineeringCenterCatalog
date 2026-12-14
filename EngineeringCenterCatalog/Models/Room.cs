using System.ComponentModel.DataAnnotations;

namespace EngineeringCenterCatalog.Models;

public class Room
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введите наименование помещения")]
    [StringLength(100, ErrorMessage = "Не более 100 символов")]
    [Display(Name = "Наименование")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Не более 500 символов")]
    [Display(Name = "Описание")]
    public string? Description { get; set; }

    [Range(200, 3000, ErrorMessage = "Ширина схемы от 200 до 3000")]
    [Display(Name = "Ширина схемы")]
    public int PlanWidth { get; set; } = 800;

    [Range(200, 3000, ErrorMessage = "Высота схемы от 200 до 3000")]
    [Display(Name = "Высота схемы")]
    public int PlanHeight { get; set; } = 500;

    [Display(Name = "Показывать схему посетителям")]
    public bool IsPublic { get; set; }

    [Display(Name = "Учебные (демонстрационные) данные")]
    public bool IsDemo { get; set; }

    public ICollection<Rack> Racks { get; set; } = new List<Rack>();
}
