namespace JoseSaidCastilloFlores_n20231900147_API.Models
{
	public class Game
	{
		public int Id { get; set; }
		public string Name { get; set; }
		public string Platform { get; set; } // Ej: Riot, Steam, Epic
		public string Genre { get; set; }    // Ej: Shooter, MOBA, RPG
	}
}