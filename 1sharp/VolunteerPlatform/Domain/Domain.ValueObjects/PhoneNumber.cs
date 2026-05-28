using Domain.ValueObjects.Base;
using Domain.ValueObjects.Validators;

namespace Domain.ValueObjects;

public class PhoneNumber : ValueObject<string>
{
    private static readonly IValidator<string> _defaultValidator = new PhoneNumberValidator();

    public PhoneNumber(string phoneNumber) : this(_defaultValidator, phoneNumber)
    {
    }

    public PhoneNumber(IValidator<string> validator, string phoneNumber)
        : base(validator, phoneNumber?.Trim() ?? string.Empty)
    {
    }
}