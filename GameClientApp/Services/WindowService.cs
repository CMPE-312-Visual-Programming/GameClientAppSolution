using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using GameClientApp.Interfaces.Login;
using GameClientApp.Interfaces.Services;
using GameClientApp.ViewModels.Login;
using GameClientApp.ViewModels.Main;
using GameClientApp.Views;
using Microsoft.Extensions.DependencyInjection;

namespace GameClientApp.Services;

public class WindowService : IWindowService
{
    private readonly IServiceProvider _serviceProvider;

    public WindowService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public void SwitchToMainWindow(IUserLoginControl loggedInUser)
    {
        var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
        mainWindow.DataContext = ActivatorUtilities.CreateInstance<MainViewModel>(_serviceProvider, loggedInUser);

        SwitchWindow(mainWindow);
    }

    public void SwitchToLoginWindow()
    {
        var loginWindow = _serviceProvider.GetRequiredService<LoginWindow>();
        loginWindow.DataContext = _serviceProvider.GetRequiredService<LoginWindowViewModel>();

        SwitchWindow(loginWindow);
    }

    private static void SwitchWindow(Window newWindow)
    {
        if (Application.Current?.ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime desktop)
            return;

        var oldWindow = desktop.MainWindow;
        desktop.MainWindow = newWindow;
        newWindow.Show();
        oldWindow?.Close();
    }
}