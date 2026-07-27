namespace RealismPatchGenerator.Wpf.Models;

public sealed class FieldOverrideRow : ObservableObject
{
    private string _value = string.Empty;
    private bool _isDirty;

    public string FieldName { get; init; } = string.Empty;
    public string ValueType { get; init; } = string.Empty;

    public string Value
    {
        get => _value;
        set
        {
            if (SetProperty(ref _value, value))
                IsDirty = true;
        }
    }

    public bool IsDirty
    {
        get => _isDirty;
        set => SetProperty(ref _isDirty, value);
    }

    public void MarkClean() => IsDirty = false;
}
