using System.Diagnostics.CodeAnalysis;
using System.Net;
using Microsoft.AspNetCore.Mvc;

namespace TodoListApp.WebApp.Infrastructure.Http;

/// <summary>
/// Represents an unsuccessful or invalid response from the API.
/// </summary>
[SuppressMessage(
    "Maintainability",
    "CA1515:Consider making public types internal",
    Justification = "Callers of the public API client can inspect structured response failures.")]
public sealed class ApiResponseException : HttpRequestException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ApiResponseException"/> class.
    /// </summary>
    public ApiResponseException()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ApiResponseException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    public ApiResponseException(string? message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ApiResponseException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="innerException">The original exception.</param>
    public ApiResponseException(string? message, Exception? innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ApiResponseException"/> class
    /// with an HTTP status and optional API problem details.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="statusCode">The HTTP failure status.</param>
    /// <param name="problem">The problem details returned by the API.</param>
    /// <param name="innerException">The original exception.</param>
    public ApiResponseException(
        string message,
        HttpStatusCode statusCode,
        ValidationProblemDetails? problem = null,
        Exception? innerException = null)
        : base(message, innerException, statusCode)
    {
        this.Problem = problem;
    }

    /// <summary>
    /// Gets the problem details returned by the API, when available.
    /// </summary>
    public ValidationProblemDetails? Problem { get; }
}
