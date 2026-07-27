using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Input;
using RealismPatchGenerator.Core;
using RealismPatchGenerator.Wpf.Models;
using L10n = RealismPatchGenerator.Wpf.Services;
using RpgGenerator = RealismPatchGenerator.Core.RealismPatchGenerator;

namespace RealismPatchGenerator.Wpf.ViewModels;

public sealed class MainViewModel : ObservableObject
{
    private readonly RpgGenerator _generator;
    private readonly string _basePath;

    public MainViewModel()
    {
        _basePath = FindBasePath();
        var rules = RuleSetLoader.Load(_basePath, Log);
        _generator = new RpgGenerator(_basePath, (uint)Environment.TickCount);

        GenerateCommand = new RelayCommand(GeneratePatches);
        SaveAllCommand = new RelayCommand(SaveAllRules);
        ReloadCommand = new RelayCommand(ReloadRules);
        OpenExceptionsCommand = new RelayCommand(OpenExceptions);
        BrowseOutputCommand = new RelayCommand(BrowseOutput);

        LogEntries = new ObservableCollection<string>();
        RuleCategories = new ObservableCollection<RuleCategoryNode>();
        RuleRanges = new ObservableCollection<RangeRow>();
        ExceptionOverviews = new ObservableCollection<ExceptionOverviewRow>();

        LoadRuleTree();
        LoadExceptionOverviews();
        UpdateLocalizedStatus();
    }

    // ===== PROPERTIES =====
    private string _basePathText = string.Empty;
    public string BasePathText
    {
        get => _basePathText;
        set => SetProperty(ref _basePathText, value);
    }

    private string _outputPath = string.Empty;
    public string OutputPath
    {
        get => _outputPath;
        set => SetProperty(ref _outputPath, value);
    }

    private string _seedText = string.Empty;
    public string SeedText
    {
        get => _seedText;
        set => SetProperty(ref _seedText, value);
    }

    private string _searchText = string.Empty;
    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
                ApplyFilter();
        }
    }

    private bool _onlyModified;
    public bool OnlyModified
    {
        get => _onlyModified;
        set
        {
            if (SetProperty(ref _onlyModified, value))
                ApplyFilter();
        }
    }

    private RuleCategoryNode? _selectedCategory;
    public RuleCategoryNode? SelectedCategory
    {
        get => _selectedCategory;
        set
        {
            if (SetProperty(ref _selectedCategory, value) && value != null)
                LoadRangesForCategory(value);
        }
    }

    private RangeRow? _selectedRange;
    public RangeRow? SelectedRange
    {
        get => _selectedRange;
        set
        {
            if (SetProperty(ref _selectedRange, value) && value != null)
                UpdateFieldHelp(value);
        }
    }

    private string _fieldHelpText = string.Empty;
    public string FieldHelpText
    {
        get => _fieldHelpText;
        set => SetProperty(ref _fieldHelpText, value);
    }

    private string _statusText = "READY";
    public string StatusText
    {
        get => _statusText;
        set => SetProperty(ref _statusText, value);
    }

    private int _totalRanges;
    public int TotalRanges
    {
        get => _totalRanges;
        set
        {
            if (SetProperty(ref _totalRanges, value))
                UpdateLocalizedStatus();
        }
    }

    private int _visibleRanges;
    public int VisibleRanges
    {
        get => _visibleRanges;
        set
        {
            if (SetProperty(ref _visibleRanges, value))
                UpdateLocalizedStatus();
        }
    }

    private int _dirtyCount;
    public int DirtyCount
    {
        get => _dirtyCount;
        set
        {
            if (SetProperty(ref _dirtyCount, value))
                UpdateLocalizedStatus();
        }
    }

    private int _currentLanguageIndex;
    public int CurrentLanguageIndex
    {
        get => _currentLanguageIndex;
        set
        {
            if (SetProperty(ref _currentLanguageIndex, value))
            {
                L10n.Localization.Instance.CurrentLanguage = value == 0 ? L10n.UiLanguage.Chinese : L10n.UiLanguage.English;
                UpdateLocalizedStatus();
                Log($"Language switched to {L10n.Localization.Instance.CurrentLanguage}");
            }
        }
    }

    private string _totalRangesText = string.Empty;
    public string TotalRangesText
    {
        get => _totalRangesText;
        set => SetProperty(ref _totalRangesText, value);
    }

    private string _visibleRangesText = string.Empty;
    public string VisibleRangesText
    {
        get => _visibleRangesText;
        set => SetProperty(ref _visibleRangesText, value);
    }

    private string _dirtyCountText = string.Empty;
    public string DirtyCountText
    {
        get => _dirtyCountText;
        set => SetProperty(ref _dirtyCountText, value);
    }

    private void UpdateLocalizedStatus()
    {
        TotalRangesText = string.Format(L10n.Localization.Instance["Status.Total"], TotalRanges);
        VisibleRangesText = string.Format(L10n.Localization.Instance["Status.Visible"], VisibleRanges);
        DirtyCountText = string.Format(L10n.Localization.Instance["Status.Dirty"], DirtyCount);
    }

    public ObservableCollection<string> LogEntries { get; }
    public ObservableCollection<RuleCategoryNode> RuleCategories { get; }
    public ObservableCollection<RangeRow> RuleRanges { get; }
    public ObservableCollection<ExceptionOverviewRow> ExceptionOverviews { get; }

    private List<RangeRow> _allRanges = new();

    // ===== COMMANDS =====
    public ICommand GenerateCommand { get; }
    public ICommand SaveAllCommand { get; }
    public ICommand ReloadCommand { get; }
    public ICommand OpenExceptionsCommand { get; }
    public ICommand BrowseOutputCommand { get; }

    // ===== METHODS =====

    private void LoadRuleTree()
    {
        var rules = RuleSetLoader.Load(_basePath, Log);
        RuleCategories.Clear();

        var categoryGroups = new Dictionary<string, RuleCategoryNode>
        {
            ["武器"] = new() { DisplayName = "WEAPONS", SectionKey = "weapon", CategoryGroup = "武器" },
            ["附件"] = new() { DisplayName = "ATTACHMENTS", SectionKey = "attachment", CategoryGroup = "附件" },
            ["弹药"] = new() { DisplayName = "AMMO", SectionKey = "ammo", CategoryGroup = "弹药" },
            ["装备"] = new() { DisplayName = "GEAR", SectionKey = "gear", CategoryGroup = "装备" },
        };

        if (rules.Weapon?.WeaponProfileRanges != null)
            foreach (var p in rules.Weapon.WeaponProfileRanges.Keys)
                categoryGroups["武器"].Children.Add(new() { DisplayName = p, SectionKey = "weapon", ProfileKey = p, CategoryGroup = "武器" });

        if (rules.Attachment?.ModProfileRanges != null)
            foreach (var p in rules.Attachment.ModProfileRanges.Keys)
                categoryGroups["附件"].Children.Add(new() { DisplayName = p, SectionKey = "attachment", ProfileKey = p, CategoryGroup = "附件" });

        if (rules.Ammo?.AmmoProfileRanges != null)
            foreach (var p in rules.Ammo.AmmoProfileRanges.Keys)
                categoryGroups["弹药"].Children.Add(new() { DisplayName = p, SectionKey = "ammo", ProfileKey = p, CategoryGroup = "弹药" });

        if (rules.Gear?.GearProfileRanges != null)
            foreach (var p in rules.Gear.GearProfileRanges.Keys)
                categoryGroups["装备"].Children.Add(new() { DisplayName = p, SectionKey = "gear", ProfileKey = p, CategoryGroup = "装备" });

        foreach (var kv in categoryGroups)
            RuleCategories.Add(kv.Value);

        TotalRanges = RuleCategories.Sum(c => c.Children.Count);
    }

    private void LoadRangesForCategory(RuleCategoryNode node)
    {
        _allRanges.Clear();
        var rules = RuleSetLoader.Load(_basePath, Log);

        if (string.IsNullOrEmpty(node.ProfileKey))
        {
            // Parent category selected: aggregate all child profile ranges
            foreach (var child in node.Children)
            {
                LoadRangesFromProfile(rules, child);
            }
        }
        else
        {
            LoadRangesFromProfile(rules, node);
        }

        foreach (var r in _allRanges) r.MarkClean();
        ApplyFilter();
    }

    private void LoadRangesFromProfile(RuleSet rules, RuleCategoryNode node)
    {
        if (string.IsNullOrEmpty(node.ProfileKey)) return;

        IReadOnlyDictionary<string, NumericRange>? rangeData = node.SectionKey switch
        {
            "weapon" => rules.Weapon?.WeaponProfileRanges?.GetValueOrDefault(node.ProfileKey),
            "attachment" => rules.Attachment?.ModProfileRanges?.GetValueOrDefault(node.ProfileKey),
            "ammo" => rules.Ammo?.AmmoProfileRanges?.GetValueOrDefault(node.ProfileKey),
            "gear" => rules.Gear?.GearProfileRanges?.GetValueOrDefault(node.ProfileKey),
            _ => null
        };

        if (rangeData == null) return;

        foreach (var kv in rangeData)
        {
            _allRanges.Add(new RangeRow
            {
                FieldName = kv.Key,
                Source = node.ProfileKey ?? "Default",
                PreferInt = kv.Value.PreferInt,
                MinValue = kv.Value.Min.ToString("G"),
                MaxValue = kv.Value.Max.ToString("G"),
            });
        }
    }

    private void ApplyFilter()
    {
        var filtered = _allRanges.AsEnumerable();
        if (_onlyModified) filtered = filtered.Where(r => r.IsDirty);
        if (!string.IsNullOrWhiteSpace(_searchText))
            filtered = filtered.Where(r =>
                r.FieldName.Contains(_searchText, StringComparison.OrdinalIgnoreCase) ||
                r.Source.Contains(_searchText, StringComparison.OrdinalIgnoreCase));

        RuleRanges.Clear();
        foreach (var r in filtered) RuleRanges.Add(r);
        VisibleRanges = RuleRanges.Count;
    }

    private void UpdateFieldHelp(RangeRow row)
    {
        FieldHelpText = $"Field: {row.FieldName}\nSource: {row.Source}\nRange: [{row.MinValue}, {row.MaxValue}]\nPreferInt: {row.PreferInt}";
    }

    private void GeneratePatches()
    {
        StatusText = "GENERATING...";
        Log($"Starting patch generation to: {OutputPath}");
        try
        {
            _generator.Generate(OutputPath);
            Log("All-Clear: patches generated successfully.");
            StatusText = "READY";
        }
        catch (Exception ex)
        {
            Log($"ERROR: {ex.Message}");
            StatusText = "ERROR";
        }
    }

    private void SaveAllRules()
    {
        var rules = RuleSetLoader.Load(_basePath, Log);
        RuleSetLoader.Save(_basePath, rules, Log);
        foreach (var r in _allRanges) r.MarkClean();
        DirtyCount = 0;
        Log("All rules saved.");
    }

    private void ReloadRules()
    {
        LoadRuleTree();
        _allRanges.Clear();
        RuleRanges.Clear();
        Log("Rules reloaded.");
    }

    private void OpenExceptions()
    {
        var exceptionsWindow = new ItemExceptionsWindow(_basePath);
        exceptionsWindow.Owner = System.Windows.Application.Current.MainWindow;
        exceptionsWindow.ShowDialog();
        LoadExceptionOverviews();
        Log("Exception manager closed.");
    }

    private void BrowseOutput()
    {
        var dialog = new System.Windows.Forms.FolderBrowserDialog();
        if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            OutputPath = dialog.SelectedPath;
    }

    private void LoadExceptionOverviews()
    {
        ExceptionOverviews.Clear();
        var doc = ItemExceptionStore.Load(_basePath);
        foreach (var kv in doc.Items)
        {
            ExceptionOverviews.Add(new ExceptionOverviewRow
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

    public void Log(string message)
    {
        System.Windows.Application.Current?.Dispatcher.Invoke(() =>
        {
            LogEntries.Add($"[{DateTime.Now:HH:mm:ss}] {message}");
            if (LogEntries.Count > 500) LogEntries.RemoveAt(0);
        });
    }

    private static string FindBasePath()
    {
        var dir = AppDomain.CurrentDomain.BaseDirectory;
        while (dir != null && !Directory.Exists(Path.Combine(dir, "RealismItemRules")))
            dir = Path.GetDirectoryName(dir);
        return dir ?? AppDomain.CurrentDomain.BaseDirectory;
    }
}
