using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GameClientApp.Enums;
using GameClientApp.Interfaces.Login;
using GameClientApp.Interfaces.Services;
using GameClientApp.ViewModels.Base;

namespace GameClientApp.ViewModels.Product;

public partial class AddGameViewModel:ViewModelBase
{
    private readonly Guid _currentDeveloperID;
    private readonly IGameService _gameService;
    
    [ObservableProperty]
    private string _gameName = string.Empty;

    [ObservableProperty]
    private GameGenre _selectedGenre = GameGenre.Action;
    public IEnumerable<GameGenre> Genres => Enum.GetValues<GameGenre>();
    public ObservableCollection<Models.Product.Game> Games => _gameService.Games;
    
    public event Action? OnAddGame;
    
    public AddGameViewModel(IGameService gameService, Guid currentDeveloperID)
    {
        _gameService = gameService;
        _currentDeveloperID = currentDeveloperID;
    }

    [RelayCommand]
    private void AddGame()
    {
        if (string.IsNullOrWhiteSpace(GameName)) return;

        _gameService.AddGame(GameName, SelectedGenre, _currentDeveloperID);
        GameName = string.Empty; 
        OnAddGame?.Invoke();
    }
    
}