namespace EveryRecord.Domain.Rules;

/// <summary>
/// 领域规则接口
/// 定义可验证的业务规则
/// </summary>
/// <typeparam name="T">规则应用的目标类型</typeparam>
public interface IRule<in T>
{
    /// <summary>
    /// 规则名称
    /// </summary>
    string Name { get; }

    /// <summary>
    /// 规则描述
    /// </summary>
    string Description { get; }

    /// <summary>
    /// 验证规则是否通过
    /// </summary>
    /// <param name="target">要验证的目标对象</param>
    /// <returns>验证是否通过</returns>
    bool IsValid(T target);

    /// <summary>
    /// 验证规则，如果不通过则抛出异常
    /// </summary>
    /// <param name="target">要验证的目标对象</param>
    void Validate(T target);
}