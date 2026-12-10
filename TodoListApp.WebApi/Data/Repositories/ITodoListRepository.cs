using TodoListApp.WebApi.Data.Entities;

namespace TodoListApp.WebApi.Data.Repositories;

internal interface ITodoListRepository : IRepository<TodoListEntity>
{
    Task<IReadOnlyList<TodoListEntity>> GetPageForUserAsync(
        string userId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<int> CountForUserAsync(
        string userId,
        CancellationToken cancellationToken = default);
}
