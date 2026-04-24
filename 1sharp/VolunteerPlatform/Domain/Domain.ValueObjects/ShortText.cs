using Domain.ValueObjects.Base;
using Domain.ValueObjects.Validators;

namespace Domain.ValueObjects;

public class ShortText : ValueObject<string>
{
    private static readonly IValidator<string> _defaultValidator = new ShortTextValidator();

    public ShortText(string text) : this(_defaultValidator, text)
    {
    }

    public ShortText(IValidator<string> validator, string text)
        : base(validator, text?.Trim() ?? string.Empty)
    {
    }
}