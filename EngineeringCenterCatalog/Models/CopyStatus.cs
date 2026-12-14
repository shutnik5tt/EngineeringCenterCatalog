namespace EngineeringCenterCatalog.Models;

public enum CopyStatus
{
    InStock,
    Unavailable,
    WrittenOff
}

public static class CopyStatusExtensions
{
    public static string ToText(this CopyStatus status)
    {
        return status switch
        {
            CopyStatus.InStock => "В фонде",
            CopyStatus.Unavailable => "Временно недоступен",
            CopyStatus.WrittenOff => "Списан",
            _ => status.ToString()
        };
    }

    public static string ToBadgeClass(this CopyStatus status)
    {
        return status switch
        {
            CopyStatus.InStock => "text-bg-success",
            CopyStatus.Unavailable => "text-bg-warning",
            CopyStatus.WrittenOff => "text-bg-secondary",
            _ => "text-bg-light"
        };
    }
}
