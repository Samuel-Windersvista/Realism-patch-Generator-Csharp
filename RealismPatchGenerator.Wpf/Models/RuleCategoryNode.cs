using System.Collections.ObjectModel;

namespace RealismPatchGenerator.Wpf.Models;

public sealed class RuleCategoryNode
{
    public string DisplayName { get; init; } = string.Empty;
    public string SectionKey { get; init; } = string.Empty;
    public string? ProfileKey { get; init; }
    public string CategoryGroup { get; init; } = string.Empty;
    public ObservableCollection<RuleCategoryNode> Children { get; } = new();

    public bool HasProfile => !string.IsNullOrEmpty(ProfileKey);
}
