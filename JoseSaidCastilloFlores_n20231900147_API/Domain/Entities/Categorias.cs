using System.Collections.Generic;

namespace JoseSaidCastilloFlores_n20231900147_API.Domain.Entities
{
	public class Categoria
	{
		public int Id { get; set; }
		public string Nombre { get; set; } = string.Empty;
		public bool Activo { get; set; }

		// Relación con Elementos
		public ICollection<Elemento> Elementos { get; set; } = new List<Elemento>();
	}
}