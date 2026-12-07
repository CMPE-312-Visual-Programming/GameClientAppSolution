using System;
using System.Collections.ObjectModel;
using GameClientApp.Enums;
using GameClientApp.Interfaces.Services;
using GameClientApp.Models.Product;

namespace GameClientApp.Services;

public class GameService : IGameService
{
    public ObservableCollection<Game> Games { get; } = new();

    public void AddGame(string name, GameGenre genre, Guid developerID)
    {
        if (string.IsNullOrWhiteSpace(name)) return;

        Games.Add(new Game
        {
            Name = name.Trim(),
            Genre = genre,
            DeveloperID = developerID
        });
    }
}