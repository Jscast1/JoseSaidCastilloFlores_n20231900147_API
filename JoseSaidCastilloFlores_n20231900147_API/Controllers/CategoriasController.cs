using Microsoft.AspNetCore.Mvc;
using JoseSaidCastilloFlores_n20231900147_API.Application;
using JoseSaidCastilloFlores_n20231900147_API.Domain.Entities;
using System.Threading.Tasks;

[ApiController]
[Route("api/[controller]")]
public class CategoriasController : ControllerBase
{
	private readonly CategoriaAppService _appService;
	public CategoriasController(CategoriaAppService appService) => _appService = appService;

	[HttpGet]
	public async Task<IActionResult> Get() => Ok(await _appService.GetAllAsync());

	[HttpPost]
	public async Task<IActionResult> Post([FromBody] Categoria categoria)
	{
		await _appService.AddAsync(categoria);
		return Ok(categoria);
	}
}