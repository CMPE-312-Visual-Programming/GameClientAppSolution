using System;
using CommunityToolkit.Mvvm.ComponentModel;
using GameClientApp.Interfaces.Login;
using GameClientApp.Storages.Users;
using GameClientApp.ViewModels.Base;

namespace GameClientApp.ViewModels.Login;

public partial class LoginWindowViewModel : ViewModelBase
{
    private readonly Login.LoginViewModel _loginVM;
    private readonly RegisterViewModel _registerVM;

    [ObservableProperty]
    private ViewModelBase _currentView;
    
    
    public LoginWindowViewModel(LoginViewModel loginVM, RegisterViewModel registerVM)
    {
        _loginVM = loginVM;
        _registerVM = registerVM;
        _loginVM.OnGoToRegister += () => CurrentView = _registerVM;
        _registerVM.OnGoToLogin += () => CurrentView = _loginVM;

        _currentView = loginVM;
    }

   
}