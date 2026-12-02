using System.ComponentModel.DataAnnotations;
using Biblioteca.Domain.Entities;

namespace Biblioteca.Web.Models.ViewModels;

public class AutorFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome.")]
    [StringLength(150, ErrorMessage = "O nome pode ter no máximo 150 caracteres.")]
    [Display(Name = "Nome")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a nacionalidade.")]
    [StringLength(80, ErrorMessage = "A nacionalidade pode ter no máximo 80 caracteres.")]
    [Display(Name = "Nacionalidade")]
    public string Nacionalidade { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a data de nascimento.")]
    [DataType(DataType.Date)]
    [Display(Name = "Data de nascimento")]
    public DateTime? DataNascimento { get; set; }

    public Autor ParaEntidade() => new()
    {
        Id = Id,
        Nome = Nome,
        Nacionalidade = Nacionalidade,
        DataNascimento = DataNascimento ?? default
    };

    public static AutorFormViewModel DeEntidade(Autor autor) => new()
    {
        Id = autor.Id,
        Nome = autor.Nome,
        Nacionalidade = autor.Nacionalidade,
        DataNascimento = autor.DataNascimento
    };
}
