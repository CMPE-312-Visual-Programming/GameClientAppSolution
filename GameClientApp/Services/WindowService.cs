using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using GameClientApp.Interfaces.Login;
using GameClientApp.Interfaces.Services;
using GameClientApp.Models.Users;
using GameClientApp.ViewModels.Base;
using GameClientApp.ViewModels.Login;
using GameClientApp.ViewModels.Main;
using GameClientApp.ViewModels.Product;
using GameClientApp.ViewModels.Users;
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
        ViewModelBase initialView;
        switch (loggedInUser)
        {
            case SuperAdmin:
                initialView = _serviceProvider.GetRequiredService<SuperAdminViewModel>();
                break;
            case Admin:
                initialView = _serviceProvider.GetRequiredService<AdminViewModel>();
                break; 
            case  Developer dev:
                initialView = CreateDeveloperViewModel(dev.UserId);
                break;
            case Client:
                initialView = _serviceProvider.GetRequiredService<ClientViewModel>();
                break;
            default: throw new ArgumentException("Undefined user type");
                break;
        };

        var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
        mainWindow.DataContext = ActivatorUtilities.CreateInstance<MainViewModel>(
            _serviceProvider, 
            loggedInUser, 
            initialView);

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
    
    private DeveloperViewModel CreateDeveloperViewModel(Guid developerId)
    {
        var addGameVM = ActivatorUtilities.CreateInstance<AddGameViewModel>(_serviceProvider, developerId);
        return ActivatorUtilities.CreateInstance<DeveloperViewModel>(_serviceProvider, addGameVM);
    }
}