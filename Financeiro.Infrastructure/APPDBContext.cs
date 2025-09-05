using Financeiro.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Financeiro.Infrastructure;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Transacao> Transacoes => Set<Transacao>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Categoria>(e =>
        {
            e.Property(p => p.Name).IsRequired().HasMaxLength(120);
            e.Property(p => p.Tipo).IsRequired();
            e.HasData(
                new Categoria { Id = 1, Name = "Vendas",   Tipo = TipoCategoria.Receita, Ativo = true },
                new Categoria { Id = 2, Name = "Serviços", Tipo = TipoCategoria.Receita, Ativo = true },
                new Categoria { Id = 3, Name = "Aluguel",  Tipo = TipoCategoria.Despesa, Ativo = true },
                new Categoria { Id = 4, Name = "Salários", Tipo = TipoCategoria.Despesa, Ativo = true }
            );
        });

        mb.Entity<Transacao>(e =>
        {
            e.Property(p => p.Descricao).IsRequired().HasMaxLength(200);
            e.Property(p => p.Valor).HasColumnType("decimal(18,2)");
            e.HasOne(t => t.Categoria)
             .WithMany(c => c.Transacoes)
             .HasForeignKey(t => t.CategoriaId)
             .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
