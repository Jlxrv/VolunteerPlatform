namespace Domain.ValueObjects.Exceptions;

public class DomainValueObjectException : Exception
{
    public DomainValueObjectException()
    {
    }

    public DomainValueObjectException(string message) : base(message)
    {
    }

    public DomainValueObjectException(string message, Exception innerException) : base(message, innerException)
    {
    }
}

public sealed class ValueObjectValidatorNullException : DomainValueObjectException
{
    public ValueObjectValidatorNullException(string paramName)
        : base($"Validator cannot be null. Parameter: {paramName}")
    {
    }
}

public sealed class ValueObjectEmptyValueException : DomainValueObjectException
{
    public ValueObjectEmptyValueException(string paramName, string message)
        : base($"{message} Parameter: {paramName}")
    {
    }
}

public sealed class ValueObjectLengthExceededException : DomainValueObjectException
{
    public ValueObjectLengthExceededException(string paramName, int actualLength, int maxLength)
        : base($"Value is too long. Parameter: {paramName}, actual length: {actualLength}, max length: {maxLength}")
    {
    }
}

public sealed class ValueObjectInvalidFormatException : DomainValueObjectException
{
    public ValueObjectInvalidFormatException(string paramName, string message)
        : base($"{message} Parameter: {paramName}")
    {
    }
}
