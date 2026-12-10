using System.Security.Claims;

namespace TodoListApp.WebApp.Authentication;

internal interface IAccessTokenGenerator
{
    string GenerateToken(ClaimsPrincipal user);
}
