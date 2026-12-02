namespace Biblioteca.Domain.Entities;

/// <summary>
/// Entidade filha do relacionamento 1:N (cada Livro pertence a um Autor).
/// </summary>
public class Livro
{
    public int Id { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public int AnoPublicacao { get; set; }

    public decimal Preco { get; set; }

    // Chave estrangeira
    public int AutorId { get; set; }

    // Navegação N:1
    public Autor? Autor { get; set; }
}
