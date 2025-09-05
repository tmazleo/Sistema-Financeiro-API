using Financeiro.Core.Entities;
using Financeiro.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Financeiro.Infrastructure.Repositories;

public class CategoriaRepository : ICategoriaRepository
{
    private readonly AppDbContext _ctx;
    public CategoriaRepository(AppDbContext ctx) => _ctx = ctx;

    public Task<Categoria?> GetByIdAsync(int id) => _ctx.Categorias.FindAsync(id).AsTask();
    public Task<List<Categoria>> GetAllAsync() => _ctx.Categorias.OrderBy(c => c.Name).ToListAsync();
    public async Task AddAsync(Categoria c) => await _ctx.Categorias.AddAsync(c);
    public Task<bool> ExistsActiveAsync(int id) => _ctx.Categorias.AnyAsync(c => c.Id == id && c.Ativo);
    public Task SaveAsync() => _ctx.SaveChangesAsync();
}

public class TransacaoRepository : ITransacaoRepository
{
    private readonly AppDbContext _ctx;
    public TransacaoRepository(AppDbContext ctx) => _ctx = ctx;

    public Task<Transacao?> GetByIdAsync(int id) =>
        _ctx.Transacoes.Include(t => t.Categoria).FirstOrDefaultAsync(t => t.Id == id);

    public IQueryable<Transacao> Query() =>
        _ctx.Transacoes.AsNoTracking().Include(t => t.Categoria);

    public async Task AddAsync(Transacao t) => await _ctx.Transacoes.AddAsync(t);
    public void Update(Transacao t) => _ctx.Transacoes.Update(t);
    public void Remove(Transacao t) => _ctx.Transacoes.Remove(t);
    public Task SaveAsync() => _ctx.SaveChangesAsync();
}
