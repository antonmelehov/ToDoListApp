using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApi.Data.Entities;

namespace TodoListApp.WebApi.Data.Repositories;

internal sealed class TodoListRepository
    : Repository<TodoListEntity>, ITodoListRepository
{
    public TodoListRepository(TodoListDbContext context)
        : base(context)
    {
    }

    public Task<IReadOnlyList<TodoListEntity>> GetPageByOwnerAsync(
        string userId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        return this.GetOwnedLists(userId)
            .OrderByDescending(list => list.CreatedAtUtc)
            .ThenBy(list => list.Id)
            .ToPageAsync(
                pageNumber,
                pageSize,
                cancellationToken);
    }

    public Task<int> CountByOwnerAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        return this.GetOwnedLists(userId)
            .CountAsync(cancellationToken);
    }

    private IQueryable<TodoListEntity> GetOwnedLists(string ownerUserId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(ownerUserId);

        return this.Entities
            .AsNoTracking()
            .Where(list => list.OwnerUserId == ownerUserId);
    }
}
