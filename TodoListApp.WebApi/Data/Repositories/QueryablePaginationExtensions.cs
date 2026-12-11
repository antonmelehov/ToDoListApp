using Microsoft.EntityFrameworkCore;

namespace TodoListApp.WebApi.Data.Repositories;

internal static class QueryablePaginationExtensions
{
    public static async Task<IReadOnlyList<TEntity>> ToPageAsync<TEntity>(
        this IOrderedQueryable<TEntity> query,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageNumber, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);

        var offset = ((long)pageNumber - 1) * pageSize;

        if (offset > int.MaxValue)
        {
            return [];
        }

        return await query
            .Skip((int)offset)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }
}
