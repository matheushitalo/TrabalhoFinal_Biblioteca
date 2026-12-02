using System.ComponentModel.DataAnnotations;
using Biblioteca.Domain.Entities;

namespace Biblioteca.Web.Models.Api;

/// <summary>Payload de entrada (POST/PUT) para Livro.</summary>
public class LivroRequest
{
    [Required(ErrorMessage = "O título é obrigatório.")]
    [StringLength(200, ErrorMessage = "O título pode ter no máximo 200 caracteres.")]
    public string Titulo { get; set; } = string.Empty;

    public int AnoPublicacao { get; set; }

    public decimal Preco { get; set; }

    public int AutorId { get; set; }

    public Livro ParaEntidade() => new()
    {
        Titulo = Titulo,
        AnoPublicacao = AnoPublicacao,
        Preco = Preco,
        AutorId = AutorId
    };
}

/// <summary>Representação de saída (JSON) de um Livro.</summary>
public record LivroResponse(
    int Id,
    string Titulo,
    int AnoPublicacao,
    decimal Preco,
    int AutorId,
    string? AutorNome)
{
    public static LivroResponse DeEntidade(Livro livro) => new(
        livro.Id,
        livro.Titulo,
        livro.AnoPublicacao,
        livro.Preco,
        livro.AutorId,
        livro.Autor?.Nome);
}
