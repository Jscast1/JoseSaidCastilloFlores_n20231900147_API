using JoseSaidCastilloFlores_n20231900147_API.Domain.Entities;
using JoseSaidCastilloFlores_n20231900147_API.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JoseSaidCastilloFlores_n20231900147_API.Infrastructure.Repositories
{
	public interface IElementoRepository
	{
		Task<List<Elemento>> GetAllAsync();
		Task<Elemento?> GetByIdAsync(int id);
		Task AddAsync(Elemento elemento);
		Task UpdateAsync(Elemento elemento);
		Task DeleteAsync(int id);
	}

	public class ElementoRepository : IElementoRepository
	{
		private readonly AppDbContext _context;
		public ElementoRepository(AppDbContext context) => _context = context;

		public async Task AddAsync(Elemento elemento)
		{
			await _context.Elementos.AddAsync(elemento);
			await _context.SaveChangesAsync();
		}

		public async Task DeleteAsync(int id)
		{
			var elem = await _context.Elementos.FindAsync(id);
			if (elem != null)
			{
				_context.Elementos.Remove(elem);
				await _context.SaveChangesAsync();
			}
		}

		public async Task<List<Elemento>> GetAllAsync() =>
			await _context.Elementos.Include(e => e.Categoria).ToListAsync();

		public async Task<Elemento?> GetByIdAsync(int id) =>
			await _context.Elementos.Include(e => e.Categoria)
										.FirstOrDefaultAsync(e => e.Id == id);

		public async Task UpdateAsync(Elemento elemento)
		{
			_context.Elementos.Update(elemento);
			await _context.SaveChangesAsync();
		}
	}
}