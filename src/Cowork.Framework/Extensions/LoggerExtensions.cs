using Microsoft.Extensions.Logging;

namespace CoWork.Framework.Extensions;

public static class LoggerExtensions
{
    private static readonly Action<ILogger, string, Exception> _logError =
        LoggerMessage.Define<string>(LogLevel.Error, new EventId(1, nameof(LogError)), "{Error}");

    private static readonly Action<ILogger, string, Exception> _logInformation =
        LoggerMessage.Define<string>(LogLevel.Information, new EventId(2, nameof(LogInformation)), "{Info}");

    private static readonly Action<ILogger, string, Exception> _logDebug =
        LoggerMessage.Define<string>(LogLevel.Debug, new EventId(3, nameof(LogDebug)), "{Info}");

    private static readonly Action<ILogger, string, Exception> _logWarning =
        LoggerMessage.Define<string>(LogLevel.Warning, new EventId(4, nameof(LogWarning)), "{Warning}");

    private static readonly Action<ILogger, string, Exception> _logCritical =
        LoggerMessage.Define<string>(LogLevel.Critical, new EventId(5, nameof(_logCritical)), "{Critical}");

    /// <summary>
    ///     log Error using the LoggerMessage
    /// </summary>
    /// <param name="logger"></param>
    /// <param name="error"></param>
    public static void LogError(this ILogger logger, string error)
    {
        _logError(logger, error, null);
    }

    /// <summary>
    /// log Information using the LoggerMessage
    /// </summary>
    /// <param name="logger"></param>
    /// <param name="info"></param>
    public static void LogInformation(this ILogger logger, string info)
    {
        _logInformation(logger, info, null);
    }

    /// <summary>
    /// log Debug using the LoggerMessage
    /// </summary>
    /// <param name="logger"></param>
    /// <param name="info"></param>
    public static void LogDebug(this ILogger logger, string info)
    {
        _logDebug(logger, info, null);
    }

    /// <summary>
    /// log Warning using the LoggerMessage
    /// </summary>
    /// <param name="logger"></param>
    /// <param name="info"></param>
    public static void LogWarning(this ILogger logger, string info)
    {
        _logWarning(logger, info, null);
    }

    /// <summary>
    /// Log Exception As error
    /// </summary>
    /// <param name="logger"></param>
    /// <param name="exception"></param>
    public static void LogException(this ILogger logger, Exception exception)
    {
        _logError(logger, exception.Message, exception);
    }

    /// <summary>
    /// Log exception As Error With Provided message
    /// </summary>
    /// <param name="logger"></param>
    /// <param name="message"></param>
    /// <param name="exception"></param>
    public static void LogException(this ILogger logger, string message, Exception exception)
    {
        _logError(logger, message, exception);
    }

    /// <summary>
    /// exception As Critical With Provided message 
    /// </summary>
    /// <param name="logger"></param>
    /// <param name="message"></param>
    /// <param name="exception"></param>
    public static void LogCriticalException(this ILogger logger, string message, Exception exception)
    {
        _logCritical(logger, message, exception);
    }
}