using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using GameClientApp.ViewModels.Main;
using GameClientApp.ViewModels.Login;
using GameClientApp.Views;

namespace GameClientApp;

public partial class App : Application
{
    
    private IClassicDesktopStyleApplicationLifetime? _desktop;
    
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            _desktop = desktop;
            _desktop.MainWindow = CreateLoginWindow();
        }

        base.OnFrameworkInitializationCompleted();
    }
    
    private LoginWindow CreateLoginWindow() => new()
    {
        DataContext = new LoginWindowViewModel(SwitchToMainWindow)
    };

    private void SwitchToMainWindow()
    {
        var mainWindow = new MainWindow
        {
            DataContext = new MainViewModel(SwitchToLoginWindow)
        };

        SwitchWindow(mainWindow);
    }

    private void SwitchToLoginWindow()
    {
        SwitchWindow(CreateLoginWindow());
    }

    private void SwitchWindow(Window newWindow)
    {
        if (_desktop is null)
            return;

        var oldWindow = _desktop.MainWindow;
        _desktop.MainWindow = newWindow;
        newWindow.Show();
        oldWindow?.Close();
    }
}