using Domain.ValueObjects.Base;
using Domain.ValueObjects.Validators;

namespace Domain.ValueObjects;

public class Email : ValueObject<string>
{
    private static readonly IValidator<string> _defaultValidator = new EmailValidator();

    public Email(string email) : this(_defaultValidator, email)
    {
    }

    public Email(IValidator<string> validator, string email)
        : base(validator, email?.Trim() ?? string.Empty)
    {
    }
}