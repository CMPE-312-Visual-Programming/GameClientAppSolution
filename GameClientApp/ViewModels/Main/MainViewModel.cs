using System;
using CommunityToolkit.Mvvm.ComponentModel;
using GameClientApp.Interfaces.Login;
using GameClientApp.Models.Users;
using GameClientApp.ViewModels.Base;
using GameClientApp.ViewModels.Users;

namespace GameClientApp.ViewModels.Main;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty] private string _windowTitle;
    [ObservableProperty] private ViewModelBase _currentView;

    
    public MainViewModel(IPersonLoginControl loggedInUser, Action onLogout)
    {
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
}