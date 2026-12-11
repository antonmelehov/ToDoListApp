namespace TodoListApp.Contracts.TodoTasks;

/// <summary>
/// Contains the editable properties of an existing task.
/// </summary>
public sealed class UpdateTodoTaskRequest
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

    /// <summary>
    /// Gets the task status.
    /// </summary>
    public required TodoTaskStatus Status { get; init; }
}
