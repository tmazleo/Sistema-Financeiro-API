using Financeiro.Core.DTOs;
using Financeiro.Core.Entities;
using Financeiro.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Financeiro.Services.Services;

public class CategoriaService : ICategoriaService
{
    private readonly ICategoriaRepository _repo;
    public CategoriaService(ICategoriaRepository repo) => _repo = repo;

    public async Task<List<CategoriaDto>> GetAllAsync()
        => (await _repo.GetAllAsync())
            .Select(c => new CategoriaDto(c.Id, c.Name, c.Tipo, c.Ativo)).ToList();

    public async Task<CategoriaDto> CreateAsync(CategoriaCreateDto dto)
    {
        var c = new Categoria { Name = dto.Nome, Tipo = dto.Tipo, Ativo = dto.Ativo };
        await _repo.AddAsync(c);
        await _repo.SaveAsync();
        return new CategoriaDto(c.Id, c.Name, c.Tipo, c.Ativo);
    }
}

public class TransacaoService : ITransacaoService
{
    private readonly ITransacaoRepository _repo;
    private readonly ICategoriaRepository _catRepo;
    public TransacaoService(ITransacaoRepository repo, ICategoriaRepository catRepo)
    { _repo = repo; _catRepo = catRepo; }

    public async Task<TransacaoDto?> GetByIdAsync(int id)
    {
        var t = await _repo.GetByIdAsync(id);
        return t is null ? null : Map(t);
    }

    public async Task<List<TransacaoDto>> ListAsync(DateTime? inicio, DateTime? fim, int? categoriaId, TipoCategoria? tipo)
    {
        var q = _repo.Query();

        if (inicio.HasValue) q = q.Where(t => t.Data >= inicio.Value.Date);
        if (fim.HasValue)    q = q.Where(t => t.Data <= fim.Value.Date);
        if (categoriaId.HasValue) q = q.Where(t => t.CategoriaId == categoriaId.Value);
        if (tipo.HasValue)        q = q.Where(t => t.Categoria!.Tipo == tipo.Value);

        var list = await q.OrderByDescending(t => t.Data).ThenByDescending(t => t.Id).ToListAsync();
        return list.Select(Map).ToList();
    }

    public async Task<int> CreateAsync(TransacaoCreateDto dto)
    {
        // Validações de negócio
        if (dto.Valor <= 0) throw new ArgumentException("Valor deve ser maior que zero.");
        if (dto.Data.Date > DateTime.UtcNow.Date) throw new ArgumentException("Data não pode ser futura.");
        if (!await _catRepo.ExistsActiveAsync(dto.CategoriaId)) throw new ArgumentException("Categoria inexistente ou inativa.");
        if (string.IsNullOrWhiteSpace(dto.Descricao)) throw new ArgumentException("Descrição obrigatória.");

        var t = new Transacao
        {
            Descricao = dto.Descricao.Trim(),
            Valor = dto.Valor,
            Data = dto.Data,
            CategoriaId = dto.CategoriaId,
            Observacoes = dto.Observacoes
        };
        await _repo.AddAsync(t);
        await _repo.SaveAsync();
        return t.Id;
    }

    public async Task UpdateAsync(int id, TransacaoUpdateDto dto)
    {
        var t = await _repo.GetByIdAsync(id) ?? throw new KeyNotFoundException("Transação não encontrada.");

        if (dto.Valor <= 0) throw new ArgumentException("Valor deve ser maior que zero.");
        if (dto.Data.Date > DateTime.UtcNow.Date) throw new ArgumentException("Data não pode ser futura.");
        if (!await _catRepo.ExistsActiveAsync(dto.CategoriaId)) throw new ArgumentException("Categoria inexistente ou inativa.");
        if (string.IsNullOrWhiteSpace(dto.Descricao)) throw new ArgumentException("Descrição obrigatória.");

        t.Descricao = dto.Descricao.Trim();
        t.Valor = dto.Valor;
        t.Data = dto.Data;
        t.CategoriaId = dto.CategoriaId;
        t.Observacoes = dto.Observacoes;

        _repo.Update(t);
        await _repo.SaveAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var t = await _repo.GetByIdAsync(id) ?? throw new KeyNotFoundException("Transação não encontrada.");
        _repo.Remove(t);
        await _repo.SaveAsync();
    }

    private static TransacaoDto Map(Transacao t) =>
        new TransacaoDto(t.Id, t.Descricao, t.Valor, t.Data, t.CategoriaId, t.Categoria!.Name, t.Categoria.Tipo, t.Observacoes, t.DataCriacao);
}

public class RelatorioService : IRelatorioService
{
    private readonly ITransacaoRepository _repo;
    public RelatorioService(ITransacaoRepository repo) => _repo = repo;

    public async Task<ResumoResponseDto> ResumoAsync(DateTime? inicio, DateTime? fim)
    {
        var q = _repo.Query();
        if (inicio.HasValue) q = q.Where(t => t.Data >= inicio.Value.Date);
        if (fim.HasValue)    q = q.Where(t => t.Data <= fim.Value.Date);

        var receitas = await q.Where(t => t.Categoria!.Tipo == TipoCategoria.Receita).SumAsync(t => (decimal?)t.Valor) ?? 0m;
        var despesas = await q.Where(t => t.Categoria!.Tipo == TipoCategoria.Despesa).SumAsync(t => (decimal?)t.Valor) ?? 0m;

        return new ResumoResponseDto(inicio, fim, receitas, despesas, receitas - despesas);
    }

    public async Task<List<PorCategoriaItemDto>> PorCategoriaAsync(DateTime? inicio, DateTime? fim, TipoCategoria? tipo)
    {
        var q = _repo.Query();
        if (inicio.HasValue) q = q.Where(t => t.Data >= inicio.Value.Date);
        if (fim.HasValue)    q = q.Where(t => t.Data <= fim.Value.Date);
        if (tipo.HasValue)   q = q.Where(t => t.Categoria!.Tipo == tipo.Value);

        var dados = await q
            .GroupBy(t => new { t.CategoriaId, t.Categoria!.Name, t.Categoria.Tipo })
            .Select(g => new PorCategoriaItemDto(g.Key.CategoriaId, g.Key.Name, g.Key.Tipo, g.Sum(x => x.Valor)))
            .OrderByDescending(x => x.Total)
            .ToListAsync();

        return dados;
    }
}
