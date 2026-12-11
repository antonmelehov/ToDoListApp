using FluentValidation;
using TodoListApp.Contracts.TodoTasks;

namespace TodoListApp.WebApi.Validation.TodoTasks;

internal sealed class AssignedTasksQueryValidator
    : AbstractValidator<AssignedTasksQuery>
{
    public AssignedTasksQueryValidator()
    {
        _ = this.RuleFor(query => query.Status)
            .IsInEnum();

        _ = this.RuleFor(query => query.SortBy)
            .IsInEnum();
    }
}
