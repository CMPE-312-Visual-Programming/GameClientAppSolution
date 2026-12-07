using System;
using GameClientApp.Enums;

namespace GameClientApp.Models.Product;

public class Game
{
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public GameGenre Genre { get; set; }
        public Guid DeveloperID { get; set; }
}