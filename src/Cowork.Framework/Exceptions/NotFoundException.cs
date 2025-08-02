using CoWork.Framework.Localization;

namespace CoWork.Framework.Exceptions;

public class NotFoundException : Exception
{
    public NotFoundException(string value) : this()
    {
        Value = value;
    }

    public NotFoundException(string value, Exception innerException) : base(value, innerException)
    {
        Value = value;
    }

    public NotFoundException() : base(MessageResources.NotFoundMessage)
    {
    }

    public string Value { get; set; }

    public override string Message => $"{MessageResources.NotFoundMessage} - {Value}";
}