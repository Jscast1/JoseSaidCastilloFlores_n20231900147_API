using JoseSaidCastilloFlores_n20231900147_API.Domain.Entities;
using JoseSaidCastilloFlores_n20231900147_API.Infrastructure.Repositories;
using JoseSaidCastilloFlores_n20231900147_API.Services;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JoseSaidCastilloFlores_n20231900147_API.Application
{
	public class ElementoAppService
	{
		private readonly IElementoRepository _repository;
		private readonly ElementoDomainService _domainService;

		public ElementoAppService(IElementoRepository repository, ElementoDomainService domainService)
		{
			_repository = repository;
			_domainService = domainService;
		}

		public async Task<List<Elemento>> GetAllAsync() => await _repository.GetAllAsync();

		public async Task<Elemento> GetByIdAsync(int id) => await _repository.GetByIdAsync(id);

		public async Task AddAsync(Elemento elemento)
		{
			_domainService.ValidarElemento(elemento);
			await _repository.AddAsync(elemento);
		}
	}
}