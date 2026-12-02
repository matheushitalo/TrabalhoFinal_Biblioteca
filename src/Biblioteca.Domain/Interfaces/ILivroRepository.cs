using Biblioteca.Domain.Entities;

namespace Biblioteca.Domain.Interfaces;

public interface ILivroRepository : IRepository<Livro>
{
    Task<bool> ExisteTituloParaAutorAsync(string titulo, int autorId, int? ignorarLivroId = null);
}
