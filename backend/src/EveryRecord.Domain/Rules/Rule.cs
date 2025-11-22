using EveryRecord.Domain.Exceptions;

namespace EveryRecord.Domain.Rules;

/// <summary>
/// 规则基类
/// 提供IRule接口的基本实现
/// </summary>
/// <typeparam name="T">规则应用的目标类型</typeparam>
public abstract class Rule<T> : IRule<T>
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="name">规则名称</param>
    /// <param name="description">规则描述</param>
    protected Rule(string name, string description)
    {
        Name = name;
        Description = description;
    }

    /// <inheritdoc />
    public string Name { get; }

    /// <inheritdoc />
    public string Description { get; }

    /// <inheritdoc />
    public abstract bool IsValid(T target);

    /// <inheritdoc />
    public void Validate(T target)
    {
        if (!IsValid(target))
        {
            throw new DomainRuleViolationException(Description, Name);
        }
    }
}