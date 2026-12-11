using System.Diagnostics.CodeAnalysis;

namespace TodoListApp.WebApp.Models;

/// <summary>
/// Contains pagination information and the destination for page links.
/// </summary>
[SuppressMessage(
    "Maintainability",
    "CA1515:Consider making public types internal",
    Justification = "The view model must be accessible to compiled Razor views.")]
public sealed class PaginationViewModel
{
    /// <summary>
    /// Gets the current page number.
    /// </summary>
    public required int PageNumber { get; init; }

    /// <summary>
    /// Gets the maximum number of items per page.
    /// </summary>
    public required int PageSize { get; init; }

    /// <summary>
    /// Gets the total number of matching items.
    /// </summary>
    public required int TotalCount { get; init; }

    /// <summary>
    /// Gets the destination controller name.
    /// </summary>
    public required string ControllerName { get; init; }

    /// <summary>
    /// Gets the destination action name.
    /// </summary>
    public required string ActionName { get; init; }

    /// <summary>
    /// Gets the optional resource identifier included in page links.
    /// </summary>
    public Guid? Id { get; init; }

    /// <summary>
    /// Gets the total number of pages.
    /// </summary>
    public int TotalPages => (int)Math.Ceiling(
        this.TotalCount / (double)this.PageSize);

    /// <summary>
    /// Gets additional route values preserved in pagination links.
    /// </summary>
    public IDictionary<string, string> RouteValues { get; }
        = new Dictionary<string, string>();
}
