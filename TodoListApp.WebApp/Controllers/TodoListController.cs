using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.Contracts.TodoLists;
using TodoListApp.Contracts.TodoTasks;
using TodoListApp.WebApp.Infrastructure.Http;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Models.TodoLists;
using TodoListApp.WebApp.Models.TodoTasks;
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
    private readonly ITodoTaskWebApiService taskService;
    private readonly ILogger<TodoListController> logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoListController"/> class.
    /// </summary>
    /// <param name="service">The to-do list API client.</param>
    /// <param name="taskService">The task API client.</param>
    /// <param name="logger">The controller logger.</param>
    public TodoListController(
        ITodoListWebApiService service,
        ITodoTaskWebApiService taskService,
        ILogger<TodoListController> logger)
    {
        ArgumentNullException.ThrowIfNull(service);
        ArgumentNullException.ThrowIfNull(taskService);
        ArgumentNullException.ThrowIfNull(logger);

        this.service = service;
        this.taskService = taskService;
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

        return await this.ExecuteApiReadAsync(
            async () =>
            {
                var page = await this.service.GetMyListsAsync(
                    pageNumber,
                    pageSize,
                    cancellationToken);

                return this.View(page);
            },
            cancellationToken);
    }

    /// <summary>
    /// Displays the form for creating a to-do list.
    /// </summary>
    /// <returns>The creation form.</returns>
    [HttpGet]
    public IActionResult Create()
    {
        return this.View(new CreateTodoListViewModel());
    }

    /// <summary>
    /// Creates a to-do list from the submitted form.
    /// </summary>
    /// <param name="model">The submitted list properties.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>A redirect after success or the form with errors.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [ActionName("Create")]
    public async Task<IActionResult> CreateAsync(
        CreateTodoListViewModel model,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(model);

        if (!this.ModelState.IsValid)
        {
            return this.View("Create", model);
        }

        var request = new CreateTodoListRequest
        {
            Title = model.Title,
            Description = model.Description,
        };

        return await ExecuteApiFormAsync(
            async () =>
            {
                _ = await this.service.CreateAsync(
                    request,
                    cancellationToken);

                return this.RedirectToAction(nameof(this.Index));
            },
            (exception, statusCode) =>
            {
                var message = statusCode switch
                {
                    StatusCodes.Status400BadRequest =>
                        "The list could not be created. Check its title and description.",

                    StatusCodes.Status504GatewayTimeout =>
                        "The request timed out. Check My lists before trying again.",

                    _ =>
                        "We couldn't confirm that your list was created. Check My lists before trying again.",
                };

                return this.FormFailureView(
                    nameof(this.Create),
                    model,
                    exception,
                    statusCode,
                    message);
            },
            cancellationToken);
    }

    /// <summary>
    /// Displays the edit form for a list owned by the authenticated user.
    /// </summary>
    /// <param name="id">The list identifier.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The populated form or an error response.</returns>
    [HttpGet]
    public async Task<IActionResult> Edit(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState);
        }

        return await this.ExecuteApiReadAsync(
            async () =>
            {
                var list = await this.service.GetMyListByIdAsync(
                    id,
                    cancellationToken);

                if (list is null)
                {
                    return this.NotFound();
                }

                var model = new EditTodoListViewModel
                {
                    Id = list.Id,
                    Title = list.Title,
                    Description = list.Description,
                };

                return this.View(model);
            },
            cancellationToken);
    }

    /// <summary>
    /// Saves changes to a list owned by the authenticated user.
    /// </summary>
    /// <param name="id">The list identifier from the route.</param>
    /// <param name="model">The submitted list properties.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>A redirect after success, the form, or an error response.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [ActionName("Edit")]
    public async Task<IActionResult> EditAsync(
        [FromRoute] Guid id,
        [FromForm] EditTodoListViewModel model,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(model);

        if (id == Guid.Empty)
        {
            return this.NotFound();
        }

        model.Id = id;

        if (!this.ModelState.IsValid)
        {
            return this.View("Edit", model);
        }

        var request = new UpdateTodoListRequest
        {
            Title = model.Title,
            Description = model.Description,
        };

        return await ExecuteApiFormAsync(
            async () =>
            {
                var updated = await this.service.UpdateAsync(
                    id,
                    request,
                    cancellationToken);

                if (updated is null)
                {
                    return this.NotFound();
                }

                return this.RedirectToAction(nameof(this.Index));
            },
            (exception, statusCode) =>
            {
                var message = statusCode switch
                {
                    StatusCodes.Status400BadRequest =>
                        "The changes could not be saved. Check the title and description.",

                    StatusCodes.Status504GatewayTimeout =>
                        "The request timed out. Reload the list to check whether your changes were saved.",

                    _ =>
                        "We couldn't confirm that your changes were saved. Reload the list before trying again.",
                };

                return this.FormFailureView(
                    nameof(this.Edit),
                    model,
                    exception,
                    statusCode,
                    message);
            },
            cancellationToken);
    }

    /// <summary>
    /// Displays confirmation before deleting an owned list.
    /// </summary>
    /// <param name="id">The list identifier.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The confirmation page or an error response.</returns>
    [HttpGet]
    public async Task<IActionResult> Delete(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState);
        }

        return await this.ExecuteApiReadAsync(
            async () =>
            {
                var list = await this.service.GetMyListByIdAsync(
                    id,
                    cancellationToken);

                if (list is null)
                {
                    return this.NotFound();
                }

                return this.View(list);
            },
            cancellationToken);
    }

    /// <summary>
    /// Deletes a list owned by the authenticated user.
    /// </summary>
    /// <param name="id">The list identifier from the route.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>A redirect after deletion or an error response.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [ActionName("Delete")]
    public async Task<IActionResult> DeleteAsync(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState);
        }

        try
        {
            var deleted = await this.service.DeleteAsync(
                id,
                cancellationToken);

            if (!deleted)
            {
                return this.NotFound();
            }

            return this.RedirectToAction(nameof(this.Index));
        }
        catch (HttpRequestException exception)
        {
            LogListDeletionFailed(
                this.logger,
                exception,
                id,
                this.HttpContext.TraceIdentifier);

            var statusCode = exception.StatusCode.HasValue
                ? StatusCodes.Status502BadGateway
                : StatusCodes.Status503ServiceUnavailable;

            return this.ShowApiError(statusCode);
        }
        catch (OperationCanceledException exception)
            when (!cancellationToken.IsCancellationRequested)
        {
            LogListDeletionFailed(
                this.logger,
                exception,
                id,
                this.HttpContext.TraceIdentifier);

            return this.ShowApiError(
                StatusCodes.Status504GatewayTimeout);
        }
    }

    /// <summary>
    /// Displays tasks belonging to a list owned by the authenticated user.
    /// </summary>
    /// <param name="id">The containing list identifier.</param>
    /// <param name="pageNumber">The requested page number.</param>
    /// <param name="pageSize">The maximum number of tasks on the page.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The task page or an error response.</returns>
    [HttpGet]
    public async Task<IActionResult> Tasks(
        [FromRoute] Guid id,
        [FromQuery, Range(1, int.MaxValue)] int pageNumber = 1,
        [FromQuery, Range(1, 100)] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState);
        }

        return await this.ExecuteApiReadAsync(
            async () =>
            {
                var list = await this.service.GetMyListByIdAsync(
                    id,
                    cancellationToken);

                if (list is null)
                {
                    return this.NotFound();
                }

                var tasks = await this.taskService.GetMyListTasksAsync(
                    id,
                    pageNumber,
                    pageSize,
                    cancellationToken);

                if (tasks is null)
                {
                    return this.NotFound();
                }

                var model = new TodoTaskListViewModel
                {
                    TodoList = list,
                    Tasks = tasks,
                };

                return this.View(model);
            },
            cancellationToken);
    }

    /// <summary>
    /// Displays task details accessible to the list owner or task assignee.
    /// </summary>
    /// <param name="todoListId">The containing list identifier.</param>
    /// <param name="id">The task identifier.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The task details page or an error response.</returns>
    [HttpGet("TodoList/{todoListId:guid}/Tasks/{id:guid}")]
    public async Task<IActionResult> TaskDetails(
        [FromRoute] Guid todoListId,
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        return await this.ExecuteApiReadAsync(
            async () =>
            {
                var task = await this.taskService.GetMyListTaskByIdAsync(
                    todoListId,
                    id,
                    cancellationToken);

                if (task is null)
                {
                    return this.NotFound();
                }

                var ownedList = await this.service.GetMyListByIdAsync(
                    todoListId,
                    cancellationToken);

                var model = new TodoTaskDetailsViewModel
                {
                    Task = task,
                    CanManageTask = ownedList is not null,
                };

                return this.View(model);
            },
            cancellationToken);
    }

    /// <summary>
    /// Displays the form for creating a task in an owned list.
    /// </summary>
    /// <param name="id">The containing list identifier.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The creation form or an error response.</returns>
    [HttpGet]
    public async Task<IActionResult> CreateTask(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState);
        }

        return await this.ExecuteApiReadAsync(
            async () =>
            {
                var list = await this.service.GetMyListByIdAsync(
                    id,
                    cancellationToken);

                if (list is null)
                {
                    return this.NotFound();
                }

                return this.View(new CreateTodoTaskViewModel
                {
                    TodoListId = list.Id,
                });
            },
            cancellationToken);
    }

    /// <summary>
    /// Creates a task from the submitted form.
    /// </summary>
    /// <param name="id">The containing list identifier from the route.</param>
    /// <param name="model">The submitted task properties.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>A redirect after success, the form, or an error response.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [ActionName("CreateTask")]
    public async Task<IActionResult> CreateTaskAsync(
        [FromRoute] Guid id,
        [FromForm] CreateTodoTaskViewModel model,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(model);

        if (id == Guid.Empty)
        {
            return this.NotFound();
        }

        model.TodoListId = id;

        if (!this.ModelState.IsValid || model.DueDate == null)
        {
            return this.View(nameof(this.CreateTask), model);
        }

        var request = new CreateTodoTaskRequest
        {
            Title = model.Title,
            Description = model.Description,
            DueDate = model.DueDate.Value,
        };

        return await ExecuteApiFormAsync(
            async () =>
            {
                var created = await this.taskService.CreateAsync(
                    id,
                    request,
                    cancellationToken);

                if (created is null)
                {
                    return this.NotFound();
                }

                return this.RedirectToAction(
                    nameof(this.TaskDetails),
                    new
                    {
                        todoListId = created.TodoListId,
                        id = created.Id,
                    });
            },
            (exception, statusCode) =>
            {
                var message = statusCode switch
                {
                    StatusCodes.Status400BadRequest =>
                        "The task could not be created. Check its title, description, and due date.",

                    StatusCodes.Status504GatewayTimeout =>
                        "The request timed out. Check the list's tasks before trying again.",

                    _ =>
                        "We couldn't confirm that your task was created. Check the list's tasks before trying again.",
                };

                return this.FormFailureView(
                    nameof(this.CreateTask),
                    model,
                    exception,
                    statusCode,
                    message);
            },
            cancellationToken);
    }

    /// <summary>
    /// Displays confirmation before deleting a task from an owned list.
    /// </summary>
    /// <param name="todoListId">The containing list identifier.</param>
    /// <param name="id">The task identifier.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The confirmation page or an error response.</returns>
    [HttpGet("TodoList/{todoListId:guid}/Tasks/{id:guid}/Delete")]
    public async Task<IActionResult> DeleteTask(
        [FromRoute] Guid todoListId,
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        return await this.ExecuteApiReadAsync(
            async () =>
            {
                var task = await this.taskService.GetMyListTaskByIdAsync(
                    todoListId,
                    id,
                    cancellationToken);

                if (task is null)
                {
                    return this.NotFound();
                }

                return this.View(task);
            },
            cancellationToken);
    }

    /// <summary>
    /// Deletes a task after confirmation.
    /// </summary>
    /// <param name="todoListId">The containing list identifier.</param>
    /// <param name="id">The task identifier.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>A redirect after deletion or an error response.</returns>
    [HttpPost("TodoList/{todoListId:guid}/Tasks/{id:guid}/Delete")]
    [ValidateAntiForgeryToken]
    [ActionName("DeleteTask")]
    public async Task<IActionResult> DeleteTaskAsync(
        [FromRoute] Guid todoListId,
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        return await ExecuteApiFormAsync(
            async () =>
            {
                var deleted = await this.taskService.DeleteAsync(
                    todoListId,
                    id,
                    cancellationToken);

                if (!deleted)
                {
                    return this.NotFound();
                }

                return this.RedirectToAction(
                    nameof(this.Tasks),
                    new { id = todoListId });
            },
            (exception, statusCode) =>
            {
                LogTaskDeletionFailed(
                    this.logger,
                    exception,
                    id,
                    todoListId,
                    this.HttpContext.TraceIdentifier);

                var responseStatusCode =
                    statusCode == StatusCodes.Status400BadRequest
                        ? StatusCodes.Status502BadGateway
                        : statusCode;

                return this.ShowApiError(responseStatusCode);
            },
            cancellationToken);
    }

    /// <summary>
    /// Displays the edit form for a task in an owned list.
    /// </summary>
    /// <param name="todoListId">The containing list identifier.</param>
    /// <param name="id">The task identifier.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The populated form or an error response.</returns>
    [HttpGet("TodoList/{todoListId:guid}/Tasks/{id:guid}/Edit")]
    public async Task<IActionResult> EditTask(
        [FromRoute] Guid todoListId,
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        return await this.ExecuteApiReadAsync(
            async () =>
            {
                var task = await this.taskService.GetMyListTaskByIdAsync(
                    todoListId,
                    id,
                    cancellationToken);

                if (task is null)
                {
                    return this.NotFound();
                }

                var model = new EditTodoTaskViewModel
                {
                    Id = task.Id,
                    TodoListId = task.TodoListId,
                    Title = task.Title,
                    Description = task.Description,
                    DueDate = task.DueDate,
                    Status = task.Status,
                };

                return this.View(model);
            },
            cancellationToken);
    }

    /// <summary>
    /// Saves changes to a task in an owned list.
    /// </summary>
    /// <param name="todoListId">The containing list identifier from the route.</param>
    /// <param name="id">The task identifier from the route.</param>
    /// <param name="model">The submitted task properties.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>A redirect after success, the form, or an error response.</returns>
    [HttpPost("TodoList/{todoListId:guid}/Tasks/{id:guid}/Edit")]
    [ValidateAntiForgeryToken]
    [ActionName("EditTask")]
    public async Task<IActionResult> EditTaskAsync(
        [FromRoute] Guid todoListId,
        [FromRoute] Guid id,
        [FromForm] EditTodoTaskViewModel model,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(model);

        model.Id = id;
        model.TodoListId = todoListId;

        if (!this.ModelState.IsValid
            || model.DueDate is not { } dueDate
            || model.Status is not { } status)
        {
            return this.View(nameof(this.EditTask), model);
        }

        var request = new UpdateTodoTaskRequest
        {
            Title = model.Title,
            Description = model.Description,
            DueDate = dueDate,
            Status = status,
        };

        return await ExecuteApiFormAsync(
            async () =>
            {
                var updated = await this.taskService.UpdateAsync(
                    todoListId,
                    id,
                    request,
                    cancellationToken);

                if (updated is null)
                {
                    return this.NotFound();
                }

                return this.RedirectToAction(
                    nameof(this.TaskDetails),
                    new
                    {
                        todoListId = updated.TodoListId,
                        id = updated.Id,
                    });
            },
            (exception, statusCode) =>
            {
                var message = statusCode switch
                {
                    StatusCodes.Status400BadRequest =>
                        "The changes could not be saved. Check the task properties.",

                    StatusCodes.Status504GatewayTimeout =>
                        "The request timed out. Reload the task to check whether your changes were saved.",

                    _ =>
                        "We couldn't confirm that your changes were saved. Reload the task before trying again.",
                };

                return this.FormFailureView(
                    nameof(this.EditTask),
                    model,
                    exception,
                    statusCode,
                    message);
            },
            cancellationToken);
    }

    /// <summary>
    /// Displays tasks assigned to the authenticated user.
    /// </summary>
    /// <param name="filter">The filtering and sorting options.</param>
    /// <param name="pageNumber">The requested page number.</param>
    /// <param name="pageSize">The maximum number of tasks on the page.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The assigned-task page or an error response.</returns>
    [HttpGet("Tasks/Assigned")]
    public async Task<IActionResult> AssignedTasks(
        [FromQuery] AssignedTasksFilterViewModel filter,
        [FromQuery, Range(1, int.MaxValue)] int pageNumber = 1,
        [FromQuery, Range(1, 100)] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(filter);

        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState);
        }

        var query = new AssignedTasksQuery
        {
            Status = filter.Status,
            SortBy = filter.SortBy,
        };

        return await this.ExecuteApiReadAsync(
            async () =>
            {
                var tasks = await this.taskService.GetMyAssignedTasksAsync(
                    query,
                    pageNumber,
                    pageSize,
                    cancellationToken);

                var model = new AssignedTasksViewModel
                {
                    Filter = filter,
                    Tasks = tasks,
                };

                return this.View(model);
            },
            cancellationToken);
    }

    /// <summary>
    /// Changes an assigned task's status from the assigned-task page.
    /// </summary>
    /// <param name="id">The task identifier from the route.</param>
    /// <param name="model">The requested status and current page settings.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>A redirect after success or an error response.</returns>
    [HttpPost("Tasks/Assigned/{id:guid}/Status")]
    [ValidateAntiForgeryToken]
    [ActionName("ChangeAssignedTaskStatus")]
    public async Task<IActionResult> ChangeAssignedTaskStatusAsync(
        [FromRoute] Guid id,
        [FromForm] ChangeAssignedTaskStatusViewModel model,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(model);

        model.Id = id;

        if (!this.ModelState.IsValid
            || model.NewStatus is not { } newStatus)
        {
            return this.BadRequest(this.ModelState);
        }

        var request = new ChangeTodoTaskStatusRequest
        {
            Status = newStatus,
        };

        return await ExecuteApiFormAsync(
            async () =>
            {
                var updated = await this.taskService
                    .ChangeMyAssignedTaskStatusAsync(
                        id,
                        request,
                        cancellationToken);

                if (updated is null)
                {
                    return this.NotFound();
                }

                return this.RedirectToAction(
                    nameof(this.AssignedTasks),
                    new
                    {
                        status = (int?)model.Filter.Status,
                        sortBy = (int)model.Filter.SortBy,
                        pageNumber = model.PageNumber,
                        pageSize = model.PageSize,
                    });
            },
            (exception, statusCode) =>
            {
                LogAssignedTaskStatusChangeFailed(
                    this.logger,
                    exception,
                    id,
                    this.HttpContext.TraceIdentifier);

                return this.ShowApiError(statusCode);
            },
            cancellationToken);
    }

    /// <summary>
    /// Displays the reassignment form for a task in an owned list.
    /// </summary>
    /// <param name="todoListId">The containing list identifier.</param>
    /// <param name="id">The task identifier.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The reassignment form or an error response.</returns>
    [HttpGet("TodoList/{todoListId:guid}/Tasks/{id:guid}/Reassign")]
    public async Task<IActionResult> ReassignTask(
        [FromRoute] Guid todoListId,
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        return await this.ExecuteApiReadAsync(
            async () =>
            {
                var list = await this.service.GetMyListByIdAsync(
                    todoListId,
                    cancellationToken);

                if (list is null)
                {
                    return this.NotFound();
                }

                var task = await this.taskService.GetMyListTaskByIdAsync(
                    todoListId,
                    id,
                    cancellationToken);

                if (task is null)
                {
                    return this.NotFound();
                }

                return this.View(new ReassignTodoTaskViewModel
                {
                    Id = task.Id,
                    TodoListId = task.TodoListId,
                });
            },
            cancellationToken);
    }

    /// <summary>
    /// Reassigns a task using the submitted email address.
    /// </summary>
    /// <param name="todoListId">The containing list identifier from the route.</param>
    /// <param name="id">The task identifier from the route.</param>
    /// <param name="model">The submitted reassignment form.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>A redirect after success, the form, or an error response.</returns>
    [HttpPost("TodoList/{todoListId:guid}/Tasks/{id:guid}/Reassign")]
    [ValidateAntiForgeryToken]
    [ActionName("ReassignTask")]
    public async Task<IActionResult> ReassignTaskAsync(
        [FromRoute] Guid todoListId,
        [FromRoute] Guid id,
        [FromForm] ReassignTodoTaskViewModel model,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(model);

        model.Id = id;
        model.TodoListId = todoListId;

        if (!this.ModelState.IsValid)
        {
            return this.View(nameof(this.ReassignTask), model);
        }

        var request = new ReassignTodoTaskRequest
        {
            AssigneeEmail = model.AssigneeEmail,
        };

        return await ExecuteApiFormAsync(
            async () =>
            {
                var reassigned = await this.taskService.ReassignAsync(
                    todoListId,
                    id,
                    request,
                    cancellationToken);

                if (!reassigned)
                {
                    return this.NotFound();
                }

                return this.RedirectToAction(
                    nameof(this.TaskDetails),
                    new { todoListId, id });
            },
            (exception, statusCode) =>
            {
                var message = statusCode switch
                {
                    StatusCodes.Status400BadRequest =>
                        "Check the new assignee's email address.",

                    StatusCodes.Status504GatewayTimeout =>
                        "The request timed out. Check the task's assignee before trying again.",

                    _ =>
                        "We couldn't confirm the reassignment. Check the task's assignee before trying again.",
                };

                return this.FormFailureView(
                    nameof(this.ReassignTask),
                    model,
                    exception,
                    statusCode,
                    message);
            },
            cancellationToken);
    }

    [LoggerMessage(
        EventId = 2000,
        Level = LogLevel.Warning,
        Message = "Could not load data from the API. TraceId: {TraceId}")]
    private static partial void LogApiFailure(
        ILogger logger,
        Exception exception,
        string traceId);

    [LoggerMessage(
        EventId = 2001,
        Level = LogLevel.Warning,
        Message = "Form submission {ViewName} failed. TraceId: {TraceId}")]
    private static partial void LogFormSubmissionFailed(
        ILogger logger,
        Exception exception,
        string viewName,
        string traceId);

    [LoggerMessage(
        EventId = 2002,
        Level = LogLevel.Warning,
        Message = "Could not complete deletion of list {ListId}. TraceId: {TraceId}")]
    private static partial void LogListDeletionFailed(
        ILogger logger,
        Exception exception,
        Guid listId,
        string traceId);

    [LoggerMessage(
        EventId = 2003,
        Level = LogLevel.Warning,
        Message = "Could not complete deletion of task {TaskId} from list {ListId}. TraceId: {TraceId}")]
    private static partial void LogTaskDeletionFailed(
        ILogger logger,
        Exception exception,
        Guid taskId,
        Guid listId,
        string traceId);

    [LoggerMessage(
        EventId = 2004,
        Level = LogLevel.Warning,
        Message = "Could not change status of assigned task {TaskId}. TraceId: {TraceId}")]
    private static partial void LogAssignedTaskStatusChangeFailed(
        ILogger logger,
        Exception exception,
        Guid taskId,
        string traceId);

    private static async Task<IActionResult> ExecuteApiFormAsync(
        Func<Task<IActionResult>> operation,
        Func<Exception, int, IActionResult> failureHandler,
        CancellationToken cancellationToken)
    {
        try
        {
            return await operation();
        }
        catch (HttpRequestException exception)
        {
            var statusCode = exception.StatusCode switch
            {
                HttpStatusCode.BadRequest => StatusCodes.Status400BadRequest,
                null => StatusCodes.Status503ServiceUnavailable,
                _ => StatusCodes.Status502BadGateway,
            };

            return failureHandler(exception, statusCode);
        }
        catch (OperationCanceledException exception)
            when (!cancellationToken.IsCancellationRequested)
        {
            return failureHandler(
                exception,
                StatusCodes.Status504GatewayTimeout);
        }
    }

    private ViewResult ShowApiError(int statusCode)
    {
        this.Response.StatusCode = statusCode;

        return this.View("Error", new ErrorViewModel
        {
            RequestId = this.HttpContext.TraceIdentifier,
        });
    }

    private ViewResult FormFailureView(
        string viewName,
        object model,
        Exception exception,
        int statusCode,
        string message)
    {
        LogFormSubmissionFailed(
            this.logger,
            exception,
            viewName,
            this.HttpContext.TraceIdentifier);

        this.Response.StatusCode = statusCode;

        var hasValidationErrors =
            statusCode == StatusCodes.Status400BadRequest
            && this.TryAddApiValidationErrors(exception);

        if (!hasValidationErrors)
        {
            this.ModelState.AddModelError(string.Empty, message);
        }

        return this.View(viewName, model);
    }

    private bool TryAddApiValidationErrors(Exception exception)
    {
        if (exception is not ApiResponseException apiException
            || apiException.StatusCode != HttpStatusCode.BadRequest
            || apiException.Problem is null)
        {
            return false;
        }

        var hasErrors = false;

        foreach (var error in apiException.Problem.Errors)
        {
            // These API request properties match the Create and Edit form fields.
            // Unrecognized fields belong in the form's validation summary.
            var modelStateKey = error.Key switch
            {
                nameof(CreateTodoListViewModel.Title)
                    => nameof(CreateTodoListViewModel.Title),

                nameof(CreateTodoListViewModel.Description)
                    => nameof(CreateTodoListViewModel.Description),

                nameof(CreateTodoTaskViewModel.DueDate)
                    => nameof(CreateTodoTaskViewModel.DueDate),

                nameof(EditTodoTaskViewModel.Status)
                    => nameof(EditTodoTaskViewModel.Status),

                nameof(ReassignTodoTaskRequest.AssigneeEmail)
                    => nameof(ReassignTodoTaskViewModel.AssigneeEmail),

                _ => string.Empty,
            };

            foreach (var message in error.Value)
            {
                if (string.IsNullOrWhiteSpace(message))
                {
                    continue;
                }

                this.ModelState.AddModelError(modelStateKey, message);
                hasErrors = true;
            }
        }

        return hasErrors;
    }

    private async Task<IActionResult> ExecuteApiReadAsync(
        Func<Task<IActionResult>> operation,
        CancellationToken cancellationToken)
    {
        try
        {
            return await operation();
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
}
