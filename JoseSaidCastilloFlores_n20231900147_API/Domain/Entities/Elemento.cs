namespace JoseSaidCastilloFlores_n20231900147_API.Domain.Entities
{
	public class Elemento
	{
		public int Id { get; set; }
		public string Nombre { get; set; } = string.Empty;
		public string Descripcion { get; set; } = string.Empty;
		public bool Activo { get; set; }

		// Foreign Key
		public int CategoriaId { get; set; }
		public Categoria? Categoria { get; set; }
	}
}