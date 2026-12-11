namespace TodoListApp.Contracts.TodoTasks;

/// <summary>
/// Represents a to-do task returned by the API.
/// </summary>
public sealed class TodoTaskResponse
{
    /// <summary>
    /// Gets the task identifier.
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// Gets the identifier of the containing list.
    /// </summary>
    public required Guid TodoListId { get; init; }

    /// <summary>
    /// Gets the user identifier of the task creator.
    /// </summary>
    public required string CreatedByUserId { get; init; }

    /// <summary>
    /// Gets the user identifier of the person responsible for the task.
    /// </summary>
    public required string AssigneeUserId { get; init; }

    /// <summary>
    /// Gets the task title.
    /// </summary>
    public required string Title { get; init; }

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

    /// <summary>
    /// Gets the creation time in UTC.
    /// </summary>
    public required DateTime CreatedAtUtc { get; init; }

    /// <summary>
    /// Gets the most recent update time in UTC, if updated.
    /// </summary>
    public DateTime? UpdatedAtUtc { get; init; }
}
