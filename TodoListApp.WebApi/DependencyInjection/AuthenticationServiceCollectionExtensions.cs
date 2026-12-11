using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using TodoListApp.WebApi.Authentication;

namespace TodoListApp.WebApi.DependencyInjection;

internal static class AuthenticationServiceCollectionExtensions
{
    public static IServiceCollection AddApiAuthentication(
        this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        _ = services.AddOptions<JwtOptions>()
            .BindConfiguration("Jwt")
            .ValidateDataAnnotations()
            .Validate(
                HasValidSigningKey,
                "Jwt:SigningKey must be valid Base64 containing at least 32 bytes.")
            .ValidateOnStart();

        _ = services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer();

        _ = services.AddAuthorization();

        _ = services.AddOptions<JwtBearerOptions>(
                JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>(ConfigureBearerOptions)
            .ValidateOnStart();

        _ = services.AddHttpContextAccessor();
        _ = services.AddScoped<ICurrentUser, HttpCurrentUser>();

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

    private static void ConfigureBearerOptions(
        JwtBearerOptions bearerOptions,
        IOptions<JwtOptions> jwtOptions)
    {
        var settings = jwtOptions.Value;
        var keyBytes = Convert.FromBase64String(settings.SigningKey);

        bearerOptions.MapInboundClaims = false;

        bearerOptions.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = settings.Issuer,

            ValidateAudience = true,
            ValidAudience = settings.Audience,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(keyBytes),

            RequireSignedTokens = true,
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],

            ValidateLifetime = true,
            RequireExpirationTime = true,
            ClockSkew = TimeSpan.FromSeconds(30),

            NameClaimType = JwtRegisteredClaimNames.Sub,
        };

        bearerOptions.Events = new JwtBearerEvents
        {
            OnTokenValidated = ValidateUserIdentifierAsync,
        };
    }

    private static Task ValidateUserIdentifierAsync(
        TokenValidatedContext context)
    {
        var userId = context.Principal?
            .FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

        if (string.IsNullOrWhiteSpace(userId))
        {
            context.Fail("The token must contain a user identifier.");
        }

        return Task.CompletedTask;
    }
}
