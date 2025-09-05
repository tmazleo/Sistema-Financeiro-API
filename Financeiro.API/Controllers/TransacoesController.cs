using Financeiro.Core.DTOs;
using Financeiro.Core.Entities;
using Financeiro.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Financeiro.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransacoesController : ControllerBase
{
    private readonly ITransacaoService _svc;
    public TransacoesController(ITransacaoService svc) => _svc = svc;

    [HttpGet]
    public async Task<ActionResult<List<TransacaoDto>>> List(
        [FromQuery] DateTime? inicio, [FromQuery] DateTime? fim,
        [FromQuery] int? categoriaId, [FromQuery] TipoCategoria? tipo)
        => Ok(await _svc.ListAsync(inicio, fim, categoriaId, tipo));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TransacaoDto>> GetById(int id)
    {
        var t = await _svc.GetByIdAsync(id);
        return t is null ? NotFound() : Ok(t);
    }

    [HttpPost]
    public async Task<ActionResult> Create([FromBody] TransacaoCreateDto dto)
    {
        var id = await _svc.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult> Update(int id, [FromBody] TransacaoUpdateDto dto)
    {
        await _svc.UpdateAsync(id, dto);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        await _svc.DeleteAsync(id);
        return NoContent();
    }
}
