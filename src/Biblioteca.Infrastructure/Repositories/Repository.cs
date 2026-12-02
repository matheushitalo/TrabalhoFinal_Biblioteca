using Biblioteca.Domain.Interfaces;
using Biblioteca.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Infrastructure.Repositories;

/// <summary>
/// Implementação genérica do Repository Pattern com EF Core.
/// </summary>
public class Repository<T> : IRepository<T> where T : class
{
    protected readonly BibliotecaDbContext Context;
    protected readonly DbSet<T> DbSet;

    public Repository(BibliotecaDbContext context)
    {
        Context = context;
        DbSet = context.Set<T>();
    }

    public virtual async Task<IEnumerable<T>> ListarAsync()
    {
        return await DbSet.AsNoTracking().ToListAsync();
    }

    public virtual async Task<T?> ObterPorIdAsync(int id)
    {
        return await DbSet.FindAsync(id);
    }

    public virtual async Task AdicionarAsync(T entidade)
    {
        await DbSet.AddAsync(entidade);
        await Context.SaveChangesAsync();
    }

    public virtual async Task AtualizarAsync(T entidade)
    {
        // Se a entidade já está sendo rastreada, basta salvar as alterações
        if (Context.Entry(entidade).State == EntityState.Detached)
        {
            DbSet.Update(entidade);
        }

        await Context.SaveChangesAsync();
    }

    public virtual async Task RemoverAsync(T entidade)
    {
        DbSet.Remove(entidade);
        await Context.SaveChangesAsync();
    }
}
