using CoWork.Framework.Exceptions;

using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace CoWork.Framework.AspNetCore.Middlewares;

public class ExceptionHandlerMiddleware : IMiddleware
{
    private readonly ILogger<ExceptionHandlerMiddleware> _logger;

    public ExceptionHandlerMiddleware(ILogger<ExceptionHandlerMiddleware> logger)
    {
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (Exception e)
        {
            _logger.LogException(e);
            await HandleExceptionAsync(context, e);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext httpContext, Exception exception)
    {
        var errorCode = GetErrorCode(exception);
        var response = Response<string>.Error(errorCode, exception.ToErrorModelList());

        var message = exception.GetBaseException().Message;
        response.SetMessage(message);


        httpContext.Response.ContentType = "application/json";
        httpContext.Response.StatusCode = GetStatusCode(exception);
        await httpContext.Response.WriteAsync(response.ToJson());
    }

    private static ErrorCode GetErrorCode(Exception exception) => exception switch
    {
        NotFoundException => ErrorCode.NotFound,
        UnauthorizedException => ErrorCode.UnAuthorized,
        BadRequestException => ErrorCode.BadRequest,
        ValidationException => ErrorCode.ValidationError,
        _ => ErrorCode.ServerError
    };

    private static int GetStatusCode(Exception exception)
    {
        return exception switch
        {
            NotFoundException => StatusCodes.Status404NotFound,
            UnauthorizedException => StatusCodes.Status401Unauthorized,
            BadRequestException => StatusCodes.Status400BadRequest,
            ValidationException => StatusCodes.Status422UnprocessableEntity,
            _ => StatusCodes.Status500InternalServerError,
        };
    }
}