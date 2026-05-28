using Domain.ValueObjects.Base;
using Domain.ValueObjects.Validators;

namespace Domain.ValueObjects;

public class FullName : ValueObject<string>
{
    private static readonly IValidator<string> _defaultValidator = new FullNameValidator();

    public FullName(string fullName) : this(_defaultValidator, fullName)
    {
    }

    public FullName(IValidator<string> validator, string fullName)
        : base(validator, fullName?.Trim() ?? string.Empty)
    {
    }
}