namespace EveryRecord.Domain.Exceptions;

/// <summary>
/// 领域异常基类
/// 所有领域层异常的基础
/// </summary>
public abstract class DomainException : Exception
{
    /// <summary>
    /// 异常代码
    /// </summary>
    public string ErrorCode { get; }

    /// <summary>
    /// 是否记录详细错误信息
    /// </summary>
    public bool ShouldLog { get; }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="shouldLog">是否记录详细错误信息</param>
    /// <param name="innerException">内部异常</param>
    protected DomainException(
        string message,
        string errorCode = "DOMAIN_ERROR",
        bool shouldLog = true,
        Exception? innerException = null)
        : base(message, innerException)
    {
        ErrorCode = errorCode;
        ShouldLog = shouldLog;
    }
}