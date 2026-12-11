using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace TodoListApp.WebApp.Models.TodoLists;

/// <summary>
/// Represents the form used to create a to-do list.
/// </summary>
[SuppressMessage(
    "Maintainability",
    "CA1515:Consider making public types internal",
    Justification = "Used as a parameter type by public MVC controller actions.")]
public sealed class CreateTodoListViewModel
{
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
