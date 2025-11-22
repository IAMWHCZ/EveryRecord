namespace EveryRecord.Domain.Exceptions;

/// <summary>
/// 并发冲突异常
/// 当检测到乐观并发冲突时抛出
/// </summary>
public class ConcurrencyException : DomainException
{
    /// <summary>
    /// 实体类型名称
    /// </summary>
    public string EntityTypeName { get; }

    /// <summary>
    /// 实体ID
    /// </summary>
    public object? EntityId { get; }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="entityTypeName">实体类型名称</param>
    /// <param name="entityId">实体ID</param>
    public ConcurrencyException(string entityTypeName, object? entityId = null)
        : base($"实体 '{entityTypeName}'{(entityId != null ? $" (ID: {entityId})" : string.Empty)} 发生并发冲突，请重新加载数据后再尝试", "CONCURRENCY_CONFLICT")
    {
        EntityTypeName = entityTypeName;
        EntityId = entityId;
    }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <typeparam name="T">实体类型</typeparam>
    /// <param name="entityId">实体ID</param>
    public static ConcurrencyException For<T>(object? entityId = null)
    {
        return new ConcurrencyException(typeof(T).Name, entityId);
    }
}