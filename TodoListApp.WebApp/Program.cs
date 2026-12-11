using System.Net.Http.Headers;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApp.Authentication;
using TodoListApp.WebApp.Data;
using TodoListApp.WebApp.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var usersConnectionString = builder.Configuration.GetConnectionString("UsersDb")
                            ?? throw new InvalidOperationException(
                                "Connection string 'UsersDb' is missing.");

_ = builder.Services.AddDbContext<UsersDbContext>(options =>
    options.UseSqlServer(usersConnectionString));

_ = builder.Services.AddIdentityCore<IdentityUser>()
    .AddEntityFrameworkStores<UsersDbContext>()
    .AddSignInManager();

_ = builder.Services
    .AddAuthentication(IdentityConstants.ApplicationScheme)
    .AddIdentityCookies();

_ = builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "TodoListApp.WebApp.Auth";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Lax;

    options.LoginPath = "/Account/Login";
    options.ExpireTimeSpan = TimeSpan.FromHours(1);
    options.SlidingExpiration = true;
});

_ = builder.Services.AddOptions<JwtOptions>()
    .BindConfiguration("Jwt")
    .ValidateDataAnnotations()
    .Validate(
        options =>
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
        },
        "Jwt:SigningKey must be valid Base64 containing at least 32 bytes.")
    .ValidateOnStart();

_ = builder.Services.AddSingleton(TimeProvider.System);
_ = builder.Services.AddSingleton<IAccessTokenGenerator, JwtAccessTokenGenerator>();

_ = builder.Services.AddHttpContextAccessor();
_ = builder.Services.AddTransient<ApiAccessTokenHandler>();

var apiBaseAddressValue =
    builder.Configuration["TodoListApi:BaseAddress"];

if (!Uri.TryCreate(
        apiBaseAddressValue,
        UriKind.Absolute,
        out var apiBaseAddress)
    || apiBaseAddress.Scheme != Uri.UriSchemeHttps)
{
    throw new InvalidOperationException(
        "TodoListApi:BaseAddress must be an absolute HTTPS URL.");
}

_ = builder.Services
    .AddHttpClient<ITodoListWebApiService, TodoListWebApiService>(client =>
    {
        client.BaseAddress = apiBaseAddress;
        client.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json"));
    })
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
    {
        UseCookies = false,
        AllowAutoRedirect = false,
    })
    .AddHttpMessageHandler<ApiAccessTokenHandler>();

var app = builder.Build();

if (app.Configuration.GetValue<bool>("DemoSeed:Enabled"))
{
    if (!app.Environment.IsDevelopment())
    {
        throw new InvalidOperationException("Demo seeding requires Development.");
    }

    var password = app.Configuration["DemoSeed:Password"]
                   ?? throw new InvalidOperationException("Set DemoSeed:Password using .NET User Secrets.");

    var outputPath = app.Configuration["DemoSeed:OutputPath"]
                     ?? throw new InvalidOperationException("Specify DemoSeed:OutputPath.");

    await using var scope = app.Services.CreateAsyncScope();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

    await DemoUserSeeder.SeedAsync(userManager, password, outputPath);
    Console.WriteLine($"Demo user IDs written to {outputPath}");
    return;
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    _ = app.UseExceptionHandler("/Home/Error");
    _ = app.UseHsts();
}

if (app.Environment.IsDevelopment())
{
    _ = app.MapPost(
            "/dev/token",
            async Task<IResult> (
                [FromBody] DevelopmentTokenRequest request,
                SignInManager<IdentityUser> signInManager,
                IAccessTokenGenerator tokenGenerator,
                HttpContext context) =>
            {
                context.Response.Headers.CacheControl = "no-store";

                if (string.IsNullOrWhiteSpace(request.Email)
                    || string.IsNullOrWhiteSpace(request.Password))
                {
                    return Results.BadRequest(new
                    {
                        Message = "Email and password are required.",
                    });
                }

                var user = await signInManager.UserManager
                    .FindByEmailAsync(request.Email.Trim());

                if (user is null)
                {
                    return Results.Unauthorized();
                }

                var result = await signInManager.CheckPasswordSignInAsync(
                    user,
                    request.Password,
                    lockoutOnFailure: true);

                if (!result.Succeeded)
                {
                    return Results.Unauthorized();
                }

                if (await signInManager.IsTwoFactorEnabledAsync(user))
                {
                    return Results.Unauthorized();
                }

                var principal = await signInManager.CreateUserPrincipalAsync(user);
                var token = tokenGenerator.GenerateToken(principal);

                return Results.Ok(new
                {
                    AccessToken = token,
                    TokenType = "Bearer",
                });
            })
        .AllowAnonymous();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

await app.RunAsync();
