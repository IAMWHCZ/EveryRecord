using EveryRecord.Application.Interfaces.Logging;
using Microsoft.Extensions.Logging;
using Serilog.Context;

namespace EveryRecord.Infrastructure.Services.Logging;

public class LoggerService(ILogger<LoggerService> logger) : ILoggerService
{
    public void LogInformation(string message, params object[] args)
    {
        logger.LogInformation(message, args);
    }

    public void LogWarning(string message, params object[] args)
    {
        logger.LogWarning(message, args);
    }

    public void LogError(string message, params object[] args)
    {
        logger.LogError(message, args);
    }

    public void LogError(Exception exception, string message, params object[] args)
    {
        logger.LogError(exception, message, args);
    }

    public void LogDebug(string message, params object[] args)
    {
        logger.LogDebug(message, args);
    }

    public void LogCritical(string message, params object[] args)
    {
        logger.LogCritical(message, args);
    }

    public void LogCritical(Exception exception, string message, params object[] args)
    {
        logger.LogCritical(exception, message, args);
    }

    public void LogInformationWithUser(string userId, string message, params object[] args)
    {
        using (LogContext.PushProperty("UserId", userId))
        {
            logger.LogInformation(message, args);
        }
    }

    public void LogWarningWithUser(string userId, string message, params object[] args)
    {
        using (LogContext.PushProperty("UserId", userId))
        {
            logger.LogWarning(message, args);
        }
    }

    public void LogErrorWithUser(string userId, string message, params object[] args)
    {
        using (LogContext.PushProperty("UserId", userId))
        {
            logger.LogError(message, args);
        }
    }

    public void LogErrorWithUser(string userId, Exception exception, string message, params object[] args)
    {
        using (LogContext.PushProperty("UserId", userId))
        {
            logger.LogError(exception, message, args);
        }
    }
}