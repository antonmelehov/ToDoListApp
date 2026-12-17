namespace TodoListApp.WebApi.Data;

internal interface IUserAccountLookup
{
    Task<string?> FindUniqueUserIdByEmailAsync(
        string email,
        CancellationToken cancellationToken = default);
}
