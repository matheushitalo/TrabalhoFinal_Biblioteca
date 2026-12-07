using Biblioteca.Domain.Entities;
using Biblioteca.Domain.Interfaces;
using Biblioteca.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Infrastructure.Repositories;

public class LivroRepository : Repository<Livro>, ILivroRepository
{
    public LivroRepository(BibliotecaDbContext context) : base(context)
    {
    }

    public override async Task<IEnumerable<Livro>> ListarAsync()
    {
        return await DbSet
            .AsNoTracking()
            .Include(l => l.Autor)
            .OrderBy(l => l.Titulo)
            .ToListAsync();
    }

    public override async Task<Livro?> ObterPorIdAsync(int id)
    {
        return await DbSet
            .Include(l => l.Autor)
            .FirstOrDefaultAsync(l => l.Id == id);
    }

    public async Task<bool> ExisteTituloParaAutorAsync(string titulo, int autorId, int? ignorarLivroId = null)
    {
        var tituloNormalizado = titulo.Trim().ToLower();

        return await DbSet.AnyAsync(l =>
            l.AutorId == autorId &&
            l.Titulo.ToLower() == tituloNormalizado &&
            (ignorarLivroId == null || l.Id != ignorarLivroId));
    }
}
