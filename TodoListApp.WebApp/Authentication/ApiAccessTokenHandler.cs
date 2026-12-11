using System.Net.Http.Headers;

namespace TodoListApp.WebApp.Authentication;

internal sealed class ApiAccessTokenHandler : DelegatingHandler
{
    private readonly IAccessTokenGenerator tokenGenerator;
    private readonly IHttpContextAccessor httpContextAccessor;

    public ApiAccessTokenHandler(
        IAccessTokenGenerator tokenGenerator,
        IHttpContextAccessor httpContextAccessor)
    {
        ArgumentNullException.ThrowIfNull(tokenGenerator);
        ArgumentNullException.ThrowIfNull(httpContextAccessor);

        this.tokenGenerator = tokenGenerator;
        this.httpContextAccessor = httpContextAccessor;
    }

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var user = this.httpContextAccessor.HttpContext?.User
                   ?? throw new InvalidOperationException(
                       "An HTTP request is required to call the authenticated API.");

        var token = this.tokenGenerator.GenerateToken(user);

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        return base.SendAsync(request, cancellationToken);
    }
}
