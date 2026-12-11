using TodoListApp.Contracts.Common;
using TodoListApp.Contracts.TodoTasks;
using TodoListApp.WebApi.Authentication;
using TodoListApp.WebApi.Data.Entities;
using TodoListApp.WebApi.Data.Repositories;

namespace TodoListApp.WebApi.Services;

internal sealed class TodoTaskDatabaseService : ITodoTaskDatabaseService
{
    private readonly ITodoTaskRepository taskRepository;
    private readonly ITodoListRepository listRepository;
    private readonly ICurrentUser currentUser;

    public TodoTaskDatabaseService(
        ITodoTaskRepository taskRepository,
        ITodoListRepository listRepository,
        ICurrentUser currentUser)
    {
        ArgumentNullException.ThrowIfNull(taskRepository);
        ArgumentNullException.ThrowIfNull(listRepository);
        ArgumentNullException.ThrowIfNull(currentUser);

        this.taskRepository = taskRepository;
        this.listRepository = listRepository;
        this.currentUser = currentUser;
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

        var list = await this.listRepository.GetByIdAsync(
            todoListId,
            cancellationToken);

        if (list is null || list.OwnerUserId != this.currentUser.UserId)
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
}
