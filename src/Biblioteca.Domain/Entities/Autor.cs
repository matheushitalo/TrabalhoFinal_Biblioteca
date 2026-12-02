namespace Biblioteca.Domain.Entities;

/// <summary>
/// Entidade pai do relacionamento 1:N (um Autor possui vários Livros).
/// </summary>
public class Autor
{
    public int Id { get; set; }

    public string Nome { get; set; } = string.Empty;

    public string Nacionalidade { get; set; } = string.Empty;

    public DateTime DataNascimento { get; set; }

    // Navegação 1:N
    public ICollection<Livro> Livros { get; set; } = new List<Livro>();
}
