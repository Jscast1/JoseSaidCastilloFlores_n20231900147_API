using JoseSaidCastilloFlores_n20231900147_API.Domain.Entities;
using JoseSaidCastilloFlores_n20231900147_API.Infrastructure.Repositories;
using JoseSaidCastilloFlores_n20231900147_API.Services;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JoseSaidCastilloFlores_n20231900147_API.Application
{
	public class CategoriaAppService(ICategoriaRepository repository, CategoriaDomainService domainService)
	{
		private readonly ICategoriaRepository _repository = repository;
		private readonly CategoriaDomainService _domainService = domainService;

		public async Task<List<Categoria>> GetAllAsync() => await _repository.GetAllAsync();

		public async Task AddAsync(Categoria categoria)
		{
			_domainService.ValidarCategoria(categoria);
			await _repository.AddAsync(categoria);
		}
	}
}