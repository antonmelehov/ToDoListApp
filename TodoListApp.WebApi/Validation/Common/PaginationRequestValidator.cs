using FluentValidation;
using TodoListApp.Contracts.Common;

namespace TodoListApp.WebApi.Validation.Common;

internal sealed class PaginationRequestValidator
    : AbstractValidator<PaginationRequest>
{
    public PaginationRequestValidator()
    {
        _ = this.RuleFor(request => request.PageNumber)
            .GreaterThanOrEqualTo(1);

        _ = this.RuleFor(request => request.PageSize)
            .InclusiveBetween(1, 100);
    }
}
