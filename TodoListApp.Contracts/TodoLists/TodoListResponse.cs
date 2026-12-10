namespace TodoListApp.Contracts.TodoLists;

/// <summary>
/// Represents a to-do list returned by the API.
/// </summary>
public sealed class TodoListResponse
{
    /// <summary>
    /// Gets the list identifier.
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// Gets the owner's user identifier.
    /// </summary>
    public required string OwnerUserId { get; init; }

    /// <summary>
    /// Gets the list title.
    /// </summary>
    public required string Title { get; init; }

    /// <summary>
    /// Gets the optional list description.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Gets the creation time in UTC.
    /// </summary>
    public required DateTime CreatedAtUtc { get; init; }

    /// <summary>
    /// Gets the most recent update time in UTC, if updated.
    /// </summary>
    public DateTime? UpdatedAtUtc { get; init; }
}
