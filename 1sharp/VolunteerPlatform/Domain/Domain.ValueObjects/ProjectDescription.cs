using Domain.ValueObjects.Base;
using Domain.ValueObjects.Validators;

namespace Domain.ValueObjects;

public class ProjectDescription : ValueObject<string>
{
    private static readonly IValidator<string> _defaultValidator = new ProjectDescriptionValidator();

    public ProjectDescription(string description) : this(_defaultValidator, description)
    {
    }

    public ProjectDescription(IValidator<string> validator, string description)
        : base(validator, description?.Trim() ?? string.Empty)
    {
    }
}