using FluentValidation;
using TodoListApp.Contracts.TodoTasks;

namespace TodoListApp.WebApi.Validation.TodoTasks;

internal sealed class UpdateTodoTaskRequestValidator
    : AbstractValidator<UpdateTodoTaskRequest>
{
    public UpdateTodoTaskRequestValidator()
    {
        _ = this.RuleFor(request => request.Title)
            .ValidTaskTitle();

        _ = this.RuleFor(request => request.Description)
            .ValidTaskDescription();

        _ = this.RuleFor(request => request.DueDate)
            .ValidTaskDueDate();

        _ = this.RuleFor(request => request.Status)
            .IsInEnum();
    }
}
