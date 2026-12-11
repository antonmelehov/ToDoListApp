namespace TodoListApp.Contracts.TodoTasks;

/// <summary>
/// Defines the supported ordering criteria for tasks.
/// </summary>
public enum TodoTaskSortBy
{
    /// <summary>
    /// Orders tasks by title.
    /// </summary>
    Title = 0,

    /// <summary>
    /// Orders tasks by due date.
    /// </summary>
    DueDate = 1,
}
