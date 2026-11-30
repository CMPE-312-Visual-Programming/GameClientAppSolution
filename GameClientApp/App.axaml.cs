using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using GameClientApp.Interfaces.Login;
using GameClientApp.Storages.Users;
using GameClientApp.ViewModels.Main;
using GameClientApp.ViewModels.Login;
using GameClientApp.Views;

namespace GameClientApp;

public partial class App : Application
{
    private IClassicDesktopStyleApplicationLifetime? _desktop;
    private readonly UserStorage _userStorage = new();
    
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
        DataContext = new LoginWindowViewModel(_userStorage, SwitchToMainWindow)
    };
    
    private void SwitchToMainWindow(IPersonLoginControl loggedInUser)
    {
        var mainWindow = new MainWindow
        {
            DataContext = new MainViewModel(loggedInUser, SwitchToLoginWindow)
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