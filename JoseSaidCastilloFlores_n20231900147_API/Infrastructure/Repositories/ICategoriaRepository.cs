using JoseSaidCastilloFlores_n20231900147_API.Domain.Entities;
using JoseSaidCastilloFlores_n20231900147_API.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JoseSaidCastilloFlores_n20231900147_API.Infrastructure.Repositories
{
	public interface ICategoriaRepository
	{
		Task<List<Categoria>> GetAllAsync();
		Task<Categoria?> GetByIdAsync(int id);
		Task AddAsync(Categoria categoria);
		Task UpdateAsync(Categoria categoria);
		Task DeleteAsync(int id);
	}

	public class CategoriaRepository : ICategoriaRepository
	{
		private readonly AppDbContext _context;
		public CategoriaRepository(AppDbContext context) => _context = context;

		public async Task AddAsync(Categoria categoria)
		{
			await _context.Categorias.AddAsync(categoria);
			await _context.SaveChangesAsync();
		}

		public async Task DeleteAsync(int id)
		{
			var cat = await _context.Categorias.FindAsync(id);
			if (cat != null)
			{
				_context.Categorias.Remove(cat);
				await _context.SaveChangesAsync();
			}
		}

		public async Task<List<Categoria>> GetAllAsync() =>
			await _context.Categorias.Include(c => c.Elementos).ToListAsync();

		public async Task<Categoria?> GetByIdAsync(int id) =>
			await _context.Categorias.Include(c => c.Elementos)
									 .FirstOrDefaultAsync(c => c.Id == id);

		public async Task UpdateAsync(Categoria categoria)
		{
			_context.Categorias.Update(categoria);
			await _context.SaveChangesAsync();
		}
	}
}