using FluentValidation;
using TeacherAPI.Application.Dtos;

namespace TeacherAPI.Application.Validators;

public sealed class SearchProfessorRequestValidator : AbstractValidator<SearchProfessorRequest>
{
    public SearchProfessorRequestValidator()
    {
        RuleFor(x => x.OrderBy)
            .Must(x => string.IsNullOrWhiteSpace(x) || string.Equals(x, "name", StringComparison.OrdinalIgnoreCase))
            .WithMessage("Only orderBy=name is supported.");

        RuleFor(x => x.Limit)
            .GreaterThan(0)
            .When(x => x.Limit.HasValue);
    }
}