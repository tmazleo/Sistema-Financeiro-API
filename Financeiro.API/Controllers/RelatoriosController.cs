using Financeiro.Core.DTOs;
using Financeiro.Core.Entities;
using Financeiro.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Financeiro.API.Controllers;

[ApiController]
[Route("api/relatorios")]
public class RelatoriosController : ControllerBase
{
    private readonly IRelatorioService _svc;
    public RelatoriosController(IRelatorioService svc) => _svc = svc;

    [HttpGet("resumo")]
    public async Task<ActionResult<ResumoResponseDto>> Resumo([FromQuery] DateTime? inicio, [FromQuery] DateTime? fim)
        => Ok(await _svc.ResumoAsync(inicio, fim));

    [HttpGet("por-categoria")]
    public async Task<ActionResult<List<PorCategoriaItemDto>>> PorCategoria(
        [FromQuery] DateTime? inicio, [FromQuery] DateTime? fim, [FromQuery] TipoCategoria? tipo)
        => Ok(await _svc.PorCategoriaAsync(inicio, fim, tipo));
}
