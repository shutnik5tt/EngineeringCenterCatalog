using EngineeringCenterCatalog.Models;

namespace EngineeringCenterCatalog.ViewModels;

public class RoomMapViewModel
{
    public Room Room { get; set; } = default!;
    public int? HighlightRackId { get; set; }
    public int? HighlightShelfNumber { get; set; }
    public string? LinkPattern { get; set; }
}
