using Avalonia.Controls;
using DocAnalyzer.Gui.ViewModels;

namespace DocAnalyzer.Gui.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContextChanged += (_, _) =>
        {
            if (DataContext is ShellViewModel vm)
            {
                vm.Documents.Host = this;
            }
        };
        Closing += (_, _) => (DataContext as ShellViewModel)?.Shutdown();
    }
}
