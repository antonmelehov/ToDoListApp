using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApi.Data.Entities;

namespace TodoListApp.WebApi.Data.Repositories;

internal abstract class Repository<TEntity> : IRepository<TEntity>
    where TEntity : Entity
{
    protected Repository(TodoListDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        this.Entities = context.Set<TEntity>();
    }

    protected DbSet<TEntity> Entities { get; }

    public async Task<TEntity?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await this.Entities.FindAsync([id], cancellationToken);
    }

    public void Add(TEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        _ = this.Entities.Add(entity);
    }

    public void Remove(TEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        _ = this.Entities.Remove(entity);
    }
}
