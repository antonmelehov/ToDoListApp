using System.Diagnostics.CodeAnalysis;
using TodoListApp.Contracts.Common;
using TodoListApp.Contracts.TodoTasks;

namespace TodoListApp.WebApp.Services;

/// <summary>
/// Provides access to task operations in the web API.
/// </summary>
[SuppressMessage(
    "Maintainability",
    "CA1515:Consider making public types internal",
    Justification = "The service interface is injected through public MVC controller constructors.")]
public interface ITodoTaskWebApiService
{
    /// <summary>
    /// Gets a page of tasks from a list owned by the current user.
    /// </summary>
    /// <param name="todoListId">The containing list identifier.</param>
    /// <param name="pageNumber">The requested page number.</param>
    /// <param name="pageSize">The maximum number of tasks to return.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>
    /// The task page, or null when the list is unavailable to the current user.
    /// </returns>
    Task<PagedResponse<TodoTaskResponse>?> GetMyListTasksAsync(
        Guid todoListId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a task from a list owned by the current user.
    /// </summary>
    /// <param name="todoListId">The containing list identifier.</param>
    /// <param name="id">The task identifier.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>
    /// The task, or null when the task or containing list is unavailable.
    /// </returns>
    Task<TodoTaskResponse?> GetMyListTaskByIdAsync(
        Guid todoListId,
        Guid id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a task in a list owned by the current user.
    /// </summary>
    /// <param name="todoListId">The containing list identifier.</param>
    /// <param name="request">The task properties.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>
    /// The created task, or null when the containing list is unavailable.
    /// </returns>
    Task<TodoTaskResponse?> CreateAsync(
        Guid todoListId,
        CreateTodoTaskRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a task from a list owned by the current user.
    /// </summary>
    /// <param name="todoListId">The containing list identifier.</param>
    /// <param name="id">The task identifier.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>
    /// True when deleted; otherwise, false when the list or task is unavailable.
    /// </returns>
    Task<bool> DeleteAsync(
        Guid todoListId,
        Guid id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates a task in a list owned by the current user.
    /// </summary>
    /// <param name="todoListId">The containing list identifier.</param>
    /// <param name="id">The task identifier.</param>
    /// <param name="request">The replacement task properties.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>
    /// The updated task, or null when the list or task is unavailable.
    /// </returns>
    Task<TodoTaskResponse?> UpdateAsync(
        Guid todoListId,
        Guid id,
        UpdateTodoTaskRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a filtered and ordered page of tasks assigned to the current user.
    /// </summary>
    /// <param name="query">The filtering and sorting options.</param>
    /// <param name="pageNumber">The requested page number.</param>
    /// <param name="pageSize">The maximum number of tasks to return.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The requested page of assigned tasks.</returns>
    Task<PagedResponse<TodoTaskResponse>> GetMyAssignedTasksAsync(
        AssignedTasksQuery query,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Changes the status of a task assigned to the current user.
    /// </summary>
    /// <param name="id">The task identifier.</param>
    /// <param name="request">The replacement status.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>
    /// The updated task, or null when the task is unavailable to the assignee.
    /// </returns>
    Task<TodoTaskResponse?> ChangeMyAssignedTaskStatusAsync(
        Guid id,
        ChangeTodoTaskStatusRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Reassigns a task in a list owned by the current user.
    /// </summary>
    /// <param name="todoListId">The containing list identifier.</param>
    /// <param name="id">The task identifier.</param>
    /// <param name="request">The new assignee's email address.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>
    /// True when the reassignment succeeds, or false when the task is unavailable.
    /// </returns>
    Task<bool> ReassignAsync(
        Guid todoListId,
        Guid id,
        ReassignTodoTaskRequest request,
        CancellationToken cancellationToken = default);
}
