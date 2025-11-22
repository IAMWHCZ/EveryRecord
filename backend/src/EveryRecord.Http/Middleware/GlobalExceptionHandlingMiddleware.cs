using System.Net;

namespace EveryRecord.Http.Middleware;

/// <summary>
/// 全局异常处理中间件
/// </summary>
public class GlobalExceptionHandlingMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An unhandled exception occurred");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var response = new
        {
            Success = false,
            Message = GetExceptionMessage(exception),
            Data = (object?)null,
            Version = "1.0",
            Timestamp = DateTime.UtcNow
        };

        context.Response.StatusCode = GetStatusCode(exception);
        await context.Response.WriteAsJsonAsync(response);
    }

    private static int GetStatusCode(Exception exception)
    {
        return exception switch
        {
            ArgumentException => (int)HttpStatusCode.BadRequest,
            FluentValidation.ValidationException => (int)HttpStatusCode.BadRequest,
            KeyNotFoundException => (int)HttpStatusCode.NotFound,
            UnauthorizedAccessException => (int)HttpStatusCode.Unauthorized,
            _ => (int)HttpStatusCode.InternalServerError
        };
    }

    private static string GetExceptionMessage(Exception exception)
    {
        return exception switch
        {
            ArgumentException => exception.Message,
            FluentValidation.ValidationException validationEx => string.Join("; ", validationEx.Errors.Select(e => e.ErrorMessage)),
            KeyNotFoundException => exception.Message,
            _ => "An internal server error occurred"
        };
    }
}

/// <summary>
/// 全局异常处理中间件扩展
/// </summary>
public static class GlobalExceptionHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseGlobalExceptionHandling(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<GlobalExceptionHandlingMiddleware>();
    }
}