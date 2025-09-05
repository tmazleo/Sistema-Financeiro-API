namespace Financeiro.Core.Entities;

public enum TipoCategoria
{
    Receita = 1,
    Despesa = 2
}
public class Categoria
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public TipoCategoria Tipo { get; set; }
    public bool Ativo { get; set; } = true;
    public ICollection<Transacao> Transacoes { get; set; } = new List<Transacao>();
}

public class Transacao
{
    public int Id { get; set; }
    public string Descricao { get; set; } = default!;
    public decimal Valor { get; set; }
    public DateTime Data { get; set; }
    public int CategoriaId { get; set; }
    public Categoria? Categoria { get; set; }
    public string? Observacoes { get; set; }
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
}
