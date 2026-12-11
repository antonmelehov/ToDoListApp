namespace TodoListApp.Contracts.TodoTasks;

/// <summary>
/// Contains the properties used to create a to-do task.
/// </summary>
public sealed class CreateTodoTaskRequest
{
    /// <summary>
    /// Gets the task title.
    /// </summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>
    /// Gets the optional task description.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Gets the calendar date by which the task is due.
    /// </summary>
    public required DateOnly DueDate { get; init; }
}
