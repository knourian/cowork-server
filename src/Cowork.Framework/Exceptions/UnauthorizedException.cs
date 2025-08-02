using CoWork.Framework.Localization;

namespace CoWork.Framework.Exceptions;

public class UnauthorizedException : Exception
{
    public UnauthorizedException(string message) : base(message)
    {
    }

    public UnauthorizedException(string message, Exception innerException) : base(message, innerException)
    {
    }

    public UnauthorizedException() : base(MessageResources.UnAuthorizedMessage)
    {
    }
}