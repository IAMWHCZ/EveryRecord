using System.Collections.Generic;
using System.Linq;

namespace EveryRecord.Domain.ValueObjects;

/// <summary>
/// 值对象基类
/// 提供值对象的相等性比较等基础功能
/// </summary>
public abstract class ValueObject
{
    /// <summary>
    /// 获取用于相等性比较的原子值
    /// </summary>
    /// <returns>原子值集合</returns>
    protected abstract IEnumerable<object> GetEqualityComponents();

    /// <summary>
    /// 确定两个对象是否相等
    /// </summary>
    /// <param name="obj">要比较的对象</param>
    /// <returns>如果对象相等，则为true；否则为false</returns>
    public override bool Equals(object? obj)
    {
        if (obj is null || obj.GetType() != GetType())
        {
            return false;
        }

        var other = (ValueObject)obj;
        return GetEqualityComponents().SequenceEqual(other.GetEqualityComponents());
    }

    /// <summary>
    /// 获取对象的哈希代码
    /// </summary>
    /// <returns>哈希代码</returns>
    public override int GetHashCode()
    {
        return GetEqualityComponents()
            .Select(x => x?.GetHashCode() ?? 0)
            .Aggregate((x, y) => x ^ y);
    }

    /// <summary>
    /// 相等运算符重载
    /// </summary>
    /// <param name="left">左操作数</param>
    /// <param name="right">右操作数</param>
    /// <returns>如果相等，则为true；否则为false</returns>
    public static bool operator ==(ValueObject? left, ValueObject? right)
    {
        return Equals(left, right);
    }

    /// <summary>
    /// 不等运算符重载
    /// </summary>
    /// <param name="left">左操作数</param>
    /// <param name="right">右操作数</param>
    /// <returns>如果不相等，则为true；否则为false</returns>
    public static bool operator !=(ValueObject? left, ValueObject? right)
    {
        return !Equals(left, right);
    }
}