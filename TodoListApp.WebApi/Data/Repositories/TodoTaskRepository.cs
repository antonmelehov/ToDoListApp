using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApi.Data.Entities;

namespace TodoListApp.WebApi.Data.Repositories;

internal sealed class TodoTaskRepository
    : Repository<TodoTaskEntity>, ITodoTaskRepository
{
    public TodoTaskRepository(TodoListDbContext context)
        : base(context)
    {
    }

    public Task<IReadOnlyList<TodoTaskEntity>> GetPageByListAsync(
        Guid todoListId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        return this.GetListTasks(todoListId)
            .OrderByDescending(task => task.CreatedAtUtc)
            .ThenBy(task => task.Id)
            .ToPageAsync(
                pageNumber,
                pageSize,
                cancellationToken);
    }

    public Task<int> CountByListAsync(
        Guid todoListId,
        CancellationToken cancellationToken = default)
    {
        return this.GetListTasks(todoListId)
            .CountAsync(cancellationToken);
    }

    private IQueryable<TodoTaskEntity> GetListTasks(Guid todoListId)
    {
        return this.Entities
            .AsNoTracking()
            .Where(task => task.TodoListId == todoListId);
    }
}
