using FluentValidation;

namespace Taskify.Application.Features.Projects.Commands.CreateProject;

public class CreateProjectCommandValidator : AbstractValidator<CreateProjectCommand>
{
    public CreateProjectCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Project name is required")
            .MaximumLength(200)
            .WithMessage("Project name must not exceed 200 characters");

        RuleFor(x => x.Description)
            .NotEmpty()
            .WithMessage("Project description is required")
            .MaximumLength(1000)
            .WithMessage("Project description must not exceed 1000 characters");

        RuleFor(x => x.Key)
            .NotEmpty()
            .WithMessage("Project key is required")
            .Length(2, 10)
            .WithMessage("Project key must be between 2 and 10 characters")
            .Matches("^[A-Z]+$")
            .WithMessage("Project key must contain only uppercase letters");

        RuleFor(x => x.StartDate)
            .NotEmpty()
            .WithMessage("Start date is required");

        RuleFor(x => x.EndDate)
            .GreaterThan(x => x.StartDate)
            .When(x => x.EndDate.HasValue)
            .WithMessage("End date must be after start date");
    }
}