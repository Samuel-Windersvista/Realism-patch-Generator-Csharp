using System.Windows;
using System.Windows.Controls;

namespace RealismPatchGenerator.Wpf.Helpers;

public static class TreeViewHelper
{
    public static readonly DependencyProperty SelectedItemProperty =
        DependencyProperty.RegisterAttached(
            "SelectedItem",
            typeof(object),
            typeof(TreeViewHelper),
            new FrameworkPropertyMetadata(
                null,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                OnSelectedItemChanged));

    public static object? GetSelectedItem(DependencyObject obj) => obj.GetValue(SelectedItemProperty);
    public static void SetSelectedItem(DependencyObject obj, object? value) => obj.SetValue(SelectedItemProperty, value);

    private static void OnSelectedItemChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not System.Windows.Controls.TreeView tv)
            return;

        tv.SelectedItemChanged -= OnTreeViewSelectedItemChanged;
        tv.SelectedItemChanged += OnTreeViewSelectedItemChanged;

        if (e.NewValue is not null && tv.ItemContainerGenerator.ContainerFromItem(e.NewValue) is TreeViewItem tvi)
        {
            tvi.IsSelected = true;
        }
    }

    private static void OnTreeViewSelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
    {
        if (sender is System.Windows.Controls.TreeView tv)
        {
            SetSelectedItem(tv, e.NewValue);
        }
    }
}
