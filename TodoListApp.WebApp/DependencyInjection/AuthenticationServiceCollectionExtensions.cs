using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApp.Authentication;
using TodoListApp.WebApp.Data;

namespace TodoListApp.WebApp.DependencyInjection;

internal static class AuthenticationServiceCollectionExtensions
{
    public static IServiceCollection AddWebAppAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        var connectionString = configuration.GetConnectionString("UsersDb")
            ?? throw new InvalidOperationException(
                "Connection string 'UsersDb' is missing.");

        _ = services.AddDbContext<UsersDbContext>(options =>
            options.UseSqlServer(connectionString));

        _ = services.AddIdentityCore<IdentityUser>()
            .AddEntityFrameworkStores<UsersDbContext>()
            .AddSignInManager();

        _ = services
            .AddAuthentication(IdentityConstants.ApplicationScheme)
            .AddIdentityCookies();

        _ = services.ConfigureApplicationCookie(options =>
        {
            options.Cookie.Name = "TodoListApp.WebApp.Auth";
            options.Cookie.HttpOnly = true;
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            options.Cookie.SameSite = SameSiteMode.Lax;

            options.LoginPath = "/Account/Login";
            options.ExpireTimeSpan = TimeSpan.FromHours(1);
            options.SlidingExpiration = true;
        });

        _ = services.AddOptions<JwtOptions>()
            .BindConfiguration("Jwt")
            .ValidateDataAnnotations()
            .Validate(
                HasValidSigningKey,
                "Jwt:SigningKey must be valid Base64 containing at least 32 bytes.")
            .ValidateOnStart();

        _ = services.AddSingleton(TimeProvider.System);
        _ = services.AddSingleton<IAccessTokenGenerator, JwtAccessTokenGenerator>();

        return services;
    }

    private static bool HasValidSigningKey(JwtOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.SigningKey))
        {
            return false;
        }

        try
        {
            return Convert.FromBase64String(options.SigningKey).Length >= 32;
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
