namespace EngineeringCenterCatalog.ViewModels;

public class PagerViewModel
{
    public string PageName { get; set; } = string.Empty;
    public int PageNumber { get; set; } = 1;
    public int TotalPages { get; set; }
    public Dictionary<string, string> Values { get; set; } = new();
}
