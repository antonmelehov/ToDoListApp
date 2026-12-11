using FluentValidation;
using TodoListApp.Contracts.TodoTasks;

namespace TodoListApp.WebApi.Validation.TodoTasks;

internal sealed class CreateTodoTaskRequestValidator
    : AbstractValidator<CreateTodoTaskRequest>
{
    public CreateTodoTaskRequestValidator()
    {
        _ = this.RuleFor(request => request.Title)
            .ValidTaskTitle();

        _ = this.RuleFor(request => request.Description)
            .ValidTaskDescription();

        _ = this.RuleFor(request => request.DueDate)
            .ValidTaskDueDate();
    }
}
