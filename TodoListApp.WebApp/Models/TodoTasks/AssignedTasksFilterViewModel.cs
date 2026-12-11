using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using TodoListApp.Contracts.TodoTasks;

namespace TodoListApp.WebApp.Models.TodoTasks;

/// <summary>
/// Contains the browser's assigned-task filtering and sorting options.
/// </summary>
[SuppressMessage(
    "Maintainability",
    "CA1515:Consider making public types internal",
    Justification = "The view model must be accessible to compiled Razor views.")]
public sealed class AssignedTasksFilterViewModel
{
    /// <summary>
    /// Gets or sets the selected status, or null for active tasks.
    /// </summary>
    [EnumDataType(typeof(TodoTaskStatus))]
    public TodoTaskStatus? Status { get; set; }

    /// <summary>
    /// Gets or sets the selected ordering criterion.
    /// </summary>
    [EnumDataType(typeof(TodoTaskSortBy))]
    [Display(Name = "Sort by")]
    public TodoTaskSortBy SortBy { get; set; } = TodoTaskSortBy.Title;
}
