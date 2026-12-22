using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using MVC_Demo05.Contexts;
using MVC_Demo05.Entities;

namespace MVC_Demo05.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
{
    protected readonly GymDbContext Context;
    protected readonly DbSet<T> Set;

    public GenericRepository(GymDbContext context)
    {
        Context = context;
        Set = context.Set<T>();
    }

    public Task<List<T>> GetAllAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken ct = default)
    {
        var query = Set.AsNoTracking();
        if (predicate != null) query = query.Where(predicate);
        return query.ToListAsync(ct);
    }

    public Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, bool tracking = false, CancellationToken ct = default)
    {
        var query = tracking ? Set.AsQueryable() : Set.AsNoTracking();
        return query.FirstOrDefaultAsync(predicate, ct);
    }

    public async Task<bool> AddAsync(T entity, CancellationToken ct = default)
    {
        await Set.AddAsync(entity, ct);
        return await Context.SaveChangesAsync(ct) > 0;
    }

    public async Task<bool> UpdateAsync(T entity, CancellationToken ct = default)
    {
        Set.Update(entity);
        return await Context.SaveChangesAsync(ct) > 0;
    }

    public async Task<bool> DeleteAsync(T entity, CancellationToken ct = default)
    {
        Set.Remove(entity);
        return await Context.SaveChangesAsync(ct) > 0;
    }
}

