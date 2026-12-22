using cinemaTickets.Models;
using Microsoft.EntityFrameworkCore;

namespace cinemaTickets.Data.Services;

public class EntityService<T>(ApplicationDbContext db, ILogger logger) : IEntityService<T>
    where T : class, IEntity
{
    public virtual async Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await db.Set<T>().AsNoTracking().ToListAsync(cancellationToken);
    }

    public virtual Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return db.Set<T>().AsNoTracking().FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    }

    public async Task AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        await db.Set<T>().AddAsync(entity, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Added {EntityType} {Id}", typeof(T).Name, entity.Id);
    }

    public virtual async Task<bool> UpdateAsync(int id, T entity, CancellationToken cancellationToken = default)
    {
        var existing = await db.Set<T>().FindAsync([id], cancellationToken);
        if (existing is null)
            return false;

        entity.Id = id;
        db.Entry(existing).CurrentValues.SetValues(entity);
        await db.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Updated {EntityType} {Id}", typeof(T).Name, id);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var existing = await db.Set<T>().FindAsync([id], cancellationToken);
        if (existing is null)
            return false;

        db.Set<T>().Remove(existing);
        await db.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Deleted {EntityType} {Id}", typeof(T).Name, id);
        return true;
    }
}
