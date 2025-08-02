using CoWork.Framework.Localization;

namespace CoWork.Framework.Exceptions;

public class BadRequestException : Exception
{
    public BadRequestException(string value) : this()
    {
        Value = value;
    }

    public BadRequestException(string value, Exception innerException) : base(value, innerException)
    {
        Value = value;
    }

    public BadRequestException() : base(MessageResources.BadRequestMessage)
    {
    }

    public string Value { get; set; }
    public override string Message => $"{MessageResources.BadRequestMessage} - {Value}";
}