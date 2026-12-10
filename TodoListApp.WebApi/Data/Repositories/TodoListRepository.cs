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

    public async Task<IReadOnlyList<TodoListEntity>> GetPageByOwnerAsync(
        string userId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(pageNumber, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);

        var query = this.GetOwnedLists(userId);
        var offset = ((long)pageNumber - 1) * pageSize;

        if (offset > int.MaxValue)
        {
            return [];
        }

        return await query
            .OrderByDescending(list => list.CreatedAtUtc)
            .ThenBy(list => list.Id)
            .Skip((int)offset)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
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
