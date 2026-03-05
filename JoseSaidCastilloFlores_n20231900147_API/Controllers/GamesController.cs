using JoseSaidCastilloFlores_n20231900147_API.Models;
using JoseSaidCastilloFlores_n20231900147_API.Services.AppService;
using JoseSaidCastilloFlores_n20231900147_API.Services.DomainService;
using Microsoft.AspNetCore.Mvc;

namespace JoseSaidCastilloFlores_n20231900147_API.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class GamesController : ControllerBase
	{
		private readonly GameAppService _appService = new GameAppService();
		private readonly GameDomainService _domainService = new GameDomainService();

		[HttpGet]
		public IActionResult GetAll() => Ok(_appService.GetAll());

		[HttpGet("{id}")]
		public IActionResult GetById(int id)
		{
			var game = _appService.GetById(id);
			if (game == null) return NotFound();
			return Ok(game);
		}

		[HttpPost]
		public IActionResult Create(Game game)
		{
			if (!_domainService.IsValid(game)) return BadRequest("Datos inválidos.");
			_appService.Add(game);
			return CreatedAtAction(nameof(GetById), new { id = game.Id }, game);
		}

		[HttpPut("{id}")]
		public IActionResult Update(int id, Game game)
		{
			if (!_domainService.IsValid(game)) return BadRequest("Datos inválidos.");
			var updated = _appService.Update(id, game);
			if (!updated) return NotFound();
			return NoContent();
		}

		[HttpDelete("{id}")]
		public IActionResult Delete(int id)
		{
			var deleted = _appService.Delete(id);
			if (!deleted) return NotFound();
			return NoContent();
		}
	}
}