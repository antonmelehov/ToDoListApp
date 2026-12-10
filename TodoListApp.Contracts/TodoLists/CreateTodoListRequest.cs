namespace TodoListApp.Contracts.TodoLists;

/// <summary>
/// Represents a request to create a to-do list.
/// </summary>
public sealed class CreateTodoListRequest
{
    /// <summary>
    /// Gets the list title.
    /// </summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>
    /// Gets the optional list description.
    /// </summary>
    public string? Description { get; init; }
}
