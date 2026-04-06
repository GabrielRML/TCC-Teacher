using FluentValidation;
using TeacherAPI.Application.Dtos;

namespace TeacherAPI.Application.Validators;

public sealed class CreateProfessorRequestValidator : AbstractValidator<CreateProfessorRequest>
{
    public CreateProfessorRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Subject).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(150);
    }
}