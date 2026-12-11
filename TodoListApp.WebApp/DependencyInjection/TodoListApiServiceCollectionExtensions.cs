using System.Net.Http.Headers;
using TodoListApp.WebApp.Authentication;
using TodoListApp.WebApp.Services;

namespace TodoListApp.WebApp.DependencyInjection;

internal static class TodoListApiServiceCollectionExtensions
{
    public static IServiceCollection AddTodoListApiClient(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        var baseAddressValue = configuration["TodoListApi:BaseAddress"];

        if (!Uri.TryCreate(
                baseAddressValue,
                UriKind.Absolute,
                out var baseAddress)
            || baseAddress.Scheme != Uri.UriSchemeHttps)
        {
            throw new InvalidOperationException(
                "TodoListApi:BaseAddress must be an absolute HTTPS URL.");
        }

        _ = services.AddHttpContextAccessor();
        _ = services.AddTransient<ApiAccessTokenHandler>();

        _ = services
            .AddHttpClient("TodoListApi", client =>
            {
                client.BaseAddress = baseAddress;

                client.DefaultRequestHeaders.Accept.Add(
                    new MediaTypeWithQualityHeaderValue("application/json"));
            })
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
            {
                UseCookies = false,
                AllowAutoRedirect = false,
            })
            .AddHttpMessageHandler<ApiAccessTokenHandler>()
            .AddTypedClient<ITodoListWebApiService, TodoListWebApiService>()
            .AddTypedClient<ITodoTaskWebApiService, TodoTaskWebApiService>();

        return services;
    }
}
