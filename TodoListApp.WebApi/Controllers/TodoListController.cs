using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.Contracts.Common;
using TodoListApp.Contracts.TodoLists;
using TodoListApp.WebApi.Infrastructure.Validation;
using TodoListApp.WebApi.Services;

namespace TodoListApp.WebApi.Controllers;

/// <summary>
/// Provides operations for to-do lists.
/// </summary>
[ApiController]
[Authorize]
[Route("api/todolists")]
[SuppressMessage(
    "Maintainability",
    "CA1515:Consider making public types internal",
    Justification = "MVC discovers public controller classes.")]
public sealed class TodoListController : ControllerBase
{
    private const string GetByIdRouteName = "GetTodoListById";

    private readonly ITodoListDatabaseService service;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoListController"/> class.
    /// </summary>
    /// <param name="service">The to-do list application service.</param>
    public TodoListController(ITodoListDatabaseService service)
    {
        ArgumentNullException.ThrowIfNull(service);

        this.service = service;
    }

    /// <summary>
    /// Gets a page of lists owned by the authenticated user.
    /// </summary>
    /// <param name="pagination">The pagination parameters.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The requested page or an error response.</returns>
    [HttpGet]
    [ServiceFilter(typeof(RequestValidationFilter<PaginationRequest>))]
    [ProducesResponseType<PagedResponse<TodoListResponse>>(
        StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(
        StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<PagedResponse<TodoListResponse>>> GetMyListsAsync(
        [FromQuery] PaginationRequest pagination,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(pagination);

        var response = await this.service.GetMyListsAsync(
            pagination.PageNumber,
            pagination.PageSize,
            cancellationToken);

        return this.Ok(response);
    }

    /// <summary>
    /// Gets a to-do list owned by the authenticated user.
    /// </summary>
    /// <param name="id">The list identifier.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The owned list or an error response.</returns>
    [HttpGet("{id:guid}", Name = GetByIdRouteName)]
    [ProducesResponseType<TodoListResponse>(
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(
        StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(
        StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<TodoListResponse>> GetByIdAsync(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var list = await this.service.GetMyListByIdAsync(
            id,
            cancellationToken);

        if (list is null)
        {
            return this.NotFound();
        }

        return this.Ok(list);
    }

    /// <summary>
    /// Creates a to-do list owned by the authenticated user.
    /// </summary>
    /// <param name="request">The list properties.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The created list or an error response.</returns>
    [HttpPost]
    [ServiceFilter(typeof(RequestValidationFilter<CreateTodoListRequest>))]
    [ProducesResponseType<TodoListResponse>(
        StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(
        StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<TodoListResponse>> CreateAsync(
        [FromBody] CreateTodoListRequest request,
        CancellationToken cancellationToken)
    {
        var created = await this.service.CreateAsync(
            request,
            cancellationToken);

        return this.CreatedAtRoute(
            GetByIdRouteName,
            new { id = created.Id },
            created);
    }

    /// <summary>
    /// Updates a to-do list owned by the authenticated user.
    /// </summary>
    /// <param name="id">The list identifier.</param>
    /// <param name="request">The replacement list properties.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The updated list or an error response.</returns>
    [HttpPut("{id:guid}")]
    [ServiceFilter(typeof(RequestValidationFilter<UpdateTodoListRequest>))]
    [ProducesResponseType<TodoListResponse>(
        StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(
        StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(
        StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<TodoListResponse>> UpdateAsync(
        [FromRoute] Guid id,
        [FromBody] UpdateTodoListRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await this.service.UpdateAsync(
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
    /// Deletes a to-do list owned by the authenticated user.
    /// </summary>
    /// <param name="id">The list identifier.</param>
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
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var deleted = await this.service.DeleteAsync(
            id,
            cancellationToken);

        if (!deleted)
        {
            return this.NotFound();
        }

        return this.NoContent();
    }
}
