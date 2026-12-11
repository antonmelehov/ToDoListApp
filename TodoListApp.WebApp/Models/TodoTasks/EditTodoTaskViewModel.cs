using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using TodoListApp.Contracts.TodoTasks;

namespace TodoListApp.WebApp.Models.TodoTasks;

/// <summary>
/// Contains the values submitted when editing a task.
/// </summary>
[SuppressMessage(
    "Maintainability",
    "CA1515:Consider making public types internal",
    Justification = "The view model must be accessible to compiled Razor views.")]
public sealed class EditTodoTaskViewModel
{
    /// <summary>
    /// Gets or sets the task identifier supplied by the controller.
    /// </summary>
    [BindNever]
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the containing list identifier supplied by the controller.
    /// </summary>
    [BindNever]
    public Guid TodoListId { get; set; }

    /// <summary>
    /// Gets or sets the task title.
    /// </summary>
    [Required]
    [StringLength(TodoTaskLimits.TitleMaxLength)]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the optional task description.
    /// </summary>
    [StringLength(TodoTaskLimits.DescriptionMaxLength)]
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the calendar date by which the task is due.
    /// </summary>
    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Due date")]
    public DateOnly? DueDate { get; set; }

    /// <summary>
    /// Gets or sets the task status.
    /// </summary>
    [Required]
    [EnumDataType(typeof(TodoTaskStatus))]
    public TodoTaskStatus? Status { get; set; }
}
