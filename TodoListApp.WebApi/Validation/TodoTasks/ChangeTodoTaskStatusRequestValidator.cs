using FluentValidation;
using TodoListApp.Contracts.TodoTasks;

namespace TodoListApp.WebApi.Validation.TodoTasks;

internal sealed class ChangeTodoTaskStatusRequestValidator
    : AbstractValidator<ChangeTodoTaskStatusRequest>
{
    public ChangeTodoTaskStatusRequestValidator()
    {
        _ = this.RuleFor(request => request.Status)
            .IsInEnum();
    }
}
