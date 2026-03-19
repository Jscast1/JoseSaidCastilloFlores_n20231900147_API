using System.Reflection.Emit;
using JoseSaidCastilloFlores_n20231900147_API.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace JoseSaidCastilloFlores_n20231900147_API.Infrastructure.Data
{
	public class AppDbContext : DbContext
	{
		public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

		public DbSet<Categoria> Categorias { get; set; }
		public DbSet<Elemento> Elementos { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<Elemento>()
				.HasOne(e => e.Categoria)
				.WithMany(c => c.Elementos)
				.HasForeignKey(e => e.CategoriaId);
		}
	}
}