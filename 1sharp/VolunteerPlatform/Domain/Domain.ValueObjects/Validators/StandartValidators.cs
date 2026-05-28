using System.Text.RegularExpressions;
using Domain.ValueObjects.Base;
using Domain.ValueObjects.Exceptions;

namespace Domain.ValueObjects.Validators;

public sealed class FullNameValidator : IValidator<string>
{
    public const int MaxLength = 120;

    public void Validate(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ValueObjectEmptyValueException(nameof(value), "Full name cannot be empty.");

        if (value.Length > MaxLength)
            throw new ValueObjectLengthExceededException(nameof(value), value.Length, MaxLength);

        if (value.Any(char.IsDigit))
            throw new ValueObjectInvalidFormatException(nameof(value), "Full name cannot contain digits.");
    }
}

public sealed class EmailValidator : IValidator<string>
{
    public const int MaxLength = 254;
    private static readonly Regex EmailRegex = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public void Validate(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ValueObjectEmptyValueException(nameof(value), "Email cannot be empty.");

        if (value.Length > MaxLength)
            throw new ValueObjectLengthExceededException(nameof(value), value.Length, MaxLength);

        if (!EmailRegex.IsMatch(value))
            throw new ValueObjectInvalidFormatException(nameof(value), "Email has invalid format.");
    }
}

public sealed class PhoneNumberValidator : IValidator<string>
{
    public const int MaxLength = 20;
    private static readonly Regex PhoneRegex = new(@"^\+?[0-9()\-\s]{7,20}$", RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public void Validate(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ValueObjectEmptyValueException(nameof(value), "Phone number cannot be empty.");

        if (value.Length > MaxLength)
            throw new ValueObjectLengthExceededException(nameof(value), value.Length, MaxLength);

        if (!PhoneRegex.IsMatch(value))
            throw new ValueObjectInvalidFormatException(nameof(value), "Phone number has invalid format.");
    }
}

public sealed class ProjectTitleValidator : IValidator<string>
{
    public const int MaxLength = 150;

    public void Validate(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ValueObjectEmptyValueException(nameof(value), "Project title cannot be empty.");

        if (value.Length > MaxLength)
            throw new ValueObjectLengthExceededException(nameof(value), value.Length, MaxLength);
    }
}

public sealed class ProjectDescriptionValidator : IValidator<string>
{
    public const int MaxLength = 2000;

    public void Validate(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ValueObjectEmptyValueException(nameof(value), "Project description cannot be empty.");

        if (value.Length > MaxLength)
            throw new ValueObjectLengthExceededException(nameof(value), value.Length, MaxLength);
    }
}

public sealed class LocationValidator : IValidator<string>
{
    public const int MaxLength = 200;

    public void Validate(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ValueObjectEmptyValueException(nameof(value), "Location cannot be empty.");

        if (value.Length > MaxLength)
            throw new ValueObjectLengthExceededException(nameof(value), value.Length, MaxLength);
    }
}

public sealed class ShortTextValidator : IValidator<string>
{
    public const int MaxLength = 500;

    public void Validate(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ValueObjectEmptyValueException(nameof(value), "Text cannot be empty.");

        if (value.Length > MaxLength)
            throw new ValueObjectLengthExceededException(nameof(value), value.Length, MaxLength);
    }
}