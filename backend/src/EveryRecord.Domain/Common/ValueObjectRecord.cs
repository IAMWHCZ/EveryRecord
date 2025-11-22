using System.Collections.Generic;

namespace EveryRecord.Domain.Common;

/// <summary>
/// 值对象基类的扩展
/// 提供值对象的基础功能扩展
/// </summary>
public abstract class ValueObjectRecord : ValueObject
{
    /// <summary>
    /// 重写获取相等组件的方法
    /// 子类可以选择性地重写此方法以提供自定义相等性逻辑
    /// </summary>
    protected override IEnumerable<object> GetEqualityComponents()
    {
        // 提供一个默认实现
        // 子类应该根据需要重写此方法
        yield break;
    }
}