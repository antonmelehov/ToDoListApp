namespace TodoListApp.WebApi.Data;

internal sealed class UnitOfWork : IUnitOfWork
{
    private readonly TodoListDbContext context;

    public UnitOfWork(TodoListDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        this.context = context;
    }

    public Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return this.context.SaveChangesAsync(cancellationToken);
    }
}
