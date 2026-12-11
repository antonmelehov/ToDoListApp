using System.Diagnostics.CodeAnalysis;
using TodoListApp.Contracts.Common;
using TodoListApp.Contracts.TodoLists;
using TodoListApp.Contracts.TodoTasks;

namespace TodoListApp.WebApp.Models.TodoTasks;

/// <summary>
/// Contains the information displayed on a list's task page.
/// </summary>
[SuppressMessage(
    "Maintainability",
    "CA1515:Consider making public types internal",
    Justification = "The view model must be accessible to compiled Razor views.")]
public sealed class TodoTaskListViewModel
{
    /// <summary>
    /// Gets the list containing the displayed tasks.
    /// </summary>
    public required TodoListResponse TodoList { get; init; }

    /// <summary>
    /// Gets the requested page of tasks.
    /// </summary>
    public required PagedResponse<TodoTaskResponse> Tasks { get; init; }
}
