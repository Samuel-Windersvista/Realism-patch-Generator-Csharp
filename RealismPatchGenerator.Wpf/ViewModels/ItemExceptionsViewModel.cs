using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json.Nodes;
using System.Windows;
using System.Windows.Input;
using RealismPatchGenerator.Core;
using RealismPatchGenerator.Wpf.Models;

namespace RealismPatchGenerator.Wpf.ViewModels;

public sealed class ItemExceptionsViewModel : ObservableObject
{
    private readonly string _basePath;
    private ItemExceptionDocument? _document;
    private ItemExceptionEntry? _currentEntry;

    public ItemExceptionsViewModel(string basePath)
    {
        _basePath = basePath;
        _document = ItemExceptionStore.Load(basePath);

        SearchResults = new ObservableCollection<SearchResultRow>();
        SavedItems = new ObservableCollection<ExceptionOverviewRow>();
        FieldOverrides = new ObservableCollection<FieldOverrideRow>();

        SearchCommand = new RelayCommand(Search);
        SaveCommand = new RelayCommand(Save);
        DeleteCommand = new RelayCommand(Delete);
        AddFieldCommand = new RelayCommand(AddOrUpdateField);
        RemoveFieldCommand = new RelayCommand(RemoveField);
        LoadSavedItemCommand = new RelayCommand(LoadSavedItem);
    }

    private string _searchText = string.Empty;
    public string SearchText
    {
        get => _searchText;
        set => SetProperty(ref _searchText, value);
    }

    private SearchResultRow? _selectedSearchResult;
    public SearchResultRow? SelectedSearchResult
    {
        get => _selectedSearchResult;
        set
        {
            if (SetProperty(ref _selectedSearchResult, value) && value != null)
                LoadFromSearch(value);
        }
    }

    private ExceptionOverviewRow? _selectedSavedItem;
    public ExceptionOverviewRow? SelectedSavedItem
    {
        get => _selectedSavedItem;
        set
        {
            if (SetProperty(ref _selectedSavedItem, value) && value != null)
                LoadSavedItem();
        }
    }

    private FieldOverrideRow? _selectedField;
    public FieldOverrideRow? SelectedField
    {
        get => _selectedField;
        set
        {
            if (SetProperty(ref _selectedField, value) && value != null)
                PopulateFieldEditor(value);
        }
    }

    private string _itemId = string.Empty;
    public string ItemId
    {
        get => _itemId;
        set => SetProperty(ref _itemId, value);
    }

    private string _itemName = string.Empty;
    public string ItemName
    {
        get => _itemName;
        set => SetProperty(ref _itemName, value);
    }

    private string _sourceFile = string.Empty;
    public string SourceFile
    {
        get => _sourceFile;
        set => SetProperty(ref _sourceFile, value);
    }

    private bool _enabled = true;
    public bool Enabled
    {
        get => _enabled;
        set => SetProperty(ref _enabled, value);
    }

    private string _notes = string.Empty;
    public string Notes
    {
        get => _notes;
        set => SetProperty(ref _notes, value);
    }

    private string _editFieldName = string.Empty;
    public string EditFieldName
    {
        get => _editFieldName;
        set => SetProperty(ref _editFieldName, value);
    }

    private string _editFieldValue = string.Empty;
    public string EditFieldValue
    {
        get => _editFieldValue;
        set => SetProperty(ref _editFieldValue, value);
    }

    private string _guidanceText = string.Empty;
    public string GuidanceText
    {
        get => _guidanceText;
        set => SetProperty(ref _guidanceText, value);
    }

    public ObservableCollection<SearchResultRow> SearchResults { get; }
    public ObservableCollection<ExceptionOverviewRow> SavedItems { get; }
    public ObservableCollection<FieldOverrideRow> FieldOverrides { get; }
    public ObservableCollection<string> KnownFieldNames { get; } = new();

    public ICommand SearchCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand AddFieldCommand { get; }
    public ICommand RemoveFieldCommand { get; }
    public ICommand LoadSavedItemCommand { get; }

    public void Initialize()
    {
        RefreshSavedItems();
        KnownFieldNames.Clear();
        var fieldNames = ItemExceptionFieldGuardService.GetKnownFieldNames();
        foreach (var name in fieldNames)
            KnownFieldNames.Add(name);
    }

    private void Search()
    {
        SearchResults.Clear();
        var outputDir = Path.Combine(_basePath, "output");
        if (!Directory.Exists(outputDir)) return;

        var files = Directory.GetFiles(outputDir, "*.json", SearchOption.AllDirectories);
        foreach (var file in files)
        {
            try
            {
                var json = JsonNode.Parse(File.ReadAllText(file)) as JsonObject;
                if (json == null) continue;
                foreach (var kv in json)
                {
                    if (kv.Value is not JsonObject itemObj) continue;
                    var name = itemObj["Name"]?.GetValue<string>() ?? "";
                    if (!string.IsNullOrEmpty(_searchText) &&
                        !name.Contains(_searchText, StringComparison.OrdinalIgnoreCase) &&
                        !kv.Key.Contains(_searchText, StringComparison.OrdinalIgnoreCase))
                        continue;
                    SearchResults.Add(new SearchResultRow
                    {
                        Name = name,
                        ItemId = kv.Key,
                        SourceFile = Path.GetRelativePath(outputDir, file),
                    });
                }
            }
            catch { /* skip unreadable */ }
        }
    }

    private void LoadFromSearch(SearchResultRow row)
    {
        ItemId = row.ItemId;
        ItemName = row.Name;
        SourceFile = row.SourceFile;

        if (_document?.TryGetEntry(row.ItemId, out var entry) == true)
        {
            _currentEntry = entry;
            Enabled = entry.Enabled;
            Notes = entry.Notes;
            LoadFieldsFromOverrides(entry.Overrides);
        }
        else
        {
            _currentEntry = new ItemExceptionEntry
            {
                ItemId = row.ItemId,
                Name = row.Name,
                SourceFile = row.SourceFile,
            };
            Enabled = true;
            Notes = string.Empty;
            FieldOverrides.Clear();
        }
    }

    private void LoadSavedItem()
    {
        if (_selectedSavedItem == null) return;
        var entry = _document?.Items.GetValueOrDefault(_selectedSavedItem.ItemId);
        if (entry == null) return;
        _currentEntry = entry;
        ItemId = entry.ItemId;
        ItemName = entry.Name;
        SourceFile = entry.SourceFile;
        Enabled = entry.Enabled;
        Notes = entry.Notes;
        LoadFieldsFromOverrides(entry.Overrides);
    }

    private void RefreshSavedItems()
    {
        SavedItems.Clear();
        if (_document == null) return;
        foreach (var kv in _document.Items)
        {
            SavedItems.Add(new ExceptionOverviewRow
            {
                Enabled = kv.Value.Enabled,
                ItemId = kv.Key,
                Name = kv.Value.Name,
                FieldCount = kv.Value.Overrides.Count,
                SourceFile = kv.Value.SourceFile,
                Notes = kv.Value.Notes,
            });
        }
    }

    private void LoadFieldsFromOverrides(JsonObject overrides)
    {
        FieldOverrides.Clear();
        foreach (var kv in overrides)
        {
            FieldOverrides.Add(new FieldOverrideRow
            {
                FieldName = kv.Key,
                Value = kv.Value?.ToString() ?? "null",
                ValueType = InferValueType(kv.Value),
            });
        }
        foreach (var f in FieldOverrides) f.MarkClean();
    }

    private void PopulateFieldEditor(FieldOverrideRow row)
    {
        EditFieldName = row.FieldName;
        EditFieldValue = row.Value;
        GuidanceText = $"Type: {row.ValueType}";
    }

    private void AddOrUpdateField()
    {
        if (string.IsNullOrWhiteSpace(EditFieldName)) return;
        var existing = FieldOverrides.FirstOrDefault(f =>
            string.Equals(f.FieldName, EditFieldName, StringComparison.OrdinalIgnoreCase));
        if (existing != null)
        {
            existing.Value = EditFieldValue;
        }
        else
        {
            FieldOverrides.Add(new FieldOverrideRow
            {
                FieldName = EditFieldName,
                Value = EditFieldValue,
                ValueType = InferValueType(JsonNode.Parse(EditFieldValue)),
            });
        }
        GuidanceText = "Field added/updated. Click SAVE to persist.";
    }

    private void RemoveField()
    {
        if (_selectedField == null) return;
        FieldOverrides.Remove(_selectedField);
        SelectedField = null;
    }

    private void Save()
    {
        if (_currentEntry == null || string.IsNullOrWhiteSpace(ItemId)) return;

        _document ??= new ItemExceptionDocument();
        _currentEntry.Name = ItemName;
        _currentEntry.SourceFile = SourceFile;
        _currentEntry.Enabled = Enabled;
        _currentEntry.Notes = Notes;

        var overrides = new JsonObject();
        foreach (var f in FieldOverrides)
        {
            try { overrides[f.FieldName] = JsonNode.Parse(f.Value); }
            catch { overrides[f.FieldName] = f.Value; }
        }
        _currentEntry.Overrides = overrides;

        _document.Items[ItemId] = _currentEntry;
        ItemExceptionStore.Save(_basePath, _document);
        RefreshSavedItems();
        foreach (var f in FieldOverrides) f.MarkClean();
        System.Windows.MessageBox.Show("Exception item saved.", "Saved", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void Delete()
    {
        if (_currentEntry == null || string.IsNullOrWhiteSpace(ItemId)) return;
        var result = System.Windows.MessageBox.Show($"Delete exception for {ItemName}?", "Confirm",
            MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (result != MessageBoxResult.Yes) return;
        _document?.Items.Remove(ItemId);
        if (_document != null) ItemExceptionStore.Save(_basePath, _document);
        FieldOverrides.Clear();
        ItemId = string.Empty;
        ItemName = string.Empty;
        RefreshSavedItems();
    }

    private static string InferValueType(JsonNode? node) => node switch
    {
        JsonValue v when v.TryGetValue<bool>(out _) => "boolean",
        JsonValue v when v.TryGetValue<int>(out _) || v.TryGetValue<long>(out _) => "integer",
        JsonValue v when v.TryGetValue<double>(out _) => "number",
        JsonValue => "string",
        JsonObject => "object",
        JsonArray => "array",
        null => "null",
        _ => "unknown",
    };
}
