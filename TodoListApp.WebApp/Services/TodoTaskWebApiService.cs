using System.Globalization;
using System.Net;
using TodoListApp.Contracts.Common;
using TodoListApp.Contracts.TodoTasks;
using TodoListApp.WebApp.Infrastructure.Http;

namespace TodoListApp.WebApp.Services;

internal sealed class TodoTaskWebApiService : ITodoTaskWebApiService
{
    private readonly HttpClient httpClient;

    public TodoTaskWebApiService(HttpClient httpClient)
    {
        ArgumentNullException.ThrowIfNull(httpClient);

        this.httpClient = httpClient;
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

        var requestUri = new Uri(
            string.Create(
                CultureInfo.InvariantCulture,
                $"api/todolists/{todoListId:D}/tasks?pageNumber={pageNumber}&pageSize={pageSize}"),
            UriKind.Relative);

        using var response = await this.httpClient.GetAsync(
            requestUri,
            cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        return await ApiResponseReader
            .ReadRequiredJsonAsync<PagedResponse<TodoTaskResponse>>(
                response,
                cancellationToken);
    }

    public async Task<TodoTaskResponse?> GetMyListTaskByIdAsync(
        Guid todoListId,
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var requestUri = new Uri(
            $"api/todolists/{todoListId:D}/tasks/{id:D}",
            UriKind.Relative);

        using var response = await this.httpClient.GetAsync(
            requestUri,
            cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        return await ApiResponseReader.ReadRequiredJsonAsync<TodoTaskResponse>(
            response,
            cancellationToken);
    }

    public async Task<TodoTaskResponse?> CreateAsync(
        Guid todoListId,
        CreateTodoTaskRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var requestUri = new Uri(
            $"api/todolists/{todoListId:D}/tasks",
            UriKind.Relative);

        using var response = await this.httpClient.PostAsJsonAsync(
            requestUri,
            request,
            cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        return await ApiResponseReader.ReadRequiredJsonAsync<TodoTaskResponse>(
            response,
            cancellationToken);
    }

    public async Task<bool> DeleteAsync(
        Guid todoListId,
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var requestUri = new Uri(
            $"api/todolists/{todoListId:D}/tasks/{id:D}",
            UriKind.Relative);

        using var response = await this.httpClient.DeleteAsync(
            requestUri,
            cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return false;
        }

        await ApiResponseReader.EnsureSuccessAsync(
            response,
            cancellationToken);

        return true;
    }

    public async Task<TodoTaskResponse?> UpdateAsync(
        Guid todoListId,
        Guid id,
        UpdateTodoTaskRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var requestUri = new Uri(
            $"api/todolists/{todoListId:D}/tasks/{id:D}",
            UriKind.Relative);

        using var response = await this.httpClient.PutAsJsonAsync(
            requestUri,
            request,
            cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        return await ApiResponseReader.ReadRequiredJsonAsync<TodoTaskResponse>(
            response,
            cancellationToken);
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

        var statusParameter = query.Status is { } status
            ? string.Create(
                CultureInfo.InvariantCulture,
                $"&status={(int)status}")
            : string.Empty;

        var requestUri = new Uri(
            string.Create(
                CultureInfo.InvariantCulture,
                $"api/tasks/assigned?pageNumber={pageNumber}&pageSize={pageSize}&sortBy={(int)query.SortBy}{statusParameter}"),
            UriKind.Relative);

        using var response = await this.httpClient.GetAsync(
            requestUri,
            cancellationToken);

        return await ApiResponseReader
            .ReadRequiredJsonAsync<PagedResponse<TodoTaskResponse>>(
                response,
                cancellationToken);
    }

    public async Task<TodoTaskResponse?> ChangeMyAssignedTaskStatusAsync(
        Guid id,
        ChangeTodoTaskStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var requestUri = new Uri(
            $"api/tasks/assigned/{id:D}/status",
            UriKind.Relative);

        using var response = await this.httpClient.PatchAsJsonAsync(
            requestUri,
            request,
            cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        return await ApiResponseReader.ReadRequiredJsonAsync<TodoTaskResponse>(
            response,
            cancellationToken);
    }

    public async Task<bool> ReassignAsync(
        Guid todoListId,
        Guid id,
        ReassignTodoTaskRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var requestUri = new Uri(
            $"api/todolists/{todoListId:D}/tasks/{id:D}/assignee",
            UriKind.Relative);

        using var response = await this.httpClient.PatchAsJsonAsync(
            requestUri,
            request,
            cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return false;
        }

        await ApiResponseReader.EnsureSuccessAsync(
            response,
            cancellationToken);

        return true;
    }
}
