using FluentValidation;
using StudentManagement.Application.DTOs;

namespace StudentManagement.Application.Validators;

/// <summary>
/// Validates <see cref="StudentRequestDto"/> input before processing.
/// </summary>
public class StudentRequestDtoValidator : AbstractValidator<StudentRequestDto>
{
    public StudentRequestDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(100).WithMessage("Name must not exceed 100 characters.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("A valid email address is required.")
            .MaximumLength(150).WithMessage("Email must not exceed 150 characters.");

        RuleFor(x => x.Age)
            .GreaterThan(0).WithMessage("Age must be greater than 0");

        RuleFor(x => x.Course)
            .NotEmpty().WithMessage("Course is required.")
            .MaximumLength(100).WithMessage("Course must not exceed 100 characters.");
    }
}
