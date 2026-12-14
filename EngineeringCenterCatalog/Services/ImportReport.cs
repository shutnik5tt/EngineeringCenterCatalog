namespace EngineeringCenterCatalog.Services;

public enum ImportAction
{
    Add,
    Update,
    Unchanged,
    Error
}

public class ImportRowResult
{
    public int RowNumber { get; set; }
    public string SourceKey { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string InventoryNumber { get; set; } = string.Empty;

    public bool IsNewPublication { get; set; }
    public bool PublicationChanged { get; set; }
    public bool IsNewCopy { get; set; }
    public bool CopyChanged { get; set; }
    public bool UpdateSkipped { get; set; }

    public List<string> Errors { get; } = new();

    public bool RequiresConfirmation
    {
        get { return Errors.Count == 0 && (PublicationChanged || CopyChanged); }
    }

    public ImportAction Action
    {
        get
        {
            if (Errors.Count > 0) return ImportAction.Error;
            if (IsNewPublication || IsNewCopy) return ImportAction.Add;
            if (PublicationChanged || CopyChanged) return ImportAction.Update;
            return ImportAction.Unchanged;
        }
    }

    public string PublicationText
    {
        get
        {
            if (IsNewPublication) return "Добавление";
            if (PublicationChanged) return "Обновление";
            return "Без изменений";
        }
    }

    public string CopyText
    {
        get
        {
            if (InventoryNumber == "") return "—";
            if (IsNewCopy) return "Добавление";
            if (CopyChanged) return "Перемещение";
            return "Без изменений";
        }
    }
}

public class ImportReport
{
    public string? FileError { get; set; }
    public bool Saved { get; set; }
    public List<ImportRowResult> Rows { get; } = new();

    public int Added => Rows.Count(r => r.Action == ImportAction.Add);
    public int Updated => Rows.Count(r => r.Action == ImportAction.Update && !r.UpdateSkipped);
    public int Skipped => Rows.Count(r => r.Action == ImportAction.Update && r.UpdateSkipped);
    public int Unchanged => Rows.Count(r => r.Action == ImportAction.Unchanged);
    public int Rejected => Rows.Count(r => r.Action == ImportAction.Error);
    public int RequireConfirmation => Rows.Count(r => r.RequiresConfirmation);
    public int Correct => Rows.Count(r => r.Action != ImportAction.Error);
}
