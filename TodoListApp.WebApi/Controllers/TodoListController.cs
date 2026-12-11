using System.Diagnostics.CodeAnalysis;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.Contracts.Common;
using TodoListApp.Contracts.TodoLists;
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
    private readonly ITodoListDatabaseService service;
    private readonly IValidator<PaginationRequest> paginationValidator;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoListController"/> class.
    /// </summary>
    /// <param name="service">The to-do list application service.</param>
    /// <param name="paginationValidator">The pagination validator.</param>
    public TodoListController(
        ITodoListDatabaseService service,
        IValidator<PaginationRequest> paginationValidator)
    {
        ArgumentNullException.ThrowIfNull(service);
        ArgumentNullException.ThrowIfNull(paginationValidator);

        this.service = service;
        this.paginationValidator = paginationValidator;
    }

    /// <summary>
    /// Gets a page of lists owned by the authenticated user.
    /// </summary>
    /// <param name="pagination">The pagination parameters.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The requested page or an error response.</returns>
    [HttpGet]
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

        var validation = await this.paginationValidator.ValidateAsync(
            pagination,
            cancellationToken);

        if (!validation.IsValid)
        {
            foreach (var failure in validation.Errors)
            {
                this.ModelState.AddModelError(
                    failure.PropertyName,
                    failure.ErrorMessage);
            }

            return this.ValidationProblem(this.ModelState);
        }

        var response = await this.service.GetMyListsAsync(
            pagination.PageNumber,
            pagination.PageSize,
            cancellationToken);

        return this.Ok(response);
    }
}
