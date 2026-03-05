using JoseSaidCastilloFlores_n20231900147_API.Models;

namespace JoseSaidCastilloFlores_n20231900147_API.Services.DomainService
{
	public class GameDomainService
	{
		public bool IsValid(Game game)
		{
			return !string.IsNullOrWhiteSpace(game.Name) &&
				   !string.IsNullOrWhiteSpace(game.Platform) &&
				   !string.IsNullOrWhiteSpace(game.Genre);
		}
	}
}