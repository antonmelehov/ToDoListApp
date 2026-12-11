using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using TodoListApp.Contracts.Common;
using TodoListApp.Contracts.TodoLists;
using TodoListApp.WebApi.Authentication;
using TodoListApp.WebApi.Data;
using TodoListApp.WebApi.Data.Repositories;
using TodoListApp.WebApi.Infrastructure.Errors;
using TodoListApp.WebApi.Infrastructure.Validation;
using TodoListApp.WebApi.Services;
using TodoListApp.WebApi.Validation.Common;
using TodoListApp.WebApi.Validation.TodoLists;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("TodoListDb")
                       ?? throw new InvalidOperationException(
                           "Connection string 'TodoListDb' is missing.");

_ = builder.Services.AddDbContext<TodoListDbContext>(options => options.UseSqlServer(connectionString));
_ = builder.Services.AddScoped<ITodoListRepository, TodoListRepository>();
_ = builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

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

_ = builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer();

_ = builder.Services.AddAuthorization();

_ = builder.Services.AddOptions<JwtBearerOptions>(
        JwtBearerDefaults.AuthenticationScheme)
    .Configure<IOptions<JwtOptions>>((bearerOptions, jwtOptions) =>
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
            OnTokenValidated = context =>
            {
                var userId = context.Principal?
                    .FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

                if (string.IsNullOrWhiteSpace(userId))
                {
                    context.Fail("The token must contain a user identifier.");
                }

                return Task.CompletedTask;
            },
        };
    })
    .ValidateOnStart();

_ = builder.Services.AddScoped<
    IValidator<CreateTodoListRequest>,
    CreateTodoListRequestValidator>();

_ = builder.Services.AddScoped<
    IValidator<UpdateTodoListRequest>,
    UpdateTodoListRequestValidator>();

_ = builder.Services.AddScoped<
    IValidator<PaginationRequest>,
    PaginationRequestValidator>();

_ = builder.Services.AddHttpContextAccessor();
_ = builder.Services.AddScoped<ICurrentUser, HttpCurrentUser>();

_ = builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = context =>
    {
        context.ProblemDetails.Extensions["traceId"] =
            context.HttpContext.TraceIdentifier;
    };
});

_ = builder.Services.AddExceptionHandler<ApiExceptionHandler>();

_ = builder.Services.AddScoped<
    ITodoListDatabaseService,
    TodoListDatabaseService>();

_ = builder.Services.AddSingleton<TimeProvider>(TimeProvider.System);

_ = builder.Services.AddScoped(typeof(RequestValidationFilter<>));

var app = builder.Build();

if (app.Configuration.GetValue<bool>("DemoSeed:Enabled"))
{
    if (!app.Environment.IsDevelopment())
    {
        throw new InvalidOperationException("Demo seeding requires Development.");
    }

    var inputPath = app.Configuration["DemoSeed:InputPath"]
                    ?? throw new InvalidOperationException("Specify DemoSeed:InputPath.");

    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<TodoListDbContext>();

    await DemoDataSeeder.SeedAsync(db, inputPath);
    Console.WriteLine("Demo lists are ready.");
    return;
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    _ = app.MapOpenApi();

    _ = app.MapGet(
            "/api/auth-check",
            (ICurrentUser currentUser) => Results.Ok(new
            {
                UserId = currentUser.UserId,
            }))
        .RequireAuthorization();
}

_ = app.UseExceptionHandler();

app.UseHttpsRedirection();

_ = app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

await app.RunAsync();
