using Microsoft.EntityFrameworkCore;
using TodoListApp.Contracts.TodoTasks;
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

    public Task<IReadOnlyList<TodoTaskEntity>> GetPageByAssigneeAsync(
        string assigneeUserId,
        TodoTaskStatus? status,
        TodoTaskSortBy sortBy,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = this.GetAssignedTasks(assigneeUserId, status);

        var orderedQuery = sortBy switch
        {
            TodoTaskSortBy.Title => query
                .OrderBy(task => task.Title)
                .ThenBy(task => task.Id),

            TodoTaskSortBy.DueDate => query
                .OrderBy(task => task.DueDate)
                .ThenBy(task => task.Id),

            _ => throw new ArgumentOutOfRangeException(
                nameof(sortBy),
                sortBy,
                "Unsupported task ordering criterion."),
        };

        return orderedQuery.ToPageAsync(
            pageNumber,
            pageSize,
            cancellationToken);
    }

    public Task<int> CountByAssigneeAsync(
        string assigneeUserId,
        TodoTaskStatus? status,
        CancellationToken cancellationToken = default)
    {
        return this.GetAssignedTasks(assigneeUserId, status)
            .CountAsync(cancellationToken);
    }

    private IQueryable<TodoTaskEntity> GetListTasks(Guid todoListId)
    {
        return this.Entities
            .AsNoTracking()
            .Where(task => task.TodoListId == todoListId);
    }

    private IQueryable<TodoTaskEntity> GetAssignedTasks(
        string assigneeUserId,
        TodoTaskStatus? status)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(assigneeUserId);

        var query = this.Entities
            .AsNoTracking()
            .Where(task => task.AssigneeUserId == assigneeUserId);

        if (status is { } selectedStatus)
        {
            return query.Where(task => task.Status == selectedStatus);
        }

        return query.Where(task =>
            task.Status == TodoTaskStatus.NotStarted
            || task.Status == TodoTaskStatus.InProgress);
    }
}
