using FluentValidation;
using TodoListApp.Contracts.TodoTasks;

namespace TodoListApp.WebApi.Validation.TodoTasks;

internal static class TodoTaskValidationExtensions
{
    public static IRuleBuilderOptions<T, string> ValidTaskTitle<T>(
        this IRuleBuilder<T, string> ruleBuilder)
    {
        return ruleBuilder
            .NotEmpty()
            .MaximumLength(TodoTaskLimits.TitleMaxLength);
    }

    public static IRuleBuilderOptions<T, string?> ValidTaskDescription<T>(
        this IRuleBuilder<T, string?> ruleBuilder)
    {
        return ruleBuilder
            .MaximumLength(TodoTaskLimits.DescriptionMaxLength);
    }

    public static IRuleBuilderOptions<T, DateOnly> ValidTaskDueDate<T>(
        this IRuleBuilder<T, DateOnly> ruleBuilder)
    {
        return ruleBuilder
            .NotEmpty()
            .WithMessage("A due date is required.");
    }
}
