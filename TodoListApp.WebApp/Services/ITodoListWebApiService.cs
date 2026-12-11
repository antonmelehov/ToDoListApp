using System.Diagnostics.CodeAnalysis;
using TodoListApp.Contracts.Common;
using TodoListApp.Contracts.TodoLists;

namespace TodoListApp.WebApp.Services;

/// <summary>
/// Provides access to to-do list operations through the API.
/// </summary>
[SuppressMessage(
    "Maintainability",
    "CA1515:Consider making public types internal",
    Justification = "Injected through public MVC controller constructors.")]
public interface ITodoListWebApiService
{
    /// <summary>
    /// Gets a page of lists owned by the authenticated user.
    /// </summary>
    /// <param name="pageNumber">The page number, starting at one.</param>
    /// <param name="pageSize">The maximum number of items on the page.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The requested page of lists.</returns>
    Task<PagedResponse<TodoListResponse>> GetMyListsAsync(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a to-do list owned by the authenticated user.
    /// </summary>
    /// <param name="request">The list properties.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created list.</returns>
    Task<TodoListResponse> CreateAsync(
        CreateTodoListRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a list owned by the authenticated user.
    /// </summary>
    /// <param name="id">The list identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The list, or null if it is unavailable to the user.</returns>
    Task<TodoListResponse?> GetMyListByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates a list owned by the authenticated user.
    /// </summary>
    /// <param name="id">The list identifier.</param>
    /// <param name="request">The replacement list properties.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated list, or null if it is unavailable to the user.</returns>
    Task<TodoListResponse?> UpdateAsync(
        Guid id,
        UpdateTodoListRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a list owned by the authenticated user.
    /// </summary>
    /// <param name="id">The list identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>
    /// True if deleted; false if the list is unavailable to the user.
    /// </returns>
    Task<bool> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}
