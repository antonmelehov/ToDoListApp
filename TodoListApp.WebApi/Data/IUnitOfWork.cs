namespace TodoListApp.WebApi.Data;

internal interface IUnitOfWork
{
    Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
