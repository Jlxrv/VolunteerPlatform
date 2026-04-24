using Domain.ValueObjects.Base;
using Domain.ValueObjects.Validators;

namespace Domain.ValueObjects;

public class ProjectTitle : ValueObject<string>
{
    private static readonly IValidator<string> _defaultValidator = new ProjectTitleValidator();

    public ProjectTitle(string title) : this(_defaultValidator, title)
    {
    }

    public ProjectTitle(IValidator<string> validator, string title)
        : base(validator, title?.Trim() ?? string.Empty)
    {
    }
}