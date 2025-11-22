using System.Collections.Generic;
using System.Linq;

namespace EveryRecord.Domain.Common;

/// <summary>
/// 值对象基类
/// 值对象是不可变的，通过其属性值来比较相等性
/// </summary>
public abstract class ValueObject
{
    /// <summary>
    /// 获取所有用于比较的值的属性
    /// </summary>
    /// <returns>属性值的集合</returns>
    protected abstract IEnumerable<object> GetEqualityComponents();

    /// <summary>
    /// 比较值对象是否相等
    /// </summary>
    public override bool Equals(object? obj)
    {
        if (obj is null || obj.GetType() != GetType())
        {
            return false;
        }

        var valueObject = (ValueObject)obj;

        return GetEqualityComponents()
            .SequenceEqual(valueObject.GetEqualityComponents());
    }

    /// <summary>
    /// 获取值对象的哈希码
    /// </summary>
    public override int GetHashCode()
    {
        return GetEqualityComponents()
            .Select(x => x?.GetHashCode() ?? 0)
            .Aggregate((x, y) => x ^ y);
    }

    /// <summary>
    /// 相等运算符
    /// </summary>
    public static bool operator ==(ValueObject? left, ValueObject? right)
    {
        if (left is null && right is null)
        {
            return true;
        }

        if (left is null || right is null)
        {
            return false;
        }

        return left.Equals(right);
    }

    /// <summary>
    /// 不等运算符
    /// </summary>
    public static bool operator !=(ValueObject? left, ValueObject? right)
    {
        return !(left == right);
    }

    /// <summary>
    /// 创建值对象的副本
    /// </summary>
    /// <returns>值对象的新副本</returns>
    public virtual ValueObject Copy()
    {
        // 默认实现：返回当前实例（对于不可变对象，这是安全的）
        return this;
    }
}