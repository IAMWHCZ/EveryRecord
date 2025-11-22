namespace EveryRecord.Domain.Exceptions;

/// <summary>
/// 实体未找到异常
/// 当尝试获取不存在的实体时抛出
/// </summary>
public class EntityNotFoundException : DomainException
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
    public EntityNotFoundException(string entityTypeName, object? entityId = null)
        : base($"实体 '{entityTypeName}'{(entityId != null ? $" (ID: {entityId})" : string.Empty)} 未找到", "ENTITY_NOT_FOUND")
    {
        EntityTypeName = entityTypeName;
        EntityId = entityId;
    }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <typeparam name="T">实体类型</typeparam>
    /// <param name="entityId">实体ID</param>
    public static EntityNotFoundException For<T>(object? entityId = null)
    {
        return new EntityNotFoundException(typeof(T).Name, entityId);
    }
}