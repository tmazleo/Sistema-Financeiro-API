using Financeiro.Core.DTOs;
using Financeiro.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Financeiro.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriasController : ControllerBase
{
    private readonly ICategoriaService _svc;
    public CategoriasController(ICategoriaService svc) => _svc = svc;

    [HttpGet]
    public async Task<ActionResult<List<CategoriaDto>>> Get() => Ok(await _svc.GetAllAsync());

    [HttpPost]
    public async Task<ActionResult<CategoriaDto>> Post([FromBody] CategoriaCreateDto dto)
    {
        var created = await _svc.CreateAsync(dto);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }
}
