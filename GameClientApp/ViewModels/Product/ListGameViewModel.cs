using System;
using System.Collections.ObjectModel;
using GameClientApp.Interfaces.Services;
using GameClientApp.ViewModels.Base;

namespace GameClientApp.ViewModels.Product;

public partial class ListGameViewModel:ViewModelBase
{
    private readonly IGameService _gameService;

    public ObservableCollection<Models.Product.Game> Games => _gameService.Games;
    
    public event Action? OnRefreshListGame;

    public ListGameViewModel(IGameService gameService)
    {
        _gameService = gameService;
        OnRefreshListGame?.Invoke();
    }
}