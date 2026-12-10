namespace TodoListApp.Contracts.Common;

/// <summary>
/// Represents one page of a collection.
/// </summary>
/// <typeparam name="T">The type of items returned.</typeparam>
public sealed class PagedResponse<T>
{
    /// <summary>
    /// Gets the items on the requested page.
    /// </summary>
    public required IReadOnlyList<T> Items { get; init; }

    /// <summary>
    /// Gets the total number of matching items across all pages.
    /// </summary>
    public required int TotalCount { get; init; }

    /// <summary>
    /// Gets the requested page number.
    /// </summary>
    public required int PageNumber { get; init; }

    /// <summary>
    /// Gets the page size used for the request.
    /// </summary>
    public required int PageSize { get; init; }
}
