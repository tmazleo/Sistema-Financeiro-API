using Financeiro.Core.Entities;

namespace Financeiro.Core.DTOs;

public record CategoriaCreateDto(string Nome, TipoCategoria Tipo, bool Ativo = true);
public record CategoriaDto(int Id, string Nome, TipoCategoria Tipo, bool Ativo);

public record TransacaoCreateDto(
    string Descricao, decimal Valor, DateTime Data, int CategoriaId, string? Observacoes);

public record TransacaoUpdateDto(
    string Descricao, decimal Valor, DateTime Data, int CategoriaId, string? Observacoes);

public record TransacaoDto(
    int Id, string Descricao, decimal Valor, DateTime Data,
    int CategoriaId, string CategoriaNome, TipoCategoria Tipo,
    string? Observacoes, DateTime DataCriacao);

public record ResumoResponseDto(
    DateTime? Inicio, DateTime? Fim, decimal TotalReceitas, decimal TotalDespesas, decimal Saldo);

public record PorCategoriaItemDto(int CategoriaId, string CategoriaNome, TipoCategoria Tipo, decimal Total);
