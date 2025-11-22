namespace EveryRecord.Domain.Exceptions;

/// <summary>
/// 领域规则违反异常
/// 当领域规则被违反时抛出
/// </summary>
public class DomainRuleViolationException : DomainException
{
    /// <summary>
    /// 规则名称
    /// </summary>
    public string RuleName { get; }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="ruleName">规则名称</param>
    public DomainRuleViolationException(string message, string ruleName)
        : base(message, "DOMAIN_RULE_VIOLATION")
    {
        RuleName = ruleName;
    }
}