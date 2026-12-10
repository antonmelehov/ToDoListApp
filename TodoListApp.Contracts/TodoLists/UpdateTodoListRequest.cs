namespace TodoListApp.Contracts.TodoLists;

/// <summary>
/// Represents a request to update a to-do list.
/// </summary>
public sealed class UpdateTodoListRequest
{
    /// <summary>
    /// Gets the replacement list title.
    /// </summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>
    /// Gets the replacement list description.
    /// </summary>
    public string? Description { get; init; }
}
