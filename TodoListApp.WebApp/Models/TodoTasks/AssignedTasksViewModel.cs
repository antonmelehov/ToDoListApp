using System.Diagnostics.CodeAnalysis;
using TodoListApp.Contracts.Common;
using TodoListApp.Contracts.TodoTasks;

namespace TodoListApp.WebApp.Models.TodoTasks;

/// <summary>
/// Contains assigned tasks and the selected filtering options.
/// </summary>
[SuppressMessage(
    "Maintainability",
    "CA1515:Consider making public types internal",
    Justification = "The view model must be accessible to compiled Razor views.")]
public sealed class AssignedTasksViewModel
{
    /// <summary>
    /// Gets the selected filtering and sorting options.
    /// </summary>
    public required AssignedTasksFilterViewModel Filter { get; init; }

    /// <summary>
    /// Gets the requested page of assigned tasks.
    /// </summary>
    public required PagedResponse<TodoTaskResponse> Tasks { get; init; }
}
