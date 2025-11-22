using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EveryRecord.Domain.Rules;

/// <summary>
/// 验证器实现类
/// 提供IValidator接口的具体实现
/// </summary>
/// <typeparam name="T">验证的目标类型</typeparam>
public class Validator<T> : IValidator<T>
{
    private readonly List<IRule<T>> _rules = new();

    /// <inheritdoc />
    public IReadOnlyCollection<IRule<T>> Rules => _rules.AsReadOnly();

    /// <inheritdoc />
    public void AddRule(IRule<T> rule)
    {
        _rules.Add(rule);
    }

    /// <inheritdoc />
    public bool IsValid(T target)
    {
        return _rules.All(rule => rule.IsValid(target));
    }

    /// <inheritdoc />
    public IReadOnlyCollection<IRule<T>> Validate(T target)
    {
        return _rules.Where(rule => !rule.IsValid(target)).ToList().AsReadOnly();
    }

    /// <inheritdoc />
    public async Task<bool> IsValidAsync(T target)
    {
        // 同步规则的异步包装
        return await Task.FromResult(IsValid(target));
    }

    /// <inheritdoc />
    public async Task<IReadOnlyCollection<IRule<T>>> ValidateAsync(T target)
    {
        // 同步规则的异步包装
        return await Task.FromResult(Validate(target));
    }
}