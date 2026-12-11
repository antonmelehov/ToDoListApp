using TodoListApp.Contracts.Common;
using TodoListApp.Contracts.TodoLists;
using TodoListApp.WebApi.Authentication;
using TodoListApp.WebApi.Data.Entities;
using TodoListApp.WebApi.Data.Repositories;

namespace TodoListApp.WebApi.Services;

internal sealed class TodoListDatabaseService : ITodoListDatabaseService
{
    private readonly ITodoListRepository repository;
    private readonly ICurrentUser currentUser;

    public TodoListDatabaseService(
        ITodoListRepository repository,
        ICurrentUser currentUser)
    {
        ArgumentNullException.ThrowIfNull(repository);
        ArgumentNullException.ThrowIfNull(currentUser);

        this.repository = repository;
        this.currentUser = currentUser;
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
}
