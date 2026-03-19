using JoseSaidCastilloFlores_n20231900147_API.Domain.Entities;
using System;

namespace JoseSaidCastilloFlores_n20231900147_API.Services
{
	public class CategoriaDomainService
	{
		public void ValidarCategoria(Categoria categoria)
		{
			if (string.IsNullOrEmpty(categoria.Nombre))
				throw new Exception("El nombre de la categoría no puede estar vacío.");
		}
	}
}