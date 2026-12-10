using FluentValidation;
using TodoListApp.Contracts.TodoLists;

namespace TodoListApp.WebApi.Validation.TodoLists;

internal sealed class UpdateTodoListRequestValidator
    : AbstractValidator<UpdateTodoListRequest>
{
    public UpdateTodoListRequestValidator()
    {
        _ = this.RuleFor(request => request.Title)
            .NotEmpty()
            .MaximumLength(200);

        _ = this.RuleFor(request => request.Description)
            .MaximumLength(2000);
    }
}
