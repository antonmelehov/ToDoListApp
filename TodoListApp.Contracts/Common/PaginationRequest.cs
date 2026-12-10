namespace TodoListApp.Contracts.Common;

/// <summary>
/// Represents pagination parameters for a collection request.
/// </summary>
public sealed class PaginationRequest
{
    /// <summary>
    /// Gets or sets the page number, starting at one.
    /// </summary>
    public int PageNumber { get; set; } = 1;

    /// <summary>
    /// Gets or sets the maximum number of items on a page.
    /// </summary>
    public int PageSize { get; set; } = 20;
}
