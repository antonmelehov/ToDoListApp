using System.Globalization;
using System.Net;
using TodoListApp.Contracts.Common;
using TodoListApp.Contracts.TodoLists;

namespace TodoListApp.WebApp.Services;

internal sealed class TodoListWebApiService : ITodoListWebApiService
{
    private readonly HttpClient httpClient;

    public TodoListWebApiService(HttpClient httpClient)
    {
        ArgumentNullException.ThrowIfNull(httpClient);

        this.httpClient = httpClient;
    }

    public async Task<PagedResponse<TodoListResponse>> GetMyListsAsync(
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
                $"api/todolists?pageNumber={pageNumber}&pageSize={pageSize}"),
            UriKind.Relative);

        using var response = await this.httpClient.GetAsync(
            requestUri,
            cancellationToken);

        _ = response.EnsureSuccessStatusCode();

        return await response.Content
                   .ReadFromJsonAsync<PagedResponse<TodoListResponse>>(
                       cancellationToken: cancellationToken)
               ?? throw new InvalidOperationException(
                   "The API returned a null to-do list response.");
    }

    public async Task<TodoListResponse?> GetMyListByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var requestUri = new Uri(
            $"api/todolists/{id:D}",
            UriKind.Relative);

        using var response = await this.httpClient.GetAsync(
            requestUri,
            cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        _ = response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<TodoListResponse>(
                   cancellationToken: cancellationToken)
               ?? throw new InvalidOperationException(
                   "The API returned a null to-do list response.");
    }

    public async Task<TodoListResponse> CreateAsync(
        CreateTodoListRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var requestUri = new Uri("api/todolists", UriKind.Relative);

        using var response = await this.httpClient.PostAsJsonAsync(
            requestUri,
            request,
            cancellationToken);

        _ = response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<TodoListResponse>(
                   cancellationToken: cancellationToken)
               ?? throw new InvalidOperationException(
                   "The API returned a null response after creating a to-do list.");
    }

    public async Task<TodoListResponse?> UpdateAsync(
        Guid id,
        UpdateTodoListRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var requestUri = new Uri(
            $"api/todolists/{id:D}",
            UriKind.Relative);

        using var response = await this.httpClient.PutAsJsonAsync(
            requestUri,
            request,
            cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        _ = response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<TodoListResponse>(
                   cancellationToken: cancellationToken)
               ?? throw new InvalidOperationException(
                   "The API returned a null response after updating a to-do list.");
    }

    public async Task<bool> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var requestUri = new Uri(
            $"api/todolists/{id:D}",
            UriKind.Relative);

        using var response = await this.httpClient.DeleteAsync(
            requestUri,
            cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return false;
        }

        _ = response.EnsureSuccessStatusCode();

        return true;
    }
}
