using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace TodoListApp.WebApp.Infrastructure.Http;

internal static class ApiResponseReader
{
    public static async Task EnsureSuccessAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(response);

        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var problem = await ReadProblemAsync(response, cancellationToken);

        throw new ApiResponseException(
            $"The API returned HTTP {(int)response.StatusCode}.",
            response.StatusCode,
            problem);
    }

    public static async Task<TResponse> ReadRequiredJsonAsync<TResponse>(
        HttpResponseMessage response,
        CancellationToken cancellationToken = default)
        where TResponse : class
    {
        ArgumentNullException.ThrowIfNull(response);

        await EnsureSuccessAsync(response, cancellationToken);

        if (!HasJsonContentType(response))
        {
            throw new ApiResponseException(
                "The API returned a successful response with an unexpected content type.",
                HttpStatusCode.BadGateway);
        }

        TResponse? result;

        try
        {
            result = await response.Content.ReadFromJsonAsync<TResponse>(
                cancellationToken: cancellationToken);
        }
        catch (JsonException exception)
        {
            throw new ApiResponseException(
                "The API returned an invalid JSON response.",
                HttpStatusCode.BadGateway,
                innerException: exception);
        }

        return result ?? throw new ApiResponseException(
            "The API returned a null JSON response.",
            HttpStatusCode.BadGateway);
    }

    private static async Task<ValidationProblemDetails?> ReadProblemAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        if (!HasJsonContentType(response))
        {
            return null;
        }

        try
        {
            return await response.Content.ReadFromJsonAsync<ValidationProblemDetails>(
                cancellationToken: cancellationToken);
        }
        catch (JsonException)
        {
            // An unreadable error body must not hide the original HTTP status.
            return null;
        }
    }

    private static bool HasJsonContentType(HttpResponseMessage response)
    {
        var mediaType = response.Content.Headers.ContentType?.MediaType;

        return string.Equals(
            mediaType,
            "application/json",
            StringComparison.OrdinalIgnoreCase)
            || (mediaType?.EndsWith(
                "+json",
                StringComparison.OrdinalIgnoreCase) ?? false);
    }
}
