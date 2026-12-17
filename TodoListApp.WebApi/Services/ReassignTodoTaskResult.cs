namespace TodoListApp.WebApi.Services;

/// <summary>
/// Describes the outcome of a task reassignment.
/// </summary>
public enum ReassignTodoTaskResult
{
    /// <summary>
    /// The task is assigned to the requested account.
    /// </summary>
    Success,

    /// <summary>
    /// The task is unavailable in the specified list to the current user.
    /// </summary>
    TaskNotFound,

    /// <summary>
    /// The email does not identify exactly one account.
    /// </summary>
    AssigneeNotIdentified,
}
