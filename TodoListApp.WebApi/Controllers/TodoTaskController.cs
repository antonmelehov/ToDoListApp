using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.Contracts.Common;
using TodoListApp.Contracts.TodoTasks;
using TodoListApp.WebApi.Infrastructure.Validation;
using TodoListApp.WebApi.Services;

namespace TodoListApp.WebApi.Controllers;

/// <summary>
/// Provides operations for tasks belonging to a to-do list.
/// </summary>
[ApiController]
[Authorize]
[Route("api/todolists/{todoListId:guid}/tasks")]
[SuppressMessage(
    "Maintainability",
    "CA1515:Consider making public types internal",
    Justification = "MVC discovers public controller classes.")]
public sealed class TodoTaskController : ControllerBase
{
    private const string GetByIdRouteName = "GetTodoTaskById";

    private readonly ITodoTaskDatabaseService service;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoTaskController"/> class.
    /// </summary>
    /// <param name="service">The task application service.</param>
    public TodoTaskController(ITodoTaskDatabaseService service)
    {
        ArgumentNullException.ThrowIfNull(service);

        this.service = service;
    }

    /// <summary>
    /// Gets a page of tasks from a list owned by the authenticated user.
    /// </summary>
    /// <param name="todoListId">The containing list identifier.</param>
    /// <param name="pagination">The pagination parameters.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The requested page or an error response.</returns>
    [HttpGet]
    [ServiceFilter(typeof(RequestValidationFilter<PaginationRequest>))]
    [ProducesResponseType<PagedResponse<TodoTaskResponse>>(
        StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(
        StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(
        StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<PagedResponse<TodoTaskResponse>>> GetMyListTasksAsync(
        [FromRoute] Guid todoListId,
        [FromQuery] PaginationRequest pagination,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(pagination);

        var response = await this.service.GetMyListTasksAsync(
            todoListId,
            pagination.PageNumber,
            pagination.PageSize,
            cancellationToken);

        if (response is null)
        {
            return this.NotFound();
        }

        return this.Ok(response);
    }

    /// <summary>
    /// Gets task details accessible to the list owner or task assignee.
    /// </summary>
    /// <param name="todoListId">The containing list identifier.</param>
    /// <param name="id">The task identifier.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The requested task or an error response.</returns>
    [HttpGet("{id:guid}", Name = GetByIdRouteName)]
    [ProducesResponseType<TodoTaskResponse>(
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(
        StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(
        StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<TodoTaskResponse>> GetByIdAsync(
        [FromRoute] Guid todoListId,
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var task = await this.service.GetMyListTaskByIdAsync(
            todoListId,
            id,
            cancellationToken);

        if (task is null)
        {
            return this.NotFound();
        }

        return this.Ok(task);
    }

    /// <summary>
    /// Creates a task in a list owned by the authenticated user.
    /// </summary>
    /// <param name="todoListId">The containing list identifier.</param>
    /// <param name="request">The task properties.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The created task or an error response.</returns>
    [HttpPost]
    [ServiceFilter(typeof(RequestValidationFilter<CreateTodoTaskRequest>))]
    [ProducesResponseType<TodoTaskResponse>(
        StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(
        StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(
        StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<TodoTaskResponse>> CreateAsync(
        [FromRoute] Guid todoListId,
        [FromBody] CreateTodoTaskRequest request,
        CancellationToken cancellationToken)
    {
        var created = await this.service.CreateAsync(
            todoListId,
            request,
            cancellationToken);

        if (created is null)
        {
            return this.NotFound();
        }

        return this.CreatedAtRoute(
            GetByIdRouteName,
            new
            {
                todoListId = created.TodoListId,
                id = created.Id,
            },
            created);
    }

    /// <summary>
    /// Deletes a task from a list owned by the authenticated user.
    /// </summary>
    /// <param name="todoListId">The containing list identifier.</param>
    /// <param name="id">The task identifier.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>No content after deletion, or an error response.</returns>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(
        StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(
        StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteAsync(
        [FromRoute] Guid todoListId,
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var deleted = await this.service.DeleteAsync(
            todoListId,
            id,
            cancellationToken);

        if (!deleted)
        {
            return this.NotFound();
        }

        return this.NoContent();
    }

    /// <summary>
    /// Updates a task in a list owned by the authenticated user.
    /// </summary>
    /// <param name="todoListId">The containing list identifier.</param>
    /// <param name="id">The task identifier.</param>
    /// <param name="request">The replacement task properties.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The updated task or an error response.</returns>
    [HttpPut("{id:guid}")]
    [ServiceFilter(typeof(RequestValidationFilter<UpdateTodoTaskRequest>))]
    [ProducesResponseType<TodoTaskResponse>(
        StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(
        StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(
        StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<TodoTaskResponse>> UpdateAsync(
        [FromRoute] Guid todoListId,
        [FromRoute] Guid id,
        [FromBody] UpdateTodoTaskRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await this.service.UpdateAsync(
            todoListId,
            id,
            request,
            cancellationToken);

        if (updated is null)
        {
            return this.NotFound();
        }

        return this.Ok(updated);
    }

    /// <summary>
    /// Gets a filtered and ordered page of tasks assigned to the authenticated user.
    /// </summary>
    /// <param name="query">The filtering and sorting options.</param>
    /// <param name="pagination">The pagination parameters.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The requested page or an error response.</returns>
    [HttpGet("~/api/tasks/assigned")]
    [ServiceFilter(typeof(RequestValidationFilter<AssignedTasksQuery>))]
    [ServiceFilter(typeof(RequestValidationFilter<PaginationRequest>))]
    [ProducesResponseType<PagedResponse<TodoTaskResponse>>(
        StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(
        StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<PagedResponse<TodoTaskResponse>>> GetMyAssignedTasksAsync(
        [FromQuery] AssignedTasksQuery query,
        [FromQuery] PaginationRequest pagination,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentNullException.ThrowIfNull(pagination);

        var response = await this.service.GetMyAssignedTasksAsync(
            query,
            pagination.PageNumber,
            pagination.PageSize,
            cancellationToken);

        return this.Ok(response);
    }

    /// <summary>
    /// Changes the status of a task assigned to the authenticated user.
    /// </summary>
    /// <param name="id">The task identifier.</param>
    /// <param name="request">The replacement status.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The updated task or an error response.</returns>
    [HttpPatch("~/api/tasks/assigned/{id:guid}/status")]
    [ServiceFilter(typeof(RequestValidationFilter<ChangeTodoTaskStatusRequest>))]
    [ProducesResponseType<TodoTaskResponse>(
        StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(
        StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(
        StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<TodoTaskResponse>> ChangeMyAssignedTaskStatusAsync(
        [FromRoute] Guid id,
        [FromBody] ChangeTodoTaskStatusRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await this.service.ChangeMyAssignedTaskStatusAsync(
            id,
            request,
            cancellationToken);

        if (updated is null)
        {
            return this.NotFound();
        }

        return this.Ok(updated);
    }

    /// <summary>
    /// Reassigns a task in a list owned by the authenticated user.
    /// </summary>
    /// <param name="todoListId">The containing list identifier.</param>
    /// <param name="id">The task identifier.</param>
    /// <param name="request">The new assignee's email address.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>No content after reassignment, or an error response.</returns>
    [HttpPatch("{id:guid}/assignee")]
    [ServiceFilter(typeof(RequestValidationFilter<ReassignTodoTaskRequest>))]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(
        StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(
        StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ReassignAsync(
        [FromRoute] Guid todoListId,
        [FromRoute] Guid id,
        [FromBody] ReassignTodoTaskRequest request,
        CancellationToken cancellationToken)
    {
        var result = await this.service.ReassignAsync(
            todoListId,
            id,
            request,
            cancellationToken);

        switch (result)
        {
            case ReassignTodoTaskResult.Success:
                return this.NoContent();

            case ReassignTodoTaskResult.TaskNotFound:
                return this.NotFound();

            case ReassignTodoTaskResult.AssigneeNotIdentified:
                this.ModelState.AddModelError(
                    nameof(ReassignTodoTaskRequest.AssigneeEmail),
                    "Enter the email address of an existing account that can be uniquely identified.");

                return this.ValidationProblem(this.ModelState);

            default:
                throw new InvalidOperationException(
                    $"Unexpected reassignment result: {result}.");
        }
    }
}
