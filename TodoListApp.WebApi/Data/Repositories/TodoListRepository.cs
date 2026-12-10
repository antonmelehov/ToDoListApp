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

    public async Task<IReadOnlyList<TodoListEntity>> GetPageForUserAsync(
        string userId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(pageNumber, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);

        var query = this.GetVisibleLists(userId);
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

    public Task<int> CountForUserAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        return this.GetVisibleLists(userId)
            .CountAsync(cancellationToken);
    }

    private IQueryable<TodoListEntity> GetVisibleLists(string userId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);

        return this.Entities
            .AsNoTracking()
            .Where(list =>
                list.OwnerUserId == userId
                || list.Members.Any(member => member.UserId == userId));
    }
}
