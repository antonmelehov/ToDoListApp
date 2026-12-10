namespace TodoListApp.WebApp.Authentication;

internal sealed class DevelopmentTokenRequest
{
    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;
}
