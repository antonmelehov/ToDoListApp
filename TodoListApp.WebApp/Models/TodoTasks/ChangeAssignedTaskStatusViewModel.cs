using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using TodoListApp.Contracts.TodoTasks;

namespace TodoListApp.WebApp.Models.TodoTasks;

/// <summary>
/// Contains a status change and the assigned-task page settings.
/// </summary>
[SuppressMessage(
    "Maintainability",
    "CA1515:Consider making public types internal",
    Justification = "The view model must be accessible to compiled Razor views.")]
public sealed class ChangeAssignedTaskStatusViewModel
{
    /// <summary>
    /// Gets or sets the task identifier supplied by the controller.
    /// </summary>
    [BindNever]
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the requested task status.
    /// </summary>
    [Required]
    [EnumDataType(typeof(TodoTaskStatus))]
    [Display(Name = "Status")]
    public TodoTaskStatus? NewStatus { get; set; }

    /// <summary>
    /// Gets or sets the current filtering and sorting options.
    /// </summary>
    public AssignedTasksFilterViewModel Filter { get; set; } = new();

    /// <summary>
    /// Gets or sets the current page number.
    /// </summary>
    [Range(1, int.MaxValue)]
    public int PageNumber { get; set; } = 1;

    /// <summary>
    /// Gets or sets the current page size.
    /// </summary>
    [Range(1, 100)]
    public int PageSize { get; set; } = 20;
}
