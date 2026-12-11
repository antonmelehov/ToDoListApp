using System.Diagnostics.CodeAnalysis;
using TodoListApp.Contracts.Common;
using TodoListApp.Contracts.TodoTasks;

namespace TodoListApp.WebApi.Services;

/// <summary>
/// Provides application operations for to-do tasks.
/// </summary>
[SuppressMessage(
    "Maintainability",
    "CA1515:Consider making public types internal",
    Justification = "The service interface is injected through public MVC controller constructors.")]
public interface ITodoTaskDatabaseService
{
    /// <summary>
    /// Gets a page of tasks from a list owned by the current user.
    /// </summary>
    /// <param name="todoListId">The containing list identifier.</param>
    /// <param name="pageNumber">The requested page number.</param>
    /// <param name="pageSize">The maximum number of tasks to return.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>
    /// The task page, or null when the list does not exist
    /// or is not owned by the current user.
    /// </returns>
    Task<PagedResponse<TodoTaskResponse>?> GetMyListTasksAsync(
        Guid todoListId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);
}
