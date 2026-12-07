using System.ComponentModel.DataAnnotations;
using Biblioteca.Domain.Entities;

namespace Biblioteca.Web.Models.Api;

public class AutorRequest
{
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(150, ErrorMessage = "O nome pode ter no máximo 150 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "A nacionalidade é obrigatória.")]
    [StringLength(80, ErrorMessage = "A nacionalidade pode ter no máximo 80 caracteres.")]
    public string Nacionalidade { get; set; } = string.Empty;

    public DateOnly DataNascimento { get; set; }

    public Autor ParaEntidade() => new()
    {
        Nome = Nome,
        Nacionalidade = Nacionalidade,
        DataNascimento = DataNascimento.ToDateTime(TimeOnly.MinValue)
    };
}

public record AutorResponse(int Id, string Nome, string Nacionalidade, DateOnly DataNascimento)
{
    public static AutorResponse DeEntidade(Autor autor) => new(
        autor.Id,
        autor.Nome,
        autor.Nacionalidade,
        DateOnly.FromDateTime(autor.DataNascimento));
}

public record ErroResponse(string Erro);
