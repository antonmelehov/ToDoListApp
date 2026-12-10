using Microsoft.IdentityModel.JsonWebTokens;

namespace TodoListApp.WebApi.Authentication;

internal sealed class HttpCurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor httpContextAccessor;

    public HttpCurrentUser(IHttpContextAccessor httpContextAccessor)
    {
        ArgumentNullException.ThrowIfNull(httpContextAccessor);

        this.httpContextAccessor = httpContextAccessor;
    }

    public string UserId
    {
        get
        {
            var user = this.httpContextAccessor.HttpContext?.User;

            if (user?.Identity?.IsAuthenticated != true)
            {
                throw new InvalidOperationException(
                    "The current user requires an authenticated HTTP request.");
            }

            var userId = user.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

            if (string.IsNullOrWhiteSpace(userId))
            {
                throw new InvalidOperationException(
                    "The authenticated user has no user identifier.");
            }

            return userId;
        }
    }
}
