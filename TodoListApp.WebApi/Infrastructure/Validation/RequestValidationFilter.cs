using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace TodoListApp.WebApi.Infrastructure.Validation;

internal sealed class RequestValidationFilter<TRequest> : IAsyncActionFilter
    where TRequest : class
{
    private readonly IValidator<TRequest> validator;

    public RequestValidationFilter(IValidator<TRequest> validator)
    {
        ArgumentNullException.ThrowIfNull(validator);

        this.validator = validator;
    }

    public async Task OnActionExecutionAsync(
        ActionExecutingContext context,
        ActionExecutionDelegate next)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(next);

        var request = context.ActionArguments.Values
                          .OfType<TRequest>()
                          .SingleOrDefault()
                      ?? throw new InvalidOperationException(
                          $"The action must have a non-null {typeof(TRequest).Name} argument.");

        var validation = await this.validator.ValidateAsync(
            request,
            context.HttpContext.RequestAborted);

        if (validation.IsValid)
        {
            _ = await next();
            return;
        }

        foreach (var failure in validation.Errors)
        {
            context.ModelState.AddModelError(
                failure.PropertyName,
                failure.ErrorMessage);
        }

        if (context.Controller is not ControllerBase controller)
        {
            throw new InvalidOperationException(
                "Request validation requires an MVC controller.");
        }

        context.Result = controller.ValidationProblem(context.ModelState);
    }
}
