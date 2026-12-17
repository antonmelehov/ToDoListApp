using FluentValidation;
using TodoListApp.Contracts.TodoTasks;

namespace TodoListApp.WebApi.Validation.TodoTasks;

internal sealed class ReassignTodoTaskRequestValidator
    : AbstractValidator<ReassignTodoTaskRequest>
{
    public ReassignTodoTaskRequestValidator()
    {
        _ = this.RuleFor(request => request.AssigneeEmail)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Enter the new assignee's email address.")
            .EmailAddress()
            .WithMessage("Enter a valid email address.");
    }
}
