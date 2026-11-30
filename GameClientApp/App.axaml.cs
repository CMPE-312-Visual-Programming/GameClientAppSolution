using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using GameClientApp.Interfaces.Login;
using GameClientApp.Interfaces.Services;
using GameClientApp.Interfaces.Storage;
using GameClientApp.Services;
using GameClientApp.Storages.Users;
using GameClientApp.ViewModels.Main;
using GameClientApp.ViewModels.Login;
using GameClientApp.Views;
using Microsoft.Extensions.DependencyInjection;

namespace GameClientApp;

public partial class App : Application
{
    public IServiceProvider? Services { get; private set; }
    
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        ServiceCollection collection = new ServiceCollection();
        ConfigureServices(collection);
        Services = collection.BuildServiceProvider();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var loginWindow = Services.GetRequiredService<LoginWindow>();
            loginWindow.DataContext = Services.GetRequiredService<LoginWindowViewModel>();
            desktop.MainWindow = loginWindow;
        }

        base.OnFrameworkInitializationCompleted();
    }
    
    private static void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton<IUserStorage, UserStorage>();
        services.AddSingleton<IWindowService, WindowService>();
        services.AddTransient<LoginWindowViewModel>();
        services.AddTransient<LoginViewModel>();
        services.AddTransient<RegisterViewModel>();
        services.AddTransient<LoginWindow>();
        services.AddTransient<MainWindow>();
    }
}