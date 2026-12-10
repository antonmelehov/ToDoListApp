using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.WebUtilities;

namespace TodoListApp.WebApi.Infrastructure.Errors;

internal sealed partial class ApiExceptionHandler : IExceptionHandler
{
    private readonly ILogger<ApiExceptionHandler> logger;

    public ApiExceptionHandler(ILogger<ApiExceptionHandler> logger)
    {
        ArgumentNullException.ThrowIfNull(logger);

        this.logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(httpContext);
        ArgumentNullException.ThrowIfNull(exception);

        var statusCode = exception is BadHttpRequestException requestException
            ? requestException.StatusCode
            : StatusCodes.Status500InternalServerError;

        if (statusCode >= StatusCodes.Status500InternalServerError)
        {
            LogUnexpectedFailure(
                this.logger,
                exception,
                httpContext.Request.Method,
                httpContext.Request.Path.Value ?? string.Empty,
                httpContext.TraceIdentifier);
        }

        var problem = Results.Problem(
            statusCode: statusCode,
            title: ReasonPhrases.GetReasonPhrase(statusCode),
            detail: statusCode >= StatusCodes.Status500InternalServerError ? "An unexpected error occurred. Please try again later." : "The request could not be processed.",
            instance: httpContext.Request.Path.Value);

        await problem.ExecuteAsync(httpContext);

        return true;
    }

    [LoggerMessage(
        EventId = 1000,
        Level = LogLevel.Error,
        Message = "Unhandled exception processing {Method} {Path}. TraceId: {TraceId}")]
    private static partial void LogUnexpectedFailure(
        ILogger logger,
        Exception exception,
        string method,
        string path,
        string traceId);
}
