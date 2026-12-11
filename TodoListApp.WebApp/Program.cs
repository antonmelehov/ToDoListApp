using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApp.Authentication;
using TodoListApp.WebApp.Data;
using TodoListApp.WebApp.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
_ = builder.Services.AddControllersWithViews();
_ = builder.Services.AddWebAppAuthentication(builder.Configuration);
_ = builder.Services.AddTodoListApiClient(builder.Configuration);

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
