using Biblioteca.Domain.Entities;
using Biblioteca.Domain.Interfaces;
using Biblioteca.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Infrastructure.Repositories;

public class AutorRepository : Repository<Autor>, IAutorRepository
{
    public AutorRepository(BibliotecaDbContext context) : base(context)
    {
    }

    public override async Task<IEnumerable<Autor>> ListarAsync()
    {
        return await DbSet
            .AsNoTracking()
            .OrderBy(a => a.Nome)
            .ToListAsync();
    }

    public async Task<bool> ExisteAsync(int id)
    {
        return await DbSet.AnyAsync(a => a.Id == id);
    }

    public async Task<bool> PossuiLivrosAsync(int autorId)
    {
        return await Context.Livros.AnyAsync(l => l.AutorId == autorId);
    }
}
