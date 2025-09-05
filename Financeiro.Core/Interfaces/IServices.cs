using Financeiro.Core.DTOs;
using Financeiro.Core.Entities;

namespace Financeiro.Core.Interfaces;

public interface ICategoriaService
{
    Task<List<CategoriaDto>> GetAllAsync();
    Task<CategoriaDto> CreateAsync(CategoriaCreateDto dto);
}

public interface ITransacaoService
{
    Task<TransacaoDto?> GetByIdAsync(int id);
    Task<List<TransacaoDto>> ListAsync(DateTime? inicio, DateTime? fim, int? categoriaId, TipoCategoria? tipo);
    Task<int> CreateAsync(TransacaoCreateDto dto);
    Task UpdateAsync(int id, TransacaoUpdateDto dto);
    Task DeleteAsync(int id);
}

public interface IRelatorioService
{
    Task<ResumoResponseDto> ResumoAsync(DateTime? inicio, DateTime? fim);
    Task<List<PorCategoriaItemDto>> PorCategoriaAsync(DateTime? inicio, DateTime? fim, TipoCategoria? tipo);
}
