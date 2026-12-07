using System;
using System.Collections.ObjectModel;
using GameClientApp.Enums;
using GameClientApp.Models.Product;

namespace GameClientApp.Interfaces.Services;

public interface IGameService
{
    ObservableCollection<Game> Games { get; }
    void AddGame(string name, GameGenre genre, Guid developerId);
}