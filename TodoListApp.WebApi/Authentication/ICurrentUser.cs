namespace TodoListApp.WebApi.Authentication;

internal interface ICurrentUser
{
    string UserId { get; }
}
