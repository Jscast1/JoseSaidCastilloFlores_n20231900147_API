using Microsoft.AspNetCore.Mvc;
using JoseSaidCastilloFlores_n20231900147_API.Application;
using JoseSaidCastilloFlores_n20231900147_API.Domain.Entities;
using System.Threading.Tasks;

[ApiController]
[Route("api/[controller]")]
public class ElementosController : ControllerBase
{
	private readonly ElementoAppService _appService;
	public ElementosController(ElementoAppService appService) => _appService = appService;

	[HttpGet]
	public async Task<IActionResult> Get() => Ok(await _appService.GetAllAsync());

	[HttpGet("{id}")]
	public async Task<IActionResult> Get(int id) => Ok(await _appService.GetByIdAsync(id));

	[HttpPost]
	public async Task<IActionResult> Post([FromBody] Elemento elemento)
	{
		await _appService.AddAsync(elemento);
		return Ok(elemento);
	}
}