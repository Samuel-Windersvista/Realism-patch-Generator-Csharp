using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace RealismPatchGenerator.Wpf.Services;

public enum UiLanguage
{
    Chinese,
    English,
}

public sealed class Localization : INotifyPropertyChanged
{
    private static readonly Localization _instance = new();
    public static Localization Instance => _instance;

    private UiLanguage _currentLanguage = UiLanguage.Chinese;

    public UiLanguage CurrentLanguage
    {
        get => _currentLanguage;
        set
        {
            if (_currentLanguage == value) return;
            _currentLanguage = value;
            OnPropertyChanged(string.Empty);
        }
    }

    public string this[string key]
    {
        get
        {
            if (!Texts.TryGetValue(key, out var text)) return key;
            return _currentLanguage == UiLanguage.English ? text.English : text.Chinese;
        }
    }

    public static string Get(string key) => Instance[key];

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    private static readonly Dictionary<string, (string Chinese, string English)> Texts = new(StringComparer.Ordinal)
    {
        ["App.Title"] = ("SPT现实主义数值范围编辑生成器 v3.0", "SPT Realism Range Editor Generator v3.0"),
        ["Label.Data"] = ("数据目录:", "Data Root:"),
        ["Label.Output"] = ("输出路径:", "Output Path:"),
        ["Label.Seed"] = ("Seed:", "Seed:"),
        ["Label.ModifiedOnly"] = ("只看已修改项", "Modified Only"),
        ["Label.Search"] = ("搜索:", "Search:"),
        ["Label.Language"] = ("语言:", "Language:"),
        ["Language.Chinese"] = ("中文", "Chinese"),
        ["Language.English"] = ("英文", "English"),
        ["Button.Browse"] = ("选择输出路径", "Browse Output"),
        ["Button.SaveAll"] = ("保存全部", "Save All"),
        ["Button.Reload"] = ("重新加载", "Reload"),
        ["Button.Exceptions"] = ("例外物品", "Exception Items"),
        ["Button.Generate"] = ("生成补丁", "Generate"),
        ["Button.ClearSeed"] = ("清空", "Clear"),
        ["Button.UseLastSeed"] = ("填回上次", "Use Last"),
        ["Group.Navigation"] = ("规则分类", "Rule Categories"),
        ["Group.Grid"] = ("规则范围", "Rule Ranges"),
        ["Tab.FieldHelp"] = ("字段说明", "Field Help"),
        ["Tab.ExceptionsOverview"] = ("例外总览", "Exceptions Overview"),
        ["Tab.Log"] = ("运行日志", "Log"),
        ["Column.Field"] = ("字段", "Field"),
        ["Column.Min"] = ("最小值", "Min"),
        ["Column.Max"] = ("最大值", "Max"),
        ["Column.Int"] = ("整数优先", "Int"),
        ["Column.Source"] = ("来源", "Source"),
        ["Column.Enabled"] = ("启用", "Enabled"),
        ["Column.ItemId"] = ("ItemID", "ItemID"),
        ["Column.Name"] = ("名称", "Name"),
        ["Column.Fields"] = ("字段数", "Fields"),
        ["Column.FieldName"] = ("字段名", "Field Name"),
        ["Column.Value"] = ("当前值", "Value"),
        ["Status.Total"] = ("总范围项: {0}", "Total: {0}"),
        ["Status.Visible"] = ("当前显示: {0}", "Visible: {0}"),
        ["Status.Dirty"] = ("未保存修改: {0}", "Unsaved: {0}"),
        ["Status.Ready"] = ("就绪", "Ready"),
        ["Status.Generating"] = ("生成中...", "Generating..."),
        ["Status.Error"] = ("错误", "Error"),
        ["ExceptionWindow.Title"] = ("例外物品管理", "Item Exceptions Manager"),
        ["ExceptionWindow.Search"] = ("按名称搜索物品", "Search by Name"),
        ["ExceptionWindow.SearchNote"] = ("这里只搜索 output 结果", "Searches output directory results"),
        ["ExceptionWindow.SavedItems"] = ("已保存的例外物品", "Saved Items"),
        ["ExceptionWindow.FieldOverrides"] = ("字段覆盖", "Field Overrides"),
        ["ExceptionWindow.AddEditField"] = ("新增/编辑字段", "Add/Edit Field"),
        ["ExceptionWindow.FieldName"] = ("字段名", "Field Name"),
        ["ExceptionWindow.Value"] = ("字段值", "Value"),
        ["ExceptionWindow.AddUpdate"] = ("新增/修改字段", "Add/Update Field"),
        ["ExceptionWindow.Remove"] = ("删除字段", "Remove Field"),
        ["ExceptionWindow.Save"] = ("保存物品", "Save Item"),
        ["ExceptionWindow.Delete"] = ("删除物品", "Delete Item"),
        ["ExceptionWindow.ItemId"] = ("Item ID:", "Item ID:"),
        ["ExceptionWindow.Source"] = ("来源文件:", "Source File:"),
        ["ExceptionWindow.Notes"] = ("备注:", "Notes:"),
        ["ExceptionWindow.Enabled"] = ("启用", "Enabled"),
        ["Button.Go"] = ("搜索", "Search"),
    };
}
