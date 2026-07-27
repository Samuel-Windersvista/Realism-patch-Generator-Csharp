namespace RealismPatchGenerator.Wpf.Models;

public sealed class ExceptionOverviewRow
{
    public bool Enabled { get; set; }
    public string ItemId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int FieldCount { get; set; }
    public string SourceFile { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
}
