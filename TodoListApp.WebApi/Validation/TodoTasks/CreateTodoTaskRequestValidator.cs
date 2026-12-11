using FluentValidation;
using TodoListApp.Contracts.TodoTasks;

namespace TodoListApp.WebApi.Validation.TodoTasks;

internal sealed class CreateTodoTaskRequestValidator
    : AbstractValidator<CreateTodoTaskRequest>
{
    public CreateTodoTaskRequestValidator()
    {
        _ = this.RuleFor(request => request.Title)
            .NotEmpty()
            .MaximumLength(TodoTaskLimits.TitleMaxLength);

        _ = this.RuleFor(request => request.Description)
            .MaximumLength(TodoTaskLimits.DescriptionMaxLength);

        _ = this.RuleFor(request => request.DueDate)
            .NotEmpty()
            .WithMessage("A due date is required.");
    }
}
