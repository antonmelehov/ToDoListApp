namespace TodoListApp.Contracts.TodoTasks;

/// <summary>
/// Contains filtering and sorting options for assigned tasks.
/// </summary>
public sealed class AssignedTasksQuery
{
    /// <summary>
    /// Gets or sets the requested status.
    /// A null value selects active tasks: NotStarted and InProgress.
    /// </summary>
    public TodoTaskStatus? Status { get; set; }

    /// <summary>
    /// Gets or sets the ordering criterion.
    /// </summary>
    public TodoTaskSortBy SortBy { get; set; } = TodoTaskSortBy.Title;
}
