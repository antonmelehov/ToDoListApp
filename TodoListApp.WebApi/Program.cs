using FluentValidation;
using Microsoft.EntityFrameworkCore;
using TodoListApp.Contracts.Common;
using TodoListApp.Contracts.TodoLists;
using TodoListApp.Contracts.TodoTasks;
using TodoListApp.WebApi.Data;
using TodoListApp.WebApi.Data.Repositories;
using TodoListApp.WebApi.DependencyInjection;
using TodoListApp.WebApi.Infrastructure.Errors;
using TodoListApp.WebApi.Infrastructure.Validation;
using TodoListApp.WebApi.Services;
using TodoListApp.WebApi.Validation.Common;
using TodoListApp.WebApi.Validation.TodoLists;
using TodoListApp.WebApi.Validation.TodoTasks;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("TodoListDb")
                       ?? throw new InvalidOperationException(
                           "Connection string 'TodoListDb' is missing.");

var usersConnectionString = builder.Configuration.GetConnectionString("UsersDb")
                            ?? throw new InvalidOperationException(
                                "Connection string 'UsersDb' is missing.");

_ = builder.Services.AddDbContext<TodoListDbContext>(options => options.UseSqlServer(connectionString));
_ = builder.Services.AddDbContext<UsersLookupDbContext>(options => options.UseSqlServer(usersConnectionString));
_ = builder.Services.AddScoped<ITodoListRepository, TodoListRepository>();
_ = builder.Services.AddScoped<ITodoTaskRepository, TodoTaskRepository>();
_ = builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
_ = builder.Services.AddScoped<IUserAccountLookup>(services =>
    services.GetRequiredService<UsersLookupDbContext>());

_ = builder.Services.AddApiAuthentication();

_ = builder.Services.AddScoped<
    IValidator<CreateTodoListRequest>,
    CreateTodoListRequestValidator>();

_ = builder.Services.AddScoped<
    IValidator<UpdateTodoListRequest>,
    UpdateTodoListRequestValidator>();

_ = builder.Services.AddScoped<
    IValidator<PaginationRequest>,
    PaginationRequestValidator>();

_ = builder.Services.AddScoped<
    IValidator<CreateTodoTaskRequest>,
    CreateTodoTaskRequestValidator>();

_ = builder.Services.AddScoped<
    IValidator<UpdateTodoTaskRequest>,
    UpdateTodoTaskRequestValidator>();

_ = builder.Services.AddScoped<
    IValidator<AssignedTasksQuery>,
    AssignedTasksQueryValidator>();

_ = builder.Services.AddScoped<
    IValidator<ChangeTodoTaskStatusRequest>,
    ChangeTodoTaskStatusRequestValidator>();

_ = builder.Services.AddScoped<
    IValidator<ReassignTodoTaskRequest>,
    ReassignTodoTaskRequestValidator>();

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
_ = builder.Services.AddScoped<
    ITodoTaskDatabaseService,
    TodoTaskDatabaseService>();

_ = builder.Services.AddSingleton(TimeProvider.System);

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
}

_ = app.UseExceptionHandler();

app.UseHttpsRedirection();

_ = app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

await app.RunAsync();
