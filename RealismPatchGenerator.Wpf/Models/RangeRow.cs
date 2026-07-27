namespace RealismPatchGenerator.Wpf.Models;

public sealed class RangeRow : ObservableObject
{
    private string _minValue = string.Empty;
    private string _maxValue = string.Empty;
    private bool _isDirty;
    private string _originalMinValue = string.Empty;
    private string _originalMaxValue = string.Empty;

    public string FieldName { get; init; } = string.Empty;
    public bool PreferInt { get; init; }
    public string Source { get; init; } = string.Empty;

    public string MinValue
    {
        get => _minValue;
        set
        {
            if (SetProperty(ref _minValue, value))
                UpdateDirtyState();
        }
    }

    public string MaxValue
    {
        get => _maxValue;
        set
        {
            if (SetProperty(ref _maxValue, value))
                UpdateDirtyState();
        }
    }

    public bool IsDirty
    {
        get => _isDirty;
        set => SetProperty(ref _isDirty, value);
    }

    public void MarkClean()
    {
        _originalMinValue = _minValue;
        _originalMaxValue = _maxValue;
        IsDirty = false;
    }

    public void Reset()
    {
        _minValue = _originalMinValue;
        _maxValue = _originalMaxValue;
        OnPropertyChanged(nameof(MinValue));
        OnPropertyChanged(nameof(MaxValue));
        IsDirty = false;
    }

    private void UpdateDirtyState()
        => IsDirty = _minValue != _originalMinValue || _maxValue != _originalMaxValue;
}
