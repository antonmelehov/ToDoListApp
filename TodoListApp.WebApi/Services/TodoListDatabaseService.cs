using TodoListApp.Contracts.Common;
using TodoListApp.Contracts.TodoLists;
using TodoListApp.WebApi.Authentication;
using TodoListApp.WebApi.Data;
using TodoListApp.WebApi.Data.Entities;
using TodoListApp.WebApi.Data.Repositories;

namespace TodoListApp.WebApi.Services;

internal sealed partial class TodoListDatabaseService : ITodoListDatabaseService
{
    private readonly ITodoListRepository repository;
    private readonly ICurrentUser currentUser;
    private readonly IUnitOfWork unitOfWork;
    private readonly TimeProvider timeProvider;
    private readonly ILogger<TodoListDatabaseService> logger;

    public TodoListDatabaseService(
        ITodoListRepository repository,
        ICurrentUser currentUser,
        IUnitOfWork unitOfWork,
        TimeProvider timeProvider,
        ILogger<TodoListDatabaseService> logger)
    {
        ArgumentNullException.ThrowIfNull(repository);
        ArgumentNullException.ThrowIfNull(currentUser);
        ArgumentNullException.ThrowIfNull(unitOfWork);
        ArgumentNullException.ThrowIfNull(timeProvider);
        ArgumentNullException.ThrowIfNull(logger);

        this.repository = repository;
        this.currentUser = currentUser;
        this.unitOfWork = unitOfWork;
        this.timeProvider = timeProvider;
        this.logger = logger;
    }

    public async Task<PagedResponse<TodoListResponse>> GetMyListsAsync(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(pageNumber, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(pageSize, 100);

        var userId = this.currentUser.UserId;

        var totalCount = await this.repository.CountByOwnerAsync(
            userId,
            cancellationToken);

        var entities = await this.repository.GetPageByOwnerAsync(
            userId,
            pageNumber,
            pageSize,
            cancellationToken);

        return new PagedResponse<TodoListResponse>
        {
            Items = entities.Select(MapToResponse).ToArray(),
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize,
        };
    }

    public async Task<TodoListResponse?> GetMyListByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var entity = await this.GetOwnedEntityAsync(
            id,
            cancellationToken);

        return entity is null ? null : MapToResponse(entity);
    }

    public async Task<TodoListResponse> CreateAsync(
        CreateTodoListRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var userId = this.currentUser.UserId;

        var entity = new TodoListEntity
        {
            Id = Guid.NewGuid(),
            OwnerUserId = userId,
            Title = request.Title.Trim(),
            Description = string.IsNullOrWhiteSpace(request.Description)
                ? null
                : request.Description.Trim(),
            CreatedAtUtc = this.timeProvider.GetUtcNow().UtcDateTime,
        };

        this.repository.Add(entity);

        _ = await this.unitOfWork.SaveChangesAsync(cancellationToken);

        LogListCreated(this.logger, entity.Id, userId);

        return MapToResponse(entity);
    }

    public async Task<TodoListResponse?> UpdateAsync(
        Guid id,
        UpdateTodoListRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var entity = await this.GetOwnedEntityAsync(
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

        if (entity.Title == title && entity.Description == description)
        {
            return MapToResponse(entity);
        }

        entity.Title = title;
        entity.Description = description;
        entity.UpdatedAtUtc = this.timeProvider.GetUtcNow().UtcDateTime;

        _ = await this.unitOfWork.SaveChangesAsync(cancellationToken);

        LogListUpdated(this.logger, entity.Id, entity.OwnerUserId);

        return MapToResponse(entity);
    }

    public async Task<bool> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var entity = await this.GetOwnedEntityAsync(
            id,
            cancellationToken);

        if (entity is null)
        {
            return false;
        }

        this.repository.Remove(entity);

        _ = await this.unitOfWork.SaveChangesAsync(cancellationToken);

        LogListDeleted(this.logger, entity.Id, entity.OwnerUserId);

        return true;
    }

    [LoggerMessage(
        EventId = 1100,
        Level = LogLevel.Information,
        Message = "Created to-do list {ListId} for user {UserId}.")]
    private static partial void LogListCreated(
        ILogger logger,
        Guid listId,
        string userId);

    [LoggerMessage(
        EventId = 1101,
        Level = LogLevel.Information,
        Message = "Updated to-do list {ListId} for user {UserId}.")]
    private static partial void LogListUpdated(
        ILogger logger,
        Guid listId,
        string userId);

    [LoggerMessage(
        EventId = 1102,
        Level = LogLevel.Information,
        Message = "Deleted to-do list {ListId} for user {UserId}.")]
    private static partial void LogListDeleted(
        ILogger logger,
        Guid listId,
        string userId);

    private static TodoListResponse MapToResponse(TodoListEntity entity)
    {
        return new TodoListResponse
        {
            Id = entity.Id,
            OwnerUserId = entity.OwnerUserId,
            Title = entity.Title,
            Description = entity.Description,
            CreatedAtUtc = DateTime.SpecifyKind(
                entity.CreatedAtUtc,
                DateTimeKind.Utc),
            UpdatedAtUtc = entity.UpdatedAtUtc is { } updatedAt
                ? DateTime.SpecifyKind(updatedAt, DateTimeKind.Utc)
                : null,
        };
    }

    private async Task<TodoListEntity?> GetOwnedEntityAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var userId = this.currentUser.UserId;

        var entity = await this.repository.GetByIdAsync(
            id,
            cancellationToken);

        return entity is not null && entity.OwnerUserId == userId
            ? entity
            : null;
    }
}
