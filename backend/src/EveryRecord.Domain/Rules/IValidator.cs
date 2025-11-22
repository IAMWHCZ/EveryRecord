namespace EveryRecord.Domain.Rules;

/// <summary>
/// 规则验证器接口
/// 用于组合多个规则并进行批量验证
/// </summary>
/// <typeparam name="T">验证的目标类型</typeparam>
public interface IValidator<T>
{
    /// <summary>
    /// 规则集合
    /// </summary>
    IReadOnlyCollection<IRule<T>> Rules { get; }

    /// <summary>
    /// 添加规则
    /// </summary>
    /// <param name="rule">要添加的规则</param>
    void AddRule(IRule<T> rule);

    /// <summary>
    /// 验证目标对象
    /// </summary>
    /// <param name="target">要验证的目标对象</param>
    /// <returns>验证是否通过</returns>
    bool IsValid(T target);

    /// <summary>
    /// 验证目标对象并获取所有失败的规则
    /// </summary>
    /// <param name="target">要验证的目标对象</param>
    /// <returns>所有失败的规则</returns>
    IReadOnlyCollection<IRule<T>> Validate(T target);

    /// <summary>
    /// 异步验证目标对象
    /// </summary>
    /// <param name="target">要验证的目标对象</param>
    /// <returns>验证是否通过</returns>
    Task<bool> IsValidAsync(T target);

    /// <summary>
    /// 异步验证目标对象并获取所有失败的规则
    /// </summary>
    /// <param name="target">要验证的目标对象</param>
    /// <returns>所有失败的规则</returns>
    Task<IReadOnlyCollection<IRule<T>>> ValidateAsync(T target);
}