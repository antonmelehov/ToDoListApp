namespace TodoListApp.Contracts.TodoTasks;

/// <summary>
/// Contains the replacement status of a task.
/// </summary>
public sealed class ChangeTodoTaskStatusRequest
{
    /// <summary>
    /// Gets the requested task status.
    /// </summary>
    public required TodoTaskStatus Status { get; init; }
}
