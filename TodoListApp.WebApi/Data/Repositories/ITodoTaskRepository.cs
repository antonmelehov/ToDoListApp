using TodoListApp.Contracts.TodoTasks;
using TodoListApp.WebApi.Data.Entities;

namespace TodoListApp.WebApi.Data.Repositories;

internal interface ITodoTaskRepository : IRepository<TodoTaskEntity>
{
    Task<IReadOnlyList<TodoTaskEntity>> GetPageByListAsync(
        Guid todoListId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<int> CountByListAsync(
        Guid todoListId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TodoTaskEntity>> GetPageByAssigneeAsync(
        string assigneeUserId,
        TodoTaskStatus? status,
        TodoTaskSortBy sortBy,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<int> CountByAssigneeAsync(
        string assigneeUserId,
        TodoTaskStatus? status,
        CancellationToken cancellationToken = default);
}
