namespace TodoListApp.Contracts.TodoTasks;

/// <summary>
/// Defines the supported lengths of task properties.
/// </summary>
public static class TodoTaskLimits
{
    /// <summary>
    /// The maximum length of a task title.
    /// </summary>
    public const int TitleMaxLength = 200;

    /// <summary>
    /// The maximum length of a task description.
    /// </summary>
    public const int DescriptionMaxLength = 2000;
}
