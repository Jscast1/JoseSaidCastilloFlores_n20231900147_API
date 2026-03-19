using JoseSaidCastilloFlores_n20231900147_API.Domain.Entities;
using System;

namespace JoseSaidCastilloFlores_n20231900147_API.Services
{
	public class ElementoDomainService
	{
		public void ValidarElemento(Elemento elemento)
		{
			if (string.IsNullOrEmpty(elemento.Nombre))
				throw new Exception("El nombre del elemento no puede estar vacío.");
			if (elemento.CategoriaId <= 0)
				throw new Exception("Debe asignar una categoría válida al elemento.");
		}
	}
}