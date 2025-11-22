using System;

namespace EveryRecord.Http.Attributes;

/// <summary>
/// 用于隐藏API接口在Swagger文档中的显示
/// 将此特性应用于控制器或操作方法上以从Swagger文档中隐藏它们
/// C#中的特性(Attribute)用于为代码元素添加元数据
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
public class HideInSwaggerAttribute : Attribute
{
    /// <summary>
    /// 隐藏原因（可选）
    /// </summary>
    public string? Reason { get; set; }

    /// <summary>
    /// 初始化HideInSwaggerAttribute
    /// </summary>
    public HideInSwaggerAttribute()
    {
    }

    /// <summary>
    /// 初始化HideInSwaggerAttribute并指定隐藏原因
    /// </summary>
    /// <param name="reason">隐藏原因</param>
    public HideInSwaggerAttribute(string reason)
    {
        Reason = reason;
    }
}