using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using DocAnalyzer.Gui.ViewModels;
using DocAnalyzer.Gui.Views;

namespace DocAnalyzer.Gui;

public partial class App : Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        AppErrors.InstallUiHandler();
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            desktop.MainWindow = new MainWindow { DataContext = new ShellViewModel() };
        base.OnFrameworkInitializationCompleted();
    }
}
