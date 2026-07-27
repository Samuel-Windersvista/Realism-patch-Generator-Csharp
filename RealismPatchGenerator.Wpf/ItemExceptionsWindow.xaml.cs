using System.Windows;
using RealismPatchGenerator.Wpf.ViewModels;

namespace RealismPatchGenerator.Wpf;

public partial class ItemExceptionsWindow : Window
{
    public ItemExceptionsWindow(string basePath)
    {
        InitializeComponent();
        DataContext = new ItemExceptionsViewModel(basePath);
        Loaded += (s, e) => ((ItemExceptionsViewModel)DataContext).Initialize();
    }
}
