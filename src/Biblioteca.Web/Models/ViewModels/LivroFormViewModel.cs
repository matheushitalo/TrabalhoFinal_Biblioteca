using System.ComponentModel.DataAnnotations;
using Biblioteca.Domain.Entities;

namespace Biblioteca.Web.Models.ViewModels;

public class LivroFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o título.")]
    [StringLength(200, ErrorMessage = "O título pode ter no máximo 200 caracteres.")]
    [Display(Name = "Título")]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o ano de publicação.")]
    [Display(Name = "Ano de publicação")]
    public int? AnoPublicacao { get; set; }

    [Required(ErrorMessage = "Informe o preço.")]
    [Display(Name = "Preço (R$)")]
    public decimal? Preco { get; set; }

    [Required(ErrorMessage = "Selecione o autor.")]
    [Display(Name = "Autor")]
    public int? AutorId { get; set; }

    public Livro ParaEntidade() => new()
    {
        Id = Id,
        Titulo = Titulo,
        AnoPublicacao = AnoPublicacao ?? 0,
        Preco = Preco ?? 0,
        AutorId = AutorId ?? 0
    };

    public static LivroFormViewModel DeEntidade(Livro livro) => new()
    {
        Id = livro.Id,
        Titulo = livro.Titulo,
        AnoPublicacao = livro.AnoPublicacao,
        Preco = livro.Preco,
        AutorId = livro.AutorId
    };
}
