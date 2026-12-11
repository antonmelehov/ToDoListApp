using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace TodoListApp.WebApp.Models.TodoLists;

/// <summary>
/// Represents the form used to edit a to-do list.
/// </summary>
[SuppressMessage(
    "Maintainability",
    "CA1515:Consider making public types internal",
    Justification = "Used as a parameter type by public MVC controller actions.")]
public sealed class EditTodoListViewModel
{
    /// <summary>
    /// Gets or sets the list identifier supplied by the controller.
    /// </summary>
    [BindNever]
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the list title.
    /// </summary>
    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the optional list description.
    /// </summary>
    [StringLength(2000)]
    public string? Description { get; set; }
}
