using TodoListApp.Contracts.Common;
using TodoListApp.Contracts.TodoTasks;
using TodoListApp.WebApi.Authentication;
using TodoListApp.WebApi.Data;
using TodoListApp.WebApi.Data.Entities;
using TodoListApp.WebApi.Data.Repositories;

namespace TodoListApp.WebApi.Services;

internal sealed partial class TodoTaskDatabaseService
    : ITodoTaskDatabaseService
{
    private readonly ITodoTaskRepository taskRepository;
    private readonly ITodoListRepository listRepository;
    private readonly ICurrentUser currentUser;
    private readonly IUnitOfWork unitOfWork;
    private readonly TimeProvider timeProvider;
    private readonly ILogger<TodoTaskDatabaseService> logger;
    private readonly IUserAccountLookup userAccountLookup;

    public TodoTaskDatabaseService(
        ITodoTaskRepository taskRepository,
        ITodoListRepository listRepository,
        ICurrentUser currentUser,
        IUnitOfWork unitOfWork,
        TimeProvider timeProvider,
        ILogger<TodoTaskDatabaseService> logger,
        IUserAccountLookup userAccountLookup)
    {
        ArgumentNullException.ThrowIfNull(taskRepository);
        ArgumentNullException.ThrowIfNull(listRepository);
        ArgumentNullException.ThrowIfNull(currentUser);
        ArgumentNullException.ThrowIfNull(unitOfWork);
        ArgumentNullException.ThrowIfNull(timeProvider);
        ArgumentNullException.ThrowIfNull(logger);
        ArgumentNullException.ThrowIfNull(userAccountLookup);

        this.taskRepository = taskRepository;
        this.listRepository = listRepository;
        this.currentUser = currentUser;
        this.unitOfWork = unitOfWork;
        this.timeProvider = timeProvider;
        this.logger = logger;
        this.userAccountLookup = userAccountLookup;
    }

    public async Task<PagedResponse<TodoTaskResponse>?> GetMyListTasksAsync(
        Guid todoListId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(pageNumber, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(pageSize, 100);

        if (!await this.IsListOwnedAsync(todoListId, cancellationToken))
        {
            return null;
        }

        var totalCount = await this.taskRepository.CountByListAsync(
            todoListId,
            cancellationToken);

        var entities = await this.taskRepository.GetPageByListAsync(
            todoListId,
            pageNumber,
            pageSize,
            cancellationToken);

        return new PagedResponse<TodoTaskResponse>
        {
            Items = entities.Select(MapToResponse).ToArray(),
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize,
        };
    }

    public async Task<TodoTaskResponse?> GetMyListTaskByIdAsync(
        Guid todoListId,
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var entity = await this.taskRepository.GetByIdAsync(
            id,
            cancellationToken);

        if (entity is null || entity.TodoListId != todoListId)
        {
            return null;
        }

        var canRead = entity.AssigneeUserId == this.currentUser.UserId
                      || await this.IsListOwnedAsync(todoListId, cancellationToken);

        return canRead ? MapToResponse(entity) : null;
    }

    public async Task<TodoTaskResponse?> CreateAsync(
        Guid todoListId,
        CreateTodoTaskRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (!await this.IsListOwnedAsync(todoListId, cancellationToken))
        {
            return null;
        }

        var userId = this.currentUser.UserId;

        var entity = new TodoTaskEntity
        {
            Id = Guid.NewGuid(),
            TodoListId = todoListId,
            CreatedByUserId = userId,
            AssigneeUserId = userId,
            Title = request.Title.Trim(),
            Description = string.IsNullOrWhiteSpace(request.Description)
                ? null
                : request.Description.Trim(),
            DueDate = request.DueDate,
            Status = TodoTaskStatus.NotStarted,
            CreatedAtUtc = this.timeProvider.GetUtcNow().UtcDateTime,
        };

        this.taskRepository.Add(entity);

        _ = await this.unitOfWork.SaveChangesAsync(cancellationToken);

        LogTaskCreated(
            this.logger,
            entity.Id,
            todoListId,
            userId);

        return MapToResponse(entity);
    }

    public async Task<bool> DeleteAsync(
        Guid todoListId,
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var entity = await this.GetOwnedTaskEntityAsync(
            todoListId,
            id,
            cancellationToken);

        if (entity is null)
        {
            return false;
        }

        this.taskRepository.Remove(entity);

        _ = await this.unitOfWork.SaveChangesAsync(cancellationToken);

        LogTaskDeleted(
            this.logger,
            id,
            todoListId,
            this.currentUser.UserId);

        return true;
    }

    public async Task<TodoTaskResponse?> UpdateAsync(
        Guid todoListId,
        Guid id,
        UpdateTodoTaskRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var entity = await this.GetOwnedTaskEntityAsync(
            todoListId,
            id,
            cancellationToken);

        if (entity is null)
        {
            return null;
        }

        var title = request.Title.Trim();
        var description = string.IsNullOrWhiteSpace(request.Description)
            ? null
            : request.Description.Trim();

        if (entity.Title == title
            && entity.Description == description
            && entity.DueDate == request.DueDate
            && entity.Status == request.Status)
        {
            return MapToResponse(entity);
        }

        entity.Title = title;
        entity.Description = description;
        entity.DueDate = request.DueDate;
        entity.Status = request.Status;
        entity.UpdatedAtUtc = this.timeProvider.GetUtcNow().UtcDateTime;

        _ = await this.unitOfWork.SaveChangesAsync(cancellationToken);

        LogTaskUpdated(
            this.logger,
            id,
            todoListId,
            this.currentUser.UserId);

        return MapToResponse(entity);
    }

    public async Task<PagedResponse<TodoTaskResponse>> GetMyAssignedTasksAsync(
        AssignedTasksQuery query,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageNumber, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(pageSize, 100);

        var userId = this.currentUser.UserId;

        var totalCount = await this.taskRepository.CountByAssigneeAsync(
            userId,
            query.Status,
            cancellationToken);

        var entities = await this.taskRepository.GetPageByAssigneeAsync(
            userId,
            query.Status,
            query.SortBy,
            pageNumber,
            pageSize,
            cancellationToken);

        return new PagedResponse<TodoTaskResponse>
        {
            Items = entities.Select(MapToResponse).ToArray(),
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize,
        };
    }

    public async Task<TodoTaskResponse?> ChangeMyAssignedTaskStatusAsync(
        Guid id,
        ChangeTodoTaskStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var userId = this.currentUser.UserId;

        var entity = await this.taskRepository.GetByIdAsync(
            id,
            cancellationToken);

        if (entity is null || entity.AssigneeUserId != userId)
        {
            return null;
        }

        if (entity.Status == request.Status)
        {
            return MapToResponse(entity);
        }

        var previousStatus = entity.Status;

        entity.Status = request.Status;
        entity.UpdatedAtUtc = this.timeProvider.GetUtcNow().UtcDateTime;

        _ = await this.unitOfWork.SaveChangesAsync(cancellationToken);

        LogAssignedTaskStatusChanged(
            this.logger,
            id,
            userId,
            previousStatus,
            entity.Status);

        return MapToResponse(entity);
    }

    public async Task<ReassignTodoTaskResult> ReassignAsync(
        Guid todoListId,
        Guid id,
        ReassignTodoTaskRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var entity = await this.GetOwnedTaskEntityAsync(
            todoListId,
            id,
            cancellationToken);

        if (entity is null)
        {
            return ReassignTodoTaskResult.TaskNotFound;
        }

        var assigneeUserId = await this.userAccountLookup.FindUniqueUserIdByEmailAsync(
            request.AssigneeEmail,
            cancellationToken);

        if (assigneeUserId is null)
        {
            return ReassignTodoTaskResult.AssigneeNotIdentified;
        }

        if (entity.AssigneeUserId == assigneeUserId)
        {
            return ReassignTodoTaskResult.Success;
        }

        entity.AssigneeUserId = assigneeUserId;
        entity.UpdatedAtUtc = this.timeProvider.GetUtcNow().UtcDateTime;

        _ = await this.unitOfWork.SaveChangesAsync(cancellationToken);

        LogTaskReassigned(
            this.logger,
            id,
            todoListId,
            this.currentUser.UserId,
            assigneeUserId);

        return ReassignTodoTaskResult.Success;
    }

    private static TodoTaskResponse MapToResponse(TodoTaskEntity entity)
    {
        return new TodoTaskResponse
        {
            Id = entity.Id,
            TodoListId = entity.TodoListId,
            CreatedByUserId = entity.CreatedByUserId,
            AssigneeUserId = entity.AssigneeUserId,
            Title = entity.Title,
            Description = entity.Description,
            DueDate = entity.DueDate,
            Status = entity.Status,
            CreatedAtUtc = DateTime.SpecifyKind(
                entity.CreatedAtUtc,
                DateTimeKind.Utc),
            UpdatedAtUtc = entity.UpdatedAtUtc is { } updatedAt
                ? DateTime.SpecifyKind(updatedAt, DateTimeKind.Utc)
                : null,
        };
    }

    [LoggerMessage(
        EventId = 1200,
        Level = LogLevel.Information,
        Message = "Created task {TaskId} in list {ListId} for user {UserId}.")]
    private static partial void LogTaskCreated(
        ILogger logger,
        Guid taskId,
        Guid listId,
        string userId);

    [LoggerMessage(
        EventId = 1201,
        Level = LogLevel.Information,
        Message = "Deleted task {TaskId} from list {ListId} by user {UserId}.")]
    private static partial void LogTaskDeleted(
        ILogger logger,
        Guid taskId,
        Guid listId,
        string userId);

    [LoggerMessage(
        EventId = 1202,
        Level = LogLevel.Information,
        Message = "Updated task {TaskId} in list {ListId} by user {UserId}.")]
    private static partial void LogTaskUpdated(
        ILogger logger,
        Guid taskId,
        Guid listId,
        string userId);

    [LoggerMessage(
        EventId = 1203,
        Level = LogLevel.Information,
        Message = "Changed assigned task {TaskId} status from {PreviousStatus} to {NewStatus} by user {UserId}.")]
    private static partial void LogAssignedTaskStatusChanged(
        ILogger logger,
        Guid taskId,
        string userId,
        TodoTaskStatus previousStatus,
        TodoTaskStatus newStatus);

    [LoggerMessage(
        EventId = 1204,
        Level = LogLevel.Information,
        Message = "Reassigned task {TaskId} in list {ListId} by user {UserId} to user {AssigneeUserId}.")]
    private static partial void LogTaskReassigned(
        ILogger logger,
        Guid taskId,
        Guid listId,
        string userId,
        string assigneeUserId);

    private async Task<bool> IsListOwnedAsync(
        Guid todoListId,
        CancellationToken cancellationToken)
    {
        var list = await this.listRepository.GetByIdAsync(
            todoListId,
            cancellationToken);

        return list is not null
               && list.OwnerUserId == this.currentUser.UserId;
    }

    private async Task<TodoTaskEntity?> GetOwnedTaskEntityAsync(
        Guid todoListId,
        Guid id,
        CancellationToken cancellationToken)
    {
        if (!await this.IsListOwnedAsync(todoListId, cancellationToken))
        {
            return null;
        }

        var entity = await this.taskRepository.GetByIdAsync(
            id,
            cancellationToken);

        return entity is not null && entity.TodoListId == todoListId
            ? entity
            : null;
    }
}
