using JoseSaidCastilloFlores_n20231900147_API.Application;
using JoseSaidCastilloFlores_n20231900147_API.Infrastructure.Data;
using JoseSaidCastilloFlores_n20231900147_API.Infrastructure.Repositories;
using JoseSaidCastilloFlores_n20231900147_API.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ----------------------
// Configuración de SQL Server
// ----------------------
builder.Services.AddDbContext<AppDbContext>(options =>
	options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// ----------------------
// Inyección de dependencias
// ----------------------
// Repositories
builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();
builder.Services.AddScoped<IElementoRepository, ElementoRepository>();

// App Services
builder.Services.AddScoped<CategoriaAppService>();
builder.Services.AddScoped<ElementoAppService>();

// Domain Services
builder.Services.AddScoped<CategoriaDomainService>();
builder.Services.AddScoped<ElementoDomainService>();

// ----------------------
// Controllers y Swagger
// ----------------------
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ----------------------
// Middleware
// ----------------------
if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

// Mapear controllers
app.MapControllers();

// Ejecutar la app
app.Run();app.Run();