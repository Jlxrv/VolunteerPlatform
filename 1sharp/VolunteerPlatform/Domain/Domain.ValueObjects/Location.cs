using Domain.ValueObjects.Base;
using Domain.ValueObjects.Validators;

namespace Domain.ValueObjects;

public class Location : ValueObject<string>
{
    private static readonly IValidator<string> _defaultValidator = new LocationValidator();

    public Location(string location) : this(_defaultValidator, location)
    {
    }

    public Location(IValidator<string> validator, string location)
        : base(validator, location?.Trim() ?? string.Empty)
    {
    }
}