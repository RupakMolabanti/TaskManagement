using FluentValidation;

public class ProjectDtoValidator : AbstractValidator<ProjectDto>
{
    public ProjectDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Project name is required.")
            .MaximumLength(100).WithMessage("Project name maximum length exceeded.");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Description maximum length exceeded.");

        RuleFor(x => x.OwnerId)
            .GreaterThan(0).WithMessage("OwnerId must be specified.");
    }
}
