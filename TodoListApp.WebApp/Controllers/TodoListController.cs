using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Services;

namespace TodoListApp.WebApp.Controllers;

/// <summary>
/// Provides browser pages for managing to-do lists.
/// </summary>
[Authorize]
[SuppressMessage(
    "Maintainability",
    "CA1515:Consider making public types internal",
    Justification = "MVC discovers public controller classes.")]
public sealed partial class TodoListController : Controller
{
    private readonly ITodoListWebApiService service;
    private readonly ILogger<TodoListController> logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoListController"/> class.
    /// </summary>
    /// <param name="service">The to-do list API client.</param>
    /// <param name="logger">The controller logger.</param>
    public TodoListController(
        ITodoListWebApiService service,
        ILogger<TodoListController> logger)
    {
        ArgumentNullException.ThrowIfNull(service);
        ArgumentNullException.ThrowIfNull(logger);

        this.service = service;
        this.logger = logger;
    }

    /// <summary>
    /// Displays lists owned by the authenticated user.
    /// </summary>
    /// <param name="pageNumber">The requested page number.</param>
    /// <param name="pageSize">The maximum number of items on the page.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The list page or an error response.</returns>
    [HttpGet]
    public async Task<IActionResult> Index(
        [FromQuery, Range(1, int.MaxValue)] int pageNumber = 1,
        [FromQuery, Range(1, 100)] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState);
        }

        try
        {
            var page = await this.service.GetMyListsAsync(
                pageNumber,
                pageSize,
                cancellationToken);

            return this.View(page);
        }
        catch (HttpRequestException exception)
        {
            LogApiFailure(
                this.logger,
                exception,
                this.HttpContext.TraceIdentifier);

            var statusCode = exception.StatusCode.HasValue
                ? StatusCodes.Status502BadGateway
                : StatusCodes.Status503ServiceUnavailable;

            return this.ShowApiError(statusCode);
        }
        catch (OperationCanceledException exception)
            when (!cancellationToken.IsCancellationRequested)
        {
            LogApiFailure(
                this.logger,
                exception,
                this.HttpContext.TraceIdentifier);

            return this.ShowApiError(
                StatusCodes.Status504GatewayTimeout);
        }
    }

    [LoggerMessage(
        EventId = 2000,
        Level = LogLevel.Warning,
        Message = "Could not load to-do lists from the API. TraceId: {TraceId}")]
    private static partial void LogApiFailure(
        ILogger logger,
        Exception exception,
        string traceId);

    private ViewResult ShowApiError(int statusCode)
    {
        this.Response.StatusCode = statusCode;

        return this.View("Error", new ErrorViewModel
        {
            RequestId = this.HttpContext.TraceIdentifier,
        });
    }
}
