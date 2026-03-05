using JoseSaidCastilloFlores_n20231900147_API.Models;

namespace JoseSaidCastilloFlores_n20231900147_API.Services.AppService
{
	public class GameAppService
	{
		private readonly List<Game> _games;
		private int _nextId = 16;

		public GameAppService()
		{
			_games = new List<Game>
			{
				new Game { Id = 1, Name = "League of Legends", Platform = "Riot", Genre = "MOBA" },
				new Game { Id = 2, Name = "Valorant", Platform = "Riot", Genre = "Shooter" },
				new Game { Id = 3, Name = "CS:GO", Platform = "Steam", Genre = "Shooter" },
				new Game { Id = 4, Name = "Dota 2", Platform = "Steam", Genre = "MOBA" },
				new Game { Id = 5, Name = "Among Us", Platform = "Steam", Genre = "Party" },
				new Game { Id = 6, Name = "Fortnite", Platform = "Epic", Genre = "Battle Royale" },
				new Game { Id = 7, Name = "Rocket League", Platform = "Epic", Genre = "Sports" },
				new Game { Id = 8, Name = "Apex Legends", Platform = "Steam", Genre = "Battle Royale" },
				new Game { Id = 9, Name = "Minecraft", Platform = "Epic", Genre = "Sandbox" },
				new Game { Id = 10, Name = "Genshin Impact", Platform = "Epic", Genre = "RPG" },
				new Game { Id = 11, Name = "PUBG", Platform = "Steam", Genre = "Battle Royale" },
				new Game { Id = 12, Name = "Hades", Platform = "Epic", Genre = "Roguelike" },
				new Game { Id = 13, Name = "Overwatch 2", Platform = "Blizzard", Genre = "Shooter" },
				new Game { Id = 14, Name = "Diablo IV", Platform = "Blizzard", Genre = "RPG" },
				new Game { Id = 15, Name = "The Sims 4", Platform = "Steam", Genre = "Simulation" },
			};
		}

		public List<Game> GetAll() => _games;

		public Game? GetById(int id) => _games.FirstOrDefault(g => g.Id == id);

		public void Add(Game game)
		{
			game.Id = _nextId++;
			_games.Add(game);
		}

		public bool Update(int id, Game game)
		{
			var existing = GetById(id);
			if (existing == null) return false;

			existing.Name = game.Name;
			existing.Platform = game.Platform;
			existing.Genre = game.Genre;
			return true;
		}

		public bool Delete(int id)
		{
			var game = GetById(id);
			if (game == null) return false;
			_games.Remove(game);
			return true;
		}
	}
}