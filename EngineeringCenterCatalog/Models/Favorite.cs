using System.ComponentModel.DataAnnotations;

namespace EngineeringCenterCatalog.Models;

public class Favorite
{
    public int Id { get; set; }

    [StringLength(450)]
    public string UserId { get; set; } = string.Empty;

    public int PublicationId { get; set; }
    public Publication? Publication { get; set; }
}
