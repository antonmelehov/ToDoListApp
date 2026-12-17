using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace TodoListApp.WebApp.Models.TodoTasks;

/// <summary>
/// Contains the values submitted when reassigning a task.
/// </summary>
[SuppressMessage(
    "Maintainability",
    "CA1515:Consider making public types internal",
    Justification = "The view model must be accessible to compiled Razor views.")]
public sealed class ReassignTodoTaskViewModel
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
    /// Gets or sets the new assignee's email address.
    /// </summary>
    [Required]
    [EmailAddress]
    [Display(Name = "New assignee email")]
    public string AssigneeEmail { get; set; } = string.Empty;
}
