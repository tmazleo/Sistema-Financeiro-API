using Financeiro.Core.Entities;
using System.Linq.Expressions;

namespace Financeiro.Core.Interfaces;

public interface ICategoriaRepository
{
    Task<Categoria?> GetByIdAsync(int id);
    Task<List<Categoria>> GetAllAsync();
    Task AddAsync(Categoria c);
    Task<bool> ExistsActiveAsync(int id);
    Task SaveAsync();
}

public interface ITransacaoRepository
{
    Task<Transacao?> GetByIdAsync(int id);
    IQueryable<Transacao> Query();
    Task AddAsync(Transacao t);
    void Update(Transacao t);
    void Remove(Transacao t);
    Task SaveAsync();
}
