using System.IO;
using System.Windows;
using RealismPatchGenerator.Wpf.ViewModels;

namespace RealismPatchGenerator.Wpf;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        var vm = (MainViewModel)DataContext;
        vm.BasePathText = FindBasePath();
        vm.OutputPath = Path.Combine(vm.BasePathText, "output");
    }

    private static string FindBasePath()
    {
        var dir = AppDomain.CurrentDomain.BaseDirectory;
        while (dir != null && !Directory.Exists(Path.Combine(dir, "RealismItemRules")))
            dir = Path.GetDirectoryName(dir);
        return dir ?? AppDomain.CurrentDomain.BaseDirectory;
    }
}
