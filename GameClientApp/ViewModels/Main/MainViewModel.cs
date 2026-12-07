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

    public MainViewModel(
        IUserLoginControl loggedInUser, 
        ViewModelBase initialView, 
        IWindowService windowService)
    {
        _windowService = windowService;
        _windowTitle = $"Main Panel - {loggedInUser.DisplayName}";
        _currentView = initialView;
    }

    [RelayCommand]
    private void Logout()
    {
        _windowService.SwitchToLoginWindow();
    }
}