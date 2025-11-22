namespace EveryRecord.Application.Interfaces.Logging;

public interface ILoggerService
{
    void LogInformation(string message, params object[] args);
    void LogWarning(string message, params object[] args);
    void LogError(string message, params object[] args);
    void LogError(Exception exception, string message, params object[] args);
    void LogDebug(string message, params object[] args);
    void LogCritical(string message, params object[] args);
    void LogCritical(Exception exception, string message, params object[] args);
    
    void LogInformationWithUser(string userId, string message, params object[] args);
    void LogWarningWithUser(string userId, string message, params object[] args);
    void LogErrorWithUser(string userId, string message, params object[] args);
    void LogErrorWithUser(string userId, Exception exception, string message, params object[] args);
}