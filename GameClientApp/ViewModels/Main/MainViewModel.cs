using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GameClientApp.Interfaces.Login;
using GameClientApp.Interfaces.Services;
using GameClientApp.Models.Users;
using GameClientApp.ViewModels.Base;
using GameClientApp.ViewModels.Users;

namespace GameClientApp.ViewModels.Main;

public partial class MainViewModel : ViewModelBase
{
    private readonly IWindowService _windowService;

    [ObservableProperty] private string _windowTitle;
    [ObservableProperty] private ViewModelBase _currentView;

    public MainViewModel(IUserLoginControl loggedInUser, IWindowService windowService)
    {
        _windowService = windowService;
        _windowTitle = $"Main Panel - {loggedInUser.DisplayName}";

        switch (loggedInUser)
        {
            case SuperAdmin:
                _currentView = new SuperAdminViewModel();
                break;
            case Admin:
                _currentView = new AdminViewModel();
                break;
            case Developer:
                _currentView = new DeveloperViewModel();
                break;
            case Client:
                _currentView = new ClientViewModel();
                break;
            default:
                throw new ArgumentException("Undefined user type");
        }
    }

    [RelayCommand]
    private void Logout()
    {
        _windowService.SwitchToLoginWindow();
    }
}