using System.Diagnostics.CodeAnalysis;
using TodoListApp.Contracts.TodoTasks;

namespace TodoListApp.WebApp.Models.TodoTasks;

/// <summary>
/// Contains task details and the available management controls.
/// </summary>
[SuppressMessage(
    "Maintainability",
    "CA1515:Consider making public types internal",
    Justification = "The view model must be accessible to compiled Razor views.")]
public sealed class TodoTaskDetailsViewModel
{
    /// <summary>
    /// Gets the task being displayed.
    /// </summary>
    public required TodoTaskResponse Task { get; init; }

    /// <summary>
    /// Gets a value indicating whether the current user can manage the task.
    /// </summary>
    public required bool CanManageTask { get; init; }
}
