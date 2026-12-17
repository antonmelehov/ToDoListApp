namespace TodoListApp.Contracts.TodoTasks;

/// <summary>
/// Identifies the user who should become responsible for a task.
/// </summary>
public sealed class ReassignTodoTaskRequest
{
    /// <summary>
    /// Gets the email address of the new assignee.
    /// </summary>
    public string AssigneeEmail { get; init; } = string.Empty;
}
